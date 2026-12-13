using System;
using System.Collections.Generic;
using ThreeDPrintProjectTracker.Engine.Models.Materials;

namespace ThreeDPrintProjectTracker.Engine.Interfaces.Materials
{
    public interface IMaterialService
    {
        event Action? MaterialsChanged;
        event Action? MaterialsModified;
        MaterialDefinition GetDefault();
        MaterialDefinition? GetMaterialById(Guid id);

        void AddMaterial(MaterialDefinition material);
        void UpdateMaterial(MaterialDefinition material);
        bool RemoveMaterial(Guid id);

        void ReplaceMaterials(IEnumerable<MaterialDefinition> materials);
        void ResetToDefaults();

        IReadOnlyCollection<MaterialDefinition> GetAllMaterials();
    }
}
