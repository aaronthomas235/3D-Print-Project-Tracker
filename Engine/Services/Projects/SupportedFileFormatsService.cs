using ThreeDPrintProjectTracker.Engine.Interfaces;
using System;
using System.Collections.Generic;

namespace ThreeDPrintProjectTracker.Engine.Services
{
    public class SupportedFileFormatsService : ISupportedFileFormatsService
    {
        private readonly HashSet<string> _supportedFileExtensionsSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".stl", ".obj", ".3mf", ".amf"
        };

        public bool IsExtensionSupported(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                return false;
            }
            return _supportedFileExtensionsSet.Contains(extension);
        }
        public IReadOnlyCollection<string> GetSupportedFileExtensions() => _supportedFileExtensionsSet;
    }
}