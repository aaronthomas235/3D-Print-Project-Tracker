using CommunityToolkit.Mvvm.Input;
using System;

namespace ThreeDPrintProjectTracker.Avalonia.ViewModels.Help
{
    public partial class GettingStartedWindowViewModel
    {
        public event EventHandler? CloseRequested;

        [RelayCommand]
        private void Close()
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
