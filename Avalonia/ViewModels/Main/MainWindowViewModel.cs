using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Avalonia.Interfaces;
using ThreeDPrintProjectTracker.Engine.Interfaces;
using ThreeDPrintProjectTracker.Engine.Interfaces.Printing;
using ThreeDPrintProjectTracker.Engine.Interfaces.UI;
using ThreeDPrintProjectTracker.Engine.Models.Printing;
using ThreeDPrintProjectTracker.Engine.Models.Projects;

namespace ThreeDPrintProjectTracker.Avalonia.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly IFileLauncherService _fileLauncherService;
        private readonly IFolderSelectionService _folderSelectionService;
        private readonly IThemeChangerService _themeChangerService;
        private readonly IWindowCreationService _windowCreationService;
        private readonly IDialogService _dialogService;
        private readonly IProjectTreeItemViewModelFactory _projectTreeItemViewModelFactory;
        private readonly IProjectTreeCoordinationService _projectTreeCoordinationService;
        private readonly IPrinterProfileService _printerProfileService;

        public ObservableCollection<ProjectTreeItemViewModel> ProjectTreeItems { get; } = new();
        public ObservableCollection<PrinterProfile> PrinterProfiles { get; } = new();

        [ObservableProperty]
        private PrinterProfile? selectedPrinterProfile;

        private ProjectTreeItemViewModel? _clickedProjectTreeItem;
        public ProjectTreeItemViewModel? ClickedProjectTreeItem
        {
            get => _clickedProjectTreeItem;
            set
            {
                if (SetProperty(ref _clickedProjectTreeItem, value))
                {
                    _ = HandleClickedProjectTreeItemChangedAsync();
                }
            }
        }

        private string? _projectsRootFolder;
        public string? ProjectsRootFolder
        {
            get => _projectsRootFolder;
            set => SetProperty(ref _projectsRootFolder, value);
        }

        private bool _isUsingDarkTheme = true;
        public bool IsUsingDarkTheme
        {
            get => _isUsingDarkTheme;
            set
            {
                if (SetProperty(ref _isUsingDarkTheme, value))
                {
                    _themeChangerService.SetTheme(value);
                }
            }
        }

        private CancellationTokenSource? _selectionCancellationTokenSource;

        public IRelayCommand<Window> NewProjectTrackerCommand { get; }
        public IAsyncRelayCommand<Window> OpenProjectsFolderAsyncCommand { get; }
        public IAsyncRelayCommand SaveProjectsAsyncCommand { get; }
        public IAsyncRelayCommand ManageFilamentsAsyncCommand { get; }
        public IAsyncRelayCommand ManageMaterialsAsyncCommand { get; }
        public IAsyncRelayCommand ManagePrintersAsyncCommand { get; }
        public IAsyncRelayCommand GettingStartedAsyncCommand { get; }
        public IAsyncRelayCommand AboutAsyncCommand { get; }
        public IAsyncRelayCommand ReportAnIssueAsyncCommand { get; }

        public IAsyncRelayCommand OpenSelectedPartCommand { get; }

        public MainWindowViewModel(IFileLauncherService fileLauncherService, IFolderSelectionService folderSelectionService,
        IThemeChangerService themeChangerService, IWindowCreationService windowCreationService, IDialogService dialogService, IProjectTreeItemViewModelFactory projectTreeItemViewModelFactory,
        IProjectTreeCoordinationService projectTreeCoordinationService, IPrinterProfileService printerProfileService)
        {
            _fileLauncherService = fileLauncherService ?? throw new ArgumentNullException(nameof(fileLauncherService));
            _folderSelectionService = folderSelectionService ?? throw new ArgumentNullException(nameof(folderSelectionService));
            _themeChangerService = themeChangerService ?? throw new ArgumentNullException(nameof(themeChangerService));
            _windowCreationService = windowCreationService ?? throw new ArgumentNullException(nameof(windowCreationService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _projectTreeItemViewModelFactory = projectTreeItemViewModelFactory ?? throw new ArgumentNullException(nameof(projectTreeItemViewModelFactory));
            _projectTreeCoordinationService = projectTreeCoordinationService ?? throw new ArgumentNullException(nameof(projectTreeCoordinationService));
            _printerProfileService = printerProfileService ?? throw new ArgumentNullException(nameof(printerProfileService));

            NewProjectTrackerCommand = new AsyncRelayCommand<Window>(CreateNewProjectTracker);
            OpenProjectsFolderAsyncCommand = new AsyncRelayCommand<Window>(OpenProjectsFolderAsync);
            SaveProjectsAsyncCommand = new AsyncRelayCommand(SaveProjectsAsync);
            ManageFilamentsAsyncCommand = new AsyncRelayCommand(ShowManageFilamentsAsync);
            ManageMaterialsAsyncCommand = new AsyncRelayCommand(ShowManageMaterialsAsync);
            ManagePrintersAsyncCommand = new AsyncRelayCommand(ShowManagePrintersAsync);
            GettingStartedAsyncCommand = new AsyncRelayCommand(ShowGettingStartedAsync);
            AboutAsyncCommand = new AsyncRelayCommand(ShowAboutAsync);
            ReportAnIssueAsyncCommand = new AsyncRelayCommand(ReportIssueAsync);
            OpenSelectedPartCommand = new AsyncRelayCommand(OpenProjectPartFileAsync);

            ReloadProfiles();
        }

        private string GetRelativePath(ProjectTreeItemViewModel item)
        {
            return Path.GetRelativePath(ProjectsRootFolder!, item.FilePath).Replace('\\', '/');
        }

        private IEnumerable<ProjectTreeItemViewModel> FlattenTree(ProjectTreeItemViewModel item)
        {
            yield return item;

            foreach (var child in item.Children)
            {
                foreach (var descendant in FlattenTree(child))
                {
                    yield return descendant;
                }
            }
        }

        private TreeViewState CaptureTreeViewState()
        {
            var state = new TreeViewState();

            foreach (var item in ProjectTreeItems.SelectMany(FlattenTree))
            {
                var path = GetRelativePath(item);

                if (item.IsCompleted)
                    state.CheckedPaths.Add(path);

                if (item.IsExpanded)
                    state.ExpandedPaths.Add(path);
            }

            return new TreeViewState
            {
                CheckedPaths = state.CheckedPaths,
                ExpandedPaths = state.ExpandedPaths,
                SelectedPath = ClickedProjectTreeItem == null
                    ? null
                    : GetRelativePath(ClickedProjectTreeItem)
            };
        }

        private async Task HandleClickedProjectTreeItemChangedAsync()
        {
            try
            {
                await OnClickedProjectTreeItemChanged();
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine($"LoadAnalysisAsync canceled for {ClickedProjectTreeItem?.Title}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load analysis: {ex}");
            }
        }

        private async Task OnClickedProjectTreeItemChanged()
        {
            OpenSelectedPartCommand.NotifyCanExecuteChanged();

            var clickedItem = ClickedProjectTreeItem;

            CancellationToken cancellationToken = BeginNewSelection();

            if (clickedItem is not { IsFile: true })
            {
                clickedItem?.ClearAnalysis();
                return;
            }

            await clickedItem.LoadAnalysisAsync(cancellationToken);
        }

        private async Task CreateNewProjectTracker(Window? window)
        {
            if (window is null)
            {
                return;
            }

            var folder = await _folderSelectionService.SelectFolderAsync(window);

            if (string.IsNullOrWhiteSpace(folder))
            {
                return;
            }

            ProjectsRootFolder = folder;

            await LoadProjectsAsync();
        }

        private async Task OpenProjectsFolderAsync(Window? window)
        {
            if (window is null)
            {
                return;
            }

            var folder = await _folderSelectionService.SelectFolderAsync(window);

            if (string.IsNullOrWhiteSpace(folder))
            {
                return;
            }

            ProjectsRootFolder = folder;

            await LoadProjectsAsync();
        }

        private async Task SaveProjectsAsync()
        {
            if (string.IsNullOrWhiteSpace(ProjectsRootFolder))
            {
                return;
            }

            var treeViewState = CaptureTreeViewState();

            try
            {
                await _projectTreeCoordinationService.SaveProjectsAsync(ProjectsRootFolder,treeViewState);

                await _dialogService.ShowInformationAsync("Saved File", "Your project has been saved successfully.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to save project: {ex}");

                await _dialogService.ShowErrorAsync("Save Failed", "An error occurred while saving your project.");
            }
        }

        private async Task ShowManageFilamentsAsync()
        {
            await _windowCreationService.ShowManageFilamentsAsync();
        }

        private async Task ShowManageMaterialsAsync()
        {
            await _windowCreationService.ShowManageMaterialsAsync();
        }

        private async Task ShowGettingStartedAsync()
        {
            await _windowCreationService.ShowGettingStartedAsync();
        }

        private async Task ShowAboutAsync()
        {
            await _windowCreationService.ShowAboutAsync();
        }

        private async Task ReportIssueAsync()
        {
            await _fileLauncherService.OpenUrlAsync("https://github.com/aaronthomas235/3D-Print-Project-Tracker/issues");
        }

        private async Task ShowManagePrintersAsync()
        {
            await _windowCreationService.ShowManagePrintersAsync();

            ReloadProfiles();
        }

        private async Task OpenProjectPartFileAsync()
        {
            if (ClickedProjectTreeItem == null || !ClickedProjectTreeItem.IsFile)
            {
                return;
            }

            await _fileLauncherService.OpenFileAsync(ClickedProjectTreeItem.FilePath);
        }

        private CancellationToken BeginNewSelection()
        {
            _selectionCancellationTokenSource?.Cancel();
            _selectionCancellationTokenSource = new CancellationTokenSource();
            return _selectionCancellationTokenSource.Token;
        }

        private async Task LoadProjectsAsync()
        {
            ClickedProjectTreeItem = null;
            ProjectTreeItems.Clear();

            var result = await _projectTreeCoordinationService.LoadProjectsAsync(ProjectsRootFolder!);

            foreach (var model in result.ProjectTreeItems)
            {
                var vm = _projectTreeItemViewModelFactory.Create(model);
                ProjectTreeItems.Add(vm);
            }

            RestoreTreeViewState(result.TreeViewState);

            ReloadProfiles();
        }

        private void ReloadProfiles()
        {
            var currentProfileId = SelectedPrinterProfile?.Id;

            PrinterProfiles.Clear();

            foreach (var profile in _printerProfileService.GetAllPrinterProfiles())
            {
                PrinterProfiles.Add(profile);
            }

            SelectedPrinterProfile = PrinterProfiles.FirstOrDefault(p => p.Id == currentProfileId) ?? PrinterProfiles.FirstOrDefault();

        }

        private void RestoreTreeViewState(TreeViewState state)
        {
            var comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

            var items = ProjectTreeItems.SelectMany(FlattenTree).ToDictionary(GetRelativePath, comparer);
            foreach (var item in items.Values)
            {
                item.IsExpanded = state.ExpandedPaths.Contains(GetRelativePath(item), comparer);
            }

            foreach (var item in items.Values)
            {
                item.RestoreCompletionState(state.CheckedPaths.Contains(GetRelativePath(item), comparer));
            }

            ClickedProjectTreeItem = state.SelectedPath != null && items.TryGetValue(state.SelectedPath, out var selected)
                ? selected
                : null;
        }
    }
}
