using System;
using System.Collections.Generic;
using ThreeDPrintProjectTracker.Engine.Models.Materials;

namespace ThreeDPrintProjectTracker.Engine.Interfaces.Materials
{
    public interface ISpoolService
    {
        event Action? SpoolsChanged;
        event Action? SpoolsModified;
        Spool GetDefault();
        Spool? GetSpoolById(Guid id);

        void AddSpool(Spool spool);
        void UpdateSpool(Spool spool);
        bool RemoveSpool(Guid id);

        void ReplaceSpools(IEnumerable<Spool> spools);
        void ResetToDefaults();
        IReadOnlyCollection<Spool> GetAllSpools();
    }
}
