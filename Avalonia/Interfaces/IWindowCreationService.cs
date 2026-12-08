using System.Threading.Tasks;

namespace ThreeDPrintProjectTracker.Engine.Interfaces
{
    public interface IWindowCreationService
    {
        Task ShowManageFilamentsAsync();
        Task ShowManageMaterialsAsync();
        Task ShowManagePrintersAsync();
        Task ShowGettingStartedAsync();
        Task ShowAboutAsync();
    }
}
