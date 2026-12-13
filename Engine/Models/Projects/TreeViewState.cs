using System.Collections.Generic;

namespace ThreeDPrintProjectTracker.Engine.Models.Projects
{
    public sealed class TreeViewState
    {
        public List<string> CheckedPaths { get; init; } = [];
        public List<string> ExpandedPaths { get; init; } = [];
        public string? SelectedPath { get; init; }
    }
}
