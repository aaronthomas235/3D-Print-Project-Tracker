using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using System;
using ThreeDPrintProjectTracker.Avalonia.Factories;
using ThreeDPrintProjectTracker.Avalonia.Interfaces;
using ThreeDPrintProjectTracker.Avalonia.Services;
using ThreeDPrintProjectTracker.Avalonia.ViewModels;
using ThreeDPrintProjectTracker.Avalonia.ViewModels.Help;
using ThreeDPrintProjectTracker.Avalonia.Views;
using ThreeDPrintProjectTracker.Avalonia.Views.Dialogs;
using ThreeDPrintProjectTracker.Avalonia.Views.Help;
using ThreeDPrintProjectTracker.Engine.Interfaces;
using ThreeDPrintProjectTracker.Engine.Interfaces.Analysis;
using ThreeDPrintProjectTracker.Engine.Interfaces.Infrastructure;
using ThreeDPrintProjectTracker.Engine.Interfaces.Materials;
using ThreeDPrintProjectTracker.Engine.Interfaces.Models;
using ThreeDPrintProjectTracker.Engine.Interfaces.Printing;
using ThreeDPrintProjectTracker.Engine.Interfaces.Projects;
using ThreeDPrintProjectTracker.Engine.Interfaces.UI;
using ThreeDPrintProjectTracker.Engine.Services;
using ThreeDPrintProjectTracker.Engine.Services.Analysis;
using ThreeDPrintProjectTracker.Engine.Services.Infrastructure;
using ThreeDPrintProjectTracker.Engine.Services.Materials;
using ThreeDPrintProjectTracker.Engine.Services.Models;
using ThreeDPrintProjectTracker.Engine.Services.Printing;
using ThreeDPrintProjectTracker.Engine.Services.Projects;

namespace ThreeDPrintProjectTracker.Avalonia
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
            
            #if DEBUG
                this.AttachDeveloperTools();
            #endif
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {

                var services = new ServiceCollection();

                services.AddSingleton(desktop);

                ConfigureServices(services);
                ConfigureTransients(services);

                IServiceProvider serviceProvider = services.BuildServiceProvider();

                desktop.MainWindow = serviceProvider.GetRequiredService<MainWindow>();
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<MainWindow>();

            services.AddSingleton<MainWindowViewModel>();

            services.AddSingleton<IWindowCreationService, WindowCreationService>();
            services.AddSingleton<IFileLauncherService, FileLauncherService>();
            services.AddSingleton<IThemeChangerService, ThemeChangerService>();
            services.AddSingleton<IFolderSelectionService, FolderSelectionService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IProjectStateService, ProjectStateService>();

            services.AddSingleton<IPrintItemAnalysisService, ProjectItemAnalysisService>();
            services.AddSingleton<IProjectTreeCoordinationService, ProjectTreeCoordinationService>();
            services.AddSingleton<IProjectTreeBuilderService, ProjectTreeBuilderService>();
            services.AddSingleton<IProjectTreeItemViewModelFactory, ProjectTreeItemViewModelFactory>();
            services.AddSingleton<IFileManagementService, FileManagementService>();
            services.AddSingleton<ISupportedFileFormatsService, SupportedFileFormatsService>();
            services.AddSingleton<IPrinterProfileService, PrinterProfileService>();
            services.AddSingleton<IPrintTimeEstimationService, PrintTimeEstimationService>();
            services.AddSingleton<IMeshAnalyserService, MeshAnalyserService>();
            services.AddSingleton<IMaterialUsageEstimationService, MaterialUsageEstimationService>();
            services.AddSingleton<IPrintModelCacheService, PrintModelCacheService>();
            services.AddSingleton<IPrintModelImportService, PrintModelImportService>();
            services.AddSingleton<ISpoolService, SpoolService>();
            services.AddSingleton<IMaterialService, MaterialService>();
        }

        private void ConfigureTransients(IServiceCollection services)
        {
            services.AddTransient<ManagePrintersWindow>();
            services.AddTransient<ManagePrintersWindowViewModel>();

            services.AddTransient<ManageFilamentsWindow>();
            services.AddTransient<ManageFilamentsWindowViewModel>();

            services.AddTransient<ManageMaterialsWindow>();
            services.AddTransient<ManageMaterialsWindowViewModel>();

            services.AddTransient<GettingStartedWindow>();
            services.AddTransient<GettingStartedWindowViewModel>();

            services.AddTransient<AboutWindow>();
            services.AddTransient<AboutWindowViewModel>();

            services.AddTransient<MessageDialog>();
        }
    }
}