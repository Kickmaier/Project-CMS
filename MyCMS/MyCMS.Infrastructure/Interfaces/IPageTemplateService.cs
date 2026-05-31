using MyCMS.Application.DTOs;

namespace MyCMS.Infrastructure.Interfaces
{
    public interface IPageTemplateService
    {
        Task<PageTemplateDto> CreatePageTemplate(PageTemplateDto pageTemplateDto);
        Task<bool> DeletePageTemplate(int Id);
        Task<IEnumerable<PageTemplateDto>> GetPagesTemplateByUserId(string userId);
        Task<PageTemplateDto> GetPageTemplateByIdAsync(int Id);
        Task<PageTemplateDto> UpdatePageTemplateAsync(PageTemplateDto pageTemplateDto, int Id);
    }
}