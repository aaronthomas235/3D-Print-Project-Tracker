using System.Threading.Tasks;

namespace ThreeDPrintProjectTracker.Avalonia.Interfaces
{
    public interface IDialogService
    {
        Task ShowInformationAsync(string title, string message);

        Task ShowErrorAsync(string title, string message);
    }
}
