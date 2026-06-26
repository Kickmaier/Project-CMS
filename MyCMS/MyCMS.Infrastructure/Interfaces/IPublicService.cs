using MyCMS.Application.DTOs;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IPublicService
    {
        Task<List<PageDto>> GetMenuAsync(string projectName);
        Task<PageDto> GetPageAsync(string projectName, int id);
    }
}