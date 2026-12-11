using System;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Avalonia.Views.Dialogs;

namespace ThreeDPrintProjectTracker.Engine.Interfaces
{
    public interface IWindowCreationService
    {
        Task ShowManageFilamentsAsync();
        Task ShowManageMaterialsAsync();
        Task ShowManagePrintersAsync();
        Task ShowGettingStartedAsync();
        Task ShowAboutAsync();
        Task<TResult?> ShowMessageDialogAsync<TResult>(string title, string message, Action<MessageDialog> configure);
    }
}
