using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Engine.Models.Projects;
using ThreeDPrintProjectTracker.Engine.Interfaces.Projects;
using ThreeDPrintProjectTracker.Engine.Serialisation;

namespace ThreeDPrintProjectTracker.Engine.Services.Projects
{
    public class FileManagementService : IFileManagementService
    {
        private const string SaveFileName = "projectSaveData.json";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters =
        {
            new JsonStringEnumConverter(),
            new DrawingColorJsonConverter()
        }
        };

        public async Task<ProjectSaveData?> LoadProjectAsync(
            string projectFolderPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(projectFolderPath);

            string saveFilePath = Path.Combine(
                projectFolderPath,
                SaveFileName);

            if (!File.Exists(saveFilePath))
                return null;

            string json = await File.ReadAllTextAsync(saveFilePath);

            var project = JsonSerializer.Deserialize<ProjectSaveData>(
                json,
                JsonOptions);

            return project ?? throw new JsonException(
                "The project save file contains no project data.");
        }

        public async Task SaveProjectAsync(
            string projectFolderPath,
            ProjectSaveData project)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(projectFolderPath);
            ArgumentNullException.ThrowIfNull(project);

            Directory.CreateDirectory(projectFolderPath);

            string saveFilePath = Path.Combine(
                projectFolderPath,
                SaveFileName);

            string json = JsonSerializer.Serialize(project, JsonOptions);

            await File.WriteAllTextAsync(saveFilePath, json);
        }
    }
}