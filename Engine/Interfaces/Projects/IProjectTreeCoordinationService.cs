using System.Threading.Tasks;
using ThreeDPrintProjectTracker.Engine.Models.Projects;

namespace ThreeDPrintProjectTracker.Engine.Interfaces
{
    public interface IProjectTreeCoordinationService
    {
        Task<ProjectLoadResult> CreateNewProjectAsync(string projectFolderPath);
        Task<ProjectLoadResult> LoadProjectsAsync(string projectFolderPath);
        Task SaveProjectsAsync(string projectFolderPath, TreeViewState treeViewState);
    }
}
