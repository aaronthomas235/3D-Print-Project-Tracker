using Avalonia.Controls;
using System;
using ThreeDPrintProjectTracker.Avalonia.ViewModels.Help;

namespace ThreeDPrintProjectTracker.Avalonia.Views.Help;

public partial class GettingStartedWindow : Window
{
    public GettingStartedWindow()
    {
        InitializeComponent();
    }

    public GettingStartedWindow(GettingStartedWindowViewModel vm) : this()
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