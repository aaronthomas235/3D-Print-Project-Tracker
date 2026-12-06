using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using ThreeDPrintProjectTracker.Avalonia.Services;
using ThreeDPrintProjectTracker.Engine.Interfaces.Materials;
using ThreeDPrintProjectTracker.Engine.Models.Materials;

namespace ThreeDPrintProjectTracker.Avalonia.ViewModels.Filaments
{
    public partial class SpoolItemViewModel : ObservableObject
    {
        private readonly IMaterialService _materialService;

        public Spool Model { get; private set; }

        public string Name => Model.Name;

        public string MaterialName =>
            GetMaterial()?.Name ?? "Unknown material";

        public MaterialType? MaterialType =>
            GetMaterial()?.MaterialType;

        public Color Colour => Model.Colour.ToAvalonia();

        public double RemainingWeightGrams => Model.RemainingWeightGrams;

        public SpoolItemViewModel(
            Spool model,
            IMaterialService materialService)
        {
            Model = model ?? throw new ArgumentNullException(nameof(model));

            _materialService = materialService
                ?? throw new ArgumentNullException(nameof(materialService));
        }

        private MaterialDefinition? GetMaterial()
        {
            return _materialService.GetMaterialById(Model.MaterialId);
        }

        public void UpdateFromModel(Spool updated)
        {
            Model = updated ?? throw new ArgumentNullException(nameof(updated));
            OnPropertyChanged(string.Empty);
        }

        public void RefreshMaterial()
        {
            OnPropertyChanged(nameof(MaterialName));
            OnPropertyChanged(nameof(MaterialType));
        }
    }
}
