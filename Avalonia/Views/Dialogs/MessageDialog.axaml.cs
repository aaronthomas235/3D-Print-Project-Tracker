using Avalonia.Controls;
using Avalonia.Interactivity;
using ThreeDPrintProjectTracker.Avalonia.ViewModels.Dialogs;

namespace ThreeDPrintProjectTracker.Avalonia.Views.Dialogs
{
    public partial class MessageDialog : Window
    {
        public MessageDialog()
        {
            InitializeComponent();
        }

        public MessageDialog(MessageDialogViewModel vm) : this()
        {
            DataContext = vm;
        }

        public void SetConfirmationMode()
        {
            ConfirmButton.Content = "Yes";
            CancelButton.IsVisible = true;
        }

        public void SetInformationMode()
        {
            ConfirmButton.Content = "OK";
            CancelButton.IsVisible = false;
        }

        public void SetErrorMode()
        {
            ConfirmButton.Content = "OK";
            CancelButton.IsVisible = false;
        }

        private void OnConfirmClicked(object? sender, RoutedEventArgs e)
        {
            Close(true);
        }

        private void OnCancelClicked(object? sender, RoutedEventArgs e)
        {
            Close(false);
        }
    }
}