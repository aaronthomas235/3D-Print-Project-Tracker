using System;
using System.Collections.Generic;
using System.Linq;
using ThreeDPrintProjectTracker.Engine.Interfaces.Materials;
using ThreeDPrintProjectTracker.Engine.Models.Materials;

namespace ThreeDPrintProjectTracker.Engine.Services.Materials
{
    public class MaterialService : IMaterialService
    {
        private readonly Dictionary<Guid, MaterialDefinition> _materials;

        public event Action? MaterialsChanged;
        public event Action? MaterialsModified;

        private readonly Guid _defaultMaterialId;

        public MaterialService()
        {
            var defaults = GetDefaultMaterials().ToArray();

            _materials = defaults.ToDictionary(m => m.Id, m => m);

            _defaultMaterialId = defaults[0].Id;
        }

        private static IEnumerable<MaterialDefinition> GetDefaultMaterials()
        {
            return
            [
                DefaultMaterialCatalog.Pla,
                DefaultMaterialCatalog.Abs,
                DefaultMaterialCatalog.Tpu
            ];
        }

        public MaterialDefinition GetDefault()
        {
            return _materials[_defaultMaterialId];
        }

        public MaterialDefinition? GetMaterialById(Guid id)
        {
            _materials.TryGetValue(id, out var material);
            return material;
        }

        public void AddMaterial(MaterialDefinition material)
        {
            if (_materials.ContainsKey(material.Id))
            {
                throw new InvalidOperationException($"Material with ID {material.Id} already exists.");
            }

            _materials[material.Id] = material;
            MaterialsChanged?.Invoke();
            MaterialsModified?.Invoke();
        }

        public void UpdateMaterial(MaterialDefinition material)
        {
            if (!_materials.ContainsKey(material.Id))
            {
                throw new KeyNotFoundException($"Material with ID {material.Id} not found.");
            }

            _materials[material.Id] = material;
            MaterialsChanged?.Invoke();
            MaterialsModified?.Invoke();
        }

        public bool RemoveMaterial(Guid id)
        {
            if (id == _defaultMaterialId)
            {
                throw new InvalidOperationException("Cannot remove default/reference material.");
            }

            var removed = _materials.Remove(id);

            if (removed)
            {
                MaterialsChanged?.Invoke();
                MaterialsModified?.Invoke();
            }


            return removed;
        }

        public void ReplaceMaterials(IEnumerable<MaterialDefinition> materials)
        {
            ArgumentNullException.ThrowIfNull(materials);

            var replacement = materials.ToDictionary(m => m.Id);

            if (!replacement.ContainsKey(_defaultMaterialId))
            {
                throw new InvalidOperationException("The project must contain the default PLA material.");
            }

            _materials.Clear();

            foreach (var material in replacement)
            {
                _materials.Add(material.Key, material.Value);
            }

            MaterialsChanged?.Invoke();
        }

        public void ResetToDefaults()
        {
            ReplaceMaterials(GetDefaultMaterials());
        }

        public IReadOnlyCollection<MaterialDefinition> GetAllMaterials() => _materials.Values;
    }
}
