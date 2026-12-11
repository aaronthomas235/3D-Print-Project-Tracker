using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Engine.Interfaces.UI;

namespace ThreeDPrintProjectTracker.Avalonia.ViewModels.Help
{
    public partial class AboutWindowViewModel
    {
        private readonly IFileLauncherService _fileLauncherService;

        public event EventHandler? CloseRequested;

        private const string RepositoryUrl = "https://github.com/aaronthomas235/3D-Print-Project-Tracker";

        private const string IssuesUrl = RepositoryUrl + "/issues";

        public AboutWindowViewModel(IFileLauncherService fileLauncherService)
        {
            _fileLauncherService = fileLauncherService;
        }

        public string ApplicationName => "3D Print Project Tracker";

        public string Version =>
            Assembly.GetEntryAssembly()?
                .GetName()
                .Version?
                .ToString(3) ?? "Unknown";

        public string Description => "A project tracker for organising and managing your 3D printing projects and parts.";

        public string Copyright => $"© {DateTime.Now.Year} 3D Print Project Tracker";

        [RelayCommand]
        private async Task OpenRepositoryAsync()
        {
            await _fileLauncherService.OpenUrlAsync(RepositoryUrl);
        }

        [RelayCommand]
        private async Task ReportIssueAsync()
        {
            await _fileLauncherService.OpenUrlAsync(IssuesUrl);
        }

        [RelayCommand]
        private void Close()
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
