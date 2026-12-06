using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeDPrintProjectTracker.Engine.Models.Projects
{
    public sealed class ProjectLoadResult
    {
        public IReadOnlyList<ProjectTreeItem> ProjectTreeItems { get; init; } = [];
        public TreeViewState TreeViewState { get; init; } = new();
    }
}
