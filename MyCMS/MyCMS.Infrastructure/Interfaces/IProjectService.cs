using MyCMS.Application.DTOs;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IProjectService
    {
        Task<ProjectDto> CreateProjectAsync(ProjectDto projectDto);
        Task<bool> Delete(int id);
        Task<ProjectDto> GetByIdAsync(int id);
        Task<IEnumerable<ProjectDto>> GetAllAsync();
        Task<ProjectDto> UpdateAsync(ProjectDto projectDto);
    }
}