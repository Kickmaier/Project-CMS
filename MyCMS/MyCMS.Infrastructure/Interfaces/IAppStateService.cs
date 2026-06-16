using MyCMS.Application.DTOs;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IAppStateService
    {
        PageDto? SelectedPage { get; }
        ProjectDto? SelectedProject { get; }
        PageTemplateDto? SelectedTemplate { get; }

        event Action? OnChange;

        void SetPage(PageDto page);
        void SetProject(ProjectDto project);
        void SetTemplate(PageTemplateDto template);
    }
}