using MyCMS.Application.DTOs;
using MyCMS.Infrastructure.Interfaces;
using MyCMS.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Infrastructure.Services
{
    public class AppStateService : IAppStateService
    {
        private readonly IPageService _pageService;

        public ProjectDto? SelectedProject { get; private set; }
        public PageDto? SelectedPage { get; private set; }
        public ActiveArea ActiveSelection { get; private set; } = ActiveArea.Main;
        public bool IsSaving { get; set; } = false;
        public bool IsEditing { get; set; } = false;

        public event Action? OnPreviewUpdate;
        public event Action? OnChange;
        public event Func<Task>? OnSave;
        public string ActiveEditor
        {
            get => (IsEditing ? ActiveSelection switch
            {
                ActiveArea.Header => SelectedPage.HeaderContent ?? "",
                ActiveArea.Footer => SelectedPage.FooterContent ?? "",
                ActiveArea.Navigation => "",
                _ => SelectedPage.MainContent ?? ""
            }:"");
            set
            {
                if (SelectedPage == null) return;
                switch (ActiveSelection)
                {
                    case ActiveArea.Header: SelectedPage.HeaderContent = value; break;
                    case ActiveArea.Footer: SelectedPage.FooterContent = value; break;
                    case ActiveArea.Main: SelectedPage.MainContent = value; break;
                }
            }
        }

        public string ActiveStyleJson
        {
            get => (IsEditing && SelectedPage != null ? ActiveSelection switch
            {
                ActiveArea.Header => SelectedPage.HeaderStyleJson ?? "{}",
                ActiveArea.Footer => SelectedPage.FooterStyleJson ?? "{}",
                ActiveArea.Navigation => SelectedPage.NavStyleJson ?? "{}",
                _ => SelectedPage.MainStyleJson ?? "{}"
            } :"{}");
            set
            {
                if (SelectedPage == null) return;
                switch (ActiveSelection)
                {
                    case ActiveArea.Header: SelectedPage.HeaderStyleJson = value; break;
                    case ActiveArea.Footer: SelectedPage.FooterStyleJson = value; break;
                    case ActiveArea.Main: SelectedPage.MainStyleJson = value; break;
                    case ActiveArea.Navigation: SelectedPage.NavStyleJson = value; break;
                }
                Notify();
            }
        }
        public AppStateService(IPageService pageService) => _pageService = pageService;
        

        public void SetActiveSelection(ActiveArea selection)
        {
            ActiveSelection = selection;
            Notify();
        }
        public void SetProject(ProjectDto project)
        {
            SelectedProject = project;
            Notify();
        }

        public void SetPage(PageDto page)
        {
            if(SelectedProject == null) return;
            SelectedPage = page;
            Notify();
        }
        public async Task PublishCurrentPage(bool isPublished)
        {
            if (SelectedPage != null && SelectedPage.IsInNavMenu)
            {
                SelectedPage.IsPublished = isPublished;
                await _pageService.UpdateAsync(SelectedPage);
                Notify();
            }
        }
        public async Task TriggerSave()
        {
            if (OnSave != null)
            {
                foreach (var handler in OnSave.GetInvocationList())
                {
                    await ((Func<Task>)handler)();
                }
            }
        }

        public void TriggerPreviewUpdate() => OnPreviewUpdate?.Invoke();
        private void Notify()
        {
            Console.WriteLine("Ändring Noterad");
            OnChange?.Invoke();
        }
    }
}


