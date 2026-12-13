using System;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Avalonia.Interfaces;
using ThreeDPrintProjectTracker.Engine.Interfaces;

namespace ThreeDPrintProjectTracker.Avalonia.Services
{
    public class DialogService : IDialogService
    {
        private readonly IWindowCreationService _windowService;

        public DialogService(IWindowCreationService windowService)
        {
            _windowService = windowService
                ?? throw new ArgumentNullException(nameof(windowService));
        }

        public Task<bool> ShowConfirmationAsync(string title, string message)
        {
            return _windowService.ShowMessageDialogAsync<bool>(
                title,
                message,
                window => window.SetConfirmationMode());
        }

        public async Task ShowInformationAsync(string title, string message)
        {
            await _windowService.ShowMessageDialogAsync<bool>(
                title,
                message,
                window => window.SetInformationMode());
        }

        public async Task ShowErrorAsync(string title, string message)
        {
            await _windowService.ShowMessageDialogAsync<bool>(
                title,
                message,
                window => window.SetErrorMode());
        }
    }
}
