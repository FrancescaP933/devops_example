using CommunityToolkit.Mvvm.Input;
using devopsEx.Models;

namespace devopsEx.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}