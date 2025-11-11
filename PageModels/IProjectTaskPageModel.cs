using CommunityToolkit.Mvvm.Input;
using Tarea6Maui.Models;

namespace Tarea6Maui.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}