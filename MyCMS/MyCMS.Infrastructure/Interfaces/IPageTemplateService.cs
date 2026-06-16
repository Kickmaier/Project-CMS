using MyCMS.Application.DTOs;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IPageTemplateService
    {
        Task<PageTemplateDto> CreatePageTemplateAsync(PageTemplateDto pageTemplateDto);
        Task<bool> Delete(int Id);
        Task<IEnumerable<PageTemplateDto>> GetAllAsync();
        Task<PageTemplateDto> GetByIdAsync(int Id);
        Task<PageTemplateDto> UpdateAsync(PageTemplateDto pageTemplateDto);
    }
}