using System;
using System.Drawing;

namespace ThreeDPrintProjectTracker.Engine.Models.Materials
{
    public record Spool
    {
        public Guid Id { get; init; }
        public required string Name { get; init; }
        public required double OuterDiameterMm { get; init; }
        public required double HubDiameterMm { get; init; }
        public required double WidthMm { get; init; }
        public required double EmptyWeightGrams { get; init; }
        public required Guid MaterialId { get; init; }
        public double RemainingWeightGrams { get; set; }
        public Color Colour { get; set; }
    }
}
