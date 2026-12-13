using System.Collections.Generic;

namespace ThreeDPrintProjectTracker.Engine.Models.Projects
{
    public sealed class ProjectLoadResult
    {
        public IReadOnlyList<ProjectTreeItem> ProjectTreeItems { get; init; } = [];
        public TreeViewState TreeViewState { get; init; } = new();
    }
}
