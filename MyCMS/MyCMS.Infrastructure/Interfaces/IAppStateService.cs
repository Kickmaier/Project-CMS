using MyCMS.Application.DTOs;
using MyCMS.Application.Enums;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IAppStateService
    {
        ActiveArea ActiveSelection { get; }
        PageDto? SelectedPage { get; }
        ProjectDto? SelectedProject { get; }
        string ActiveEditor { get; set; }
        string ActiveStyleJson { get; set; }
        event Action? OnPreviewUpdate;
        event Action? OnChange;
        event Func<Task>? OnSave;
        bool IsEditing { get; set; }
        bool IsSaving { get; set; }
        Task PublishCurrentPage(bool isPublished);
        void SetActiveSelection(ActiveArea selection);
        void SetPage(PageDto page);
        void SetProject(ProjectDto project);
        Task TriggerSave();
        void TriggerPreviewUpdate();
    }
}