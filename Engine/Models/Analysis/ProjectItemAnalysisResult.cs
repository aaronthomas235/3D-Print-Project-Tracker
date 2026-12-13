using System;
using ThreeDPrintProjectTracker.Engine.Models.Geometry;
using ThreeDPrintProjectTracker.Engine.Models.Printing;

namespace ThreeDPrintProjectTracker.Engine.Models.Analysis
{
    public record ProjectItemAnalysisResult(
        MeshDimensions? Dimensions,
        TimeSpan? PrintTime,
        MaterialEstimate? MaterialUsage
    );
}
