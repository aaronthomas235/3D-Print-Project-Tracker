using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Avalonia.ViewModels.Dialogs;
using ThreeDPrintProjectTracker.Avalonia.Views.Dialogs;
using ThreeDPrintProjectTracker.Avalonia.Views.Help;
using ThreeDPrintProjectTracker.Engine.Interfaces;

namespace ThreeDPrintProjectTracker.Avalonia.Services
{
    public class WindowCreationService : IWindowCreationService
    {
        private readonly IServiceProvider _services;
        private readonly IClassicDesktopStyleApplicationLifetime _lifetime;

        public WindowCreationService(IServiceProvider services, IClassicDesktopStyleApplicationLifetime lifetime)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _lifetime = lifetime ?? throw new ArgumentNullException(nameof(lifetime));
        }

        private Window GetMainWindow()
        {
            return _lifetime.MainWindow!;
        }

        private async Task ShowDialogAsync<TWindow>() where TWindow : Window
        {
            var window = _services.GetRequiredService<TWindow>();
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            await window.ShowDialog(GetMainWindow());
        }

        public async Task ShowManagePrintersAsync() => await ShowDialogAsync<ManagePrintersWindow>();

        public async Task ShowManageFilamentsAsync() => await ShowDialogAsync<ManageFilamentsWindow>();

        public async Task ShowManageMaterialsAsync() => await ShowDialogAsync<ManageMaterialsWindow>();
        public async Task ShowGettingStartedAsync() => await ShowDialogAsync<GettingStartedWindow>();
        public async Task ShowAboutAsync() => await ShowDialogAsync<AboutWindow>();

        public async Task<TResult?> ShowDialogAsync<TWindow, TResult>(Action<TWindow> configure)
            where TWindow : Window
        {
            ArgumentNullException.ThrowIfNull(configure);

            var window = _services.GetRequiredService<TWindow>();

            configure(window);

            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            return await window.ShowDialog<TResult>(GetMainWindow());
        }

        public async Task<TResult?> ShowMessageDialogAsync<TResult>(string title, string message, Action<MessageDialog> configure)
        {
            var vm = new MessageDialogViewModel(title, message);
            var window = new MessageDialog(vm);

            configure(window);

            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            return await window.ShowDialog<TResult>(GetMainWindow());
        }
    }
}
