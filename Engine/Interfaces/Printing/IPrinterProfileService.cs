using System;
using System.Collections.Generic;
using ThreeDPrintProjectTracker.Engine.Models.Printing;

namespace ThreeDPrintProjectTracker.Engine.Interfaces.Printing
{
    public interface IPrinterProfileService
    {
        PrinterProfile GetDefault();
        PrinterProfile? GetPrinterProfileById(Guid id);

        void AddProfile(PrinterProfile profile);
        void UpdateProfile(PrinterProfile profile);
        bool RemoveProfile(Guid id);

        void ReplaceProfiles(IEnumerable<PrinterProfile> profiles);
        IReadOnlyCollection<PrinterProfile> GetAllPrinterProfiles();
    }
}
