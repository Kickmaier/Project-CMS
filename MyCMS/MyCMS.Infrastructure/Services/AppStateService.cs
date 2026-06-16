using MyCMS.Application.DTOs;
using MyCMS.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Infrastructure.Services
{
    public class AppStateService : IAppStateService
    {
        private readonly IPageService _pageService;

        public ProjectDto? SelectedProject { get; private set; }
        public PageTemplateDto? SelectedTemplate { get; private set; }
        public PageDto? SelectedPage { get; private set; }

        public string ActiveSelection { get; private set; }

        public event Action? OnChange;

        public AppStateService(IPageService pageService)
        {
            _pageService = pageService;
        }

        public async Task SetActiveSelection(string selection)
        {
            if (SelectedPage != null)
            {
                await _pageService.UpdateAsync(SelectedPage);    
            }
                ActiveSelection = selection;
                Notify();
        }
        public void SetProject(ProjectDto project)
        {
            SelectedProject = project;
            ActiveSelection = null;
            Notify();
        }

        public void SetTemplate(PageTemplateDto template)
        {
            SelectedTemplate = template;
            SelectedPage = null;
            Notify();
        }

        public void SetPage(PageDto page)
        {
            SelectedPage = page;
            ActiveSelection = "Header";
            Notify();
        }
        public async Task PublishCurrentPage(bool isPublished)
        {
            if (SelectedPage != null)
            {
                SelectedPage.IsPublished = isPublished;
                await _pageService.UpdateAsync(SelectedPage);
                Notify();
            }
        }
        private void Notify() => OnChange?.Invoke();
    }
}


