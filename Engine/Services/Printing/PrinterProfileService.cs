using System;
using System.Collections.Generic;
using System.Linq;
using ThreeDPrintProjectTracker.Engine.Interfaces.Printing;
using ThreeDPrintProjectTracker.Engine.Models.Printing;

namespace ThreeDPrintProjectTracker.Engine.Services.Printing
{
    public class PrinterProfileService : IPrinterProfileService
    {
        private readonly Dictionary<Guid, PrinterProfile> _profiles;

        public event Action? ProfilesChanged;
        public event Action? ProfilesModified;

        private readonly Guid _defaultProfileId;
        public PrinterProfileService()
        {
            var defaultProfile = DefaultPrinterProfiles.Default;
            _defaultProfileId = defaultProfile.Id;

            _profiles = new Dictionary<Guid, PrinterProfile>()
            {
                [defaultProfile.Id] = defaultProfile,
            };
        }

        public PrinterProfile GetDefault()
        {
            return _profiles[_defaultProfileId];
        }

        public PrinterProfile? GetPrinterProfileById(Guid id)
        {
            _profiles.TryGetValue(id, out var profile);
            return profile;
        }
        
        public void AddProfile(PrinterProfile profile)
        {
            if (_profiles.ContainsKey(profile.Id))
            {
                throw new InvalidOperationException($"Profile with ID {profile.Id} already exists.");
            }

            _profiles[profile.Id] = profile;
            ProfilesChanged?.Invoke();
            ProfilesModified?.Invoke();
        }

        public void UpdateProfile(PrinterProfile profile)
        {
            if (!_profiles.ContainsKey(profile.Id))
            {
                throw new KeyNotFoundException($"Profile with ID {profile.Id} not found.");
            }

            _profiles[profile.Id] = profile;
            ProfilesChanged?.Invoke();
            ProfilesModified?.Invoke();
        }

        public bool RemoveProfile(Guid id)
        {
            if (id == _defaultProfileId)
            {
                throw new InvalidOperationException("Cannot remove default/reference profile.");
            }

            var removed = _profiles.Remove(id);
            if (removed)
            {
                ProfilesChanged?.Invoke();
                ProfilesModified?.Invoke();
            }

            return removed;
        }

        public void ReplaceProfiles(IEnumerable<PrinterProfile> profiles)
        {
            ArgumentNullException.ThrowIfNull(profiles);

            var replacement = profiles.ToDictionary(p => p.Id);

            if (!replacement.ContainsKey(_defaultProfileId))
            {
                throw new InvalidOperationException("The project must contain the default printer profile.");
            }

            _profiles.Clear();

            foreach (var profile in replacement)
            {
                _profiles.Add(profile.Key, profile.Value);
            }

            ProfilesChanged?.Invoke();
        }

        public void ResetToDefaults()
        {
            ReplaceProfiles([DefaultPrinterProfiles.Default]);
        }

        public IReadOnlyCollection<PrinterProfile> GetAllPrinterProfiles() => _profiles.Values;
    }
}
