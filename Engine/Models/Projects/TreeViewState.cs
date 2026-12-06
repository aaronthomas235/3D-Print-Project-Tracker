using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeDPrintProjectTracker.Engine.Models.Projects
{
    public sealed class TreeViewState
    {
        public List<string> CheckedPaths { get; init; } = [];
        public List<string> ExpandedPaths { get; init; } = [];
        public string? SelectedPath { get; init; }
    }
}
