using System;
using System.Collections.Generic;
using System.Linq;
using ThreeDPrintProjectTracker.Engine.Interfaces.Materials;
using ThreeDPrintProjectTracker.Engine.Models.Materials;

namespace ThreeDPrintProjectTracker.Engine.Services.Materials
{
    public class SpoolService : ISpoolService
    {
        private readonly Dictionary<Guid, Spool> _spools;
        private readonly IMaterialService _materialService;

        public event Action? SpoolsChanged;
        public event Action? SpoolsModified;

        private readonly Guid _defaultSpoolId;

        public SpoolService(IMaterialService materialService)
        {
            _materialService = materialService;
            var defaultSpool = DefaultSpools.Default;
            _defaultSpoolId = defaultSpool.Id;

            _spools = new Dictionary<Guid, Spool>()
            {
                [defaultSpool.Id] = defaultSpool,
            };
        }

        public Spool GetDefault()
        {
            return _spools[_defaultSpoolId];
        }

        public Spool? GetSpoolById(Guid id)
        {
            _spools.TryGetValue(id, out var spool);
            return spool;
        }

        public void AddSpool(Spool spool)
        {
            if (_spools.ContainsKey(spool.Id))
            {
                throw new InvalidOperationException($"Spool with ID {spool.Id} already exists.");
            }

            if (_materialService.GetMaterialById(spool.MaterialId) == null)
            {
                throw new InvalidOperationException("Spool must have a material.");
            }

            _spools[spool.Id] = spool;
            SpoolsChanged?.Invoke();
            SpoolsModified?.Invoke();
        }

        public void UpdateSpool(Spool spool)
        {
            if (!_spools.ContainsKey(spool.Id))
            {
                throw new KeyNotFoundException($"Spool with ID {spool.Id} not found.");
            }

            if (_materialService.GetMaterialById(spool.MaterialId) == null)
            {
                throw new InvalidOperationException("Spool must have a material.");
            }

            _spools[spool.Id] = spool;
            SpoolsChanged?.Invoke();
            SpoolsModified?.Invoke();
        }

        public bool RemoveSpool(Guid id)
        {
            if (id == _defaultSpoolId)
            {
                throw new InvalidOperationException("Cannot remove default/reference spool.");
            }

            var removed = _spools.Remove(id);

            if (removed)
            {
                SpoolsChanged?.Invoke();
                SpoolsModified?.Invoke();
            }

            return removed;
        }

        public void ReplaceSpools(IEnumerable<Spool> spools)
        {
            ArgumentNullException.ThrowIfNull(spools);

            var replacement = spools.ToDictionary(s => s.Id);

            if (!replacement.ContainsKey(_defaultSpoolId))
            {
                throw new InvalidOperationException("The project must contain the default spool.");
            }

            foreach (var spool in replacement.Values)
            {
                if (_materialService.GetMaterialById(spool.MaterialId) == null)
                {
                    throw new InvalidOperationException($"Material with ID {spool.MaterialId} does not exist.");
                }
            }

            _spools.Clear();

            foreach (var spool in replacement)
            {
                _spools.Add(spool.Key, spool.Value);
            }

            SpoolsChanged?.Invoke();
        }

        public void ResetToDefaults()
        {
            ReplaceSpools([DefaultSpools.Default]);
        }

        public IReadOnlyCollection<Spool> GetAllSpools() => _spools.Values;
    }
}