using System;
using System.Collections.Generic;
using ThreeDPrintProjectTracker.Engine.Models.Printing;

namespace ThreeDPrintProjectTracker.Engine.Interfaces.Printing
{
    public interface IPrinterProfileService
    {
        event Action? ProfilesChanged;
        event Action? ProfilesModified;

        PrinterProfile GetDefault();
        PrinterProfile? GetPrinterProfileById(Guid id);

        void AddProfile(PrinterProfile profile);
        void UpdateProfile(PrinterProfile profile);
        bool RemoveProfile(Guid id);

        void ReplaceProfiles(IEnumerable<PrinterProfile> profiles);
        void ResetToDefaults();
        IReadOnlyCollection<PrinterProfile> GetAllPrinterProfiles();
    }
}
