using CommunityToolkit.Mvvm.ComponentModel;

namespace ThreeDPrintProjectTracker.Avalonia.ViewModels.Dialogs
{
    public partial class MessageDialogViewModel : ObservableObject
    {
        public string Title { get; }
        public string Message { get; }

        public MessageDialogViewModel(string title, string message)
        {
            Title = title;
            Message = message;
        }
    }
}
