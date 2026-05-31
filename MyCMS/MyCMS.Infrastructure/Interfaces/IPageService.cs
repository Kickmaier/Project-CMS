using MyCMS.Application.DTOs;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IPageService
    {
        Task<PageDto> CreatePage(PageDto pageDto);
        Task<bool> DeletePage(int Id);
        Task<PageDto> GetPageByIdAsync(int Id);
        Task<IEnumerable<PageDto>> GetPagesByUserId(string userId);
        Task<PageDto> UpdatePageAsync(PageDto pageDto, int Id);
    }
}