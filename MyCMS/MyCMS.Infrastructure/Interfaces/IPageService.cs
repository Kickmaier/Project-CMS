using MyCMS.Application.DTOs;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IPageService
    {
        Task<PageDto> CreatePageAsync(PageDto pageDto);
        Task<bool> Delete(int Id);
        Task<PageDto> GetByIdAsync(int Id);
        Task<IEnumerable<PageDto>> GetAllAsync();
        Task<PageDto> UpdateAsync(PageDto pageDto);
    }
}