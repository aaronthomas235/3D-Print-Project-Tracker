using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
