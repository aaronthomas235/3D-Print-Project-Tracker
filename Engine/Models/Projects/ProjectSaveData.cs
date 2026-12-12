using System.Collections.Generic;
using ThreeDPrintProjectTracker.Engine.Models.Materials;
using ThreeDPrintProjectTracker.Engine.Models.Printing;

namespace ThreeDPrintProjectTracker.Engine.Models.Projects
{
    public sealed class ProjectSaveData
    {
        public int Version { get; init; } = 1;

        public List<PrinterProfile> PrinterProfiles { get; init; } = [];
        public List<Spool> Spools { get; init; } = [];
        public List<MaterialDefinition> Materials { get; init; } = [];

        public TreeViewState TreeView { get; init; } = new();
    }
}
