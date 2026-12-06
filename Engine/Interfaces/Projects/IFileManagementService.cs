using System.Collections.Generic;
using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Engine.Models.Projects;

namespace ThreeDPrintProjectTracker.Engine.Interfaces.Projects
{
    public interface IFileManagementService
    {
        Task<ProjectSaveData?> LoadProjectAsync(string projectFolderPath);

        Task SaveProjectAsync(string projectFolderPath, ProjectSaveData project);
    }
}