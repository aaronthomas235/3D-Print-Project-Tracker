using Avalonia.Controls;
using ThreeDPrintProjectTracker.Avalonia.ViewModels.Help;

namespace ThreeDPrintProjectTracker.Avalonia.Views.Help;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
    }

    public AboutWindow(AboutWindowViewModel vm) : this()
    {
        DataContext = vm;
    }
}