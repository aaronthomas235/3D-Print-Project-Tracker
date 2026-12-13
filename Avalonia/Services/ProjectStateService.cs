using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using ThreeDPrintProjectTracker.Avalonia.Interfaces;

namespace ThreeDPrintProjectTracker.Avalonia.Services
{
    public sealed class ProjectStateService : ObservableObject, IProjectStateService
    {
        private bool _hasUnsavedChanges;

        public bool HasUnsavedChanges
        {
            get => _hasUnsavedChanges;
            private set => SetProperty(ref _hasUnsavedChanges, value);
        }

        public void MarkAsModified()
        {
            HasUnsavedChanges = true;
        }

        public void MarkAsSaved()
        {
            HasUnsavedChanges = false;
        }

        public void Reset()
        {
            HasUnsavedChanges = false;
        }
    }
}
