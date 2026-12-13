using System;
using System.Collections.Generic;
using System.Text;

namespace ThreeDPrintProjectTracker.Avalonia.Interfaces
{
    public interface IProjectStateService
    {
        bool HasUnsavedChanges { get; }

        void MarkAsModified();

        void MarkAsSaved();

        void Reset();
    }
}
