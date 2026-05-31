using MyCMS.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Linq;
using MyCMS.Infrastructure.Interfaces;

namespace MyCMS.Infrastructure.Services
{
    public class PageTemplateService : IPageTemplateService
    {

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "/api/pagetemplates";
        public PageTemplateService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<PageTemplateDto> GetPageTemplateByIdAsync(int Id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<PageTemplateDto>($"{BaseUrl}/{Id}");
                return response ?? new PageTemplateDto();
            }
            catch
            {
                return new PageTemplateDto();
            }
        }
        public async Task<IEnumerable<PageTemplateDto>> GetPagesTemplateByUserId(string userId)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<IEnumerable<PageTemplateDto>>($"{BaseUrl}?userId={userId}");
                return response ?? Enumerable.Empty<PageTemplateDto>();
            }
            catch
            {
                return Enumerable.Empty<PageTemplateDto>();
            }
        }

        public async Task<PageTemplateDto> CreatePageTemplate(PageTemplateDto pageTemplateDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(BaseUrl, pageTemplateDto);
                response.EnsureSuccessStatusCode();
                var createPageTemplate = await response.Content.ReadFromJsonAsync<PageTemplateDto>();
                return createPageTemplate;
            }
            catch
            {
                return new PageTemplateDto();
            }
        }
        public async Task<PageTemplateDto> UpdatePageTemplateAsync(PageTemplateDto pageTemplateDto, int Id)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{Id}", pageTemplateDto);
                response.EnsureSuccessStatusCode();
                var updatePageTemplate = await response.Content.ReadFromJsonAsync<PageTemplateDto>();
                return updatePageTemplate;
            }
            catch
            {
                return new PageTemplateDto();
            }
        }
        public async Task<bool> DeletePageTemplate(int Id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{BaseUrl}/{Id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

    }
}

