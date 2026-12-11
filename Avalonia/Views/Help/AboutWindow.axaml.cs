using Avalonia.Controls;
using System;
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

        vm.CloseRequested += OnCloseRequested;

        Closed += (_, _) =>
        {
            vm.CloseRequested -= OnCloseRequested;
        };
    }

    private void OnCloseRequested(object? sender, EventArgs e)
    {
        Close();
    }
}