using CommunityToolkit.Mvvm.Input;
using kalkulator.Models;

namespace kalkulator.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}