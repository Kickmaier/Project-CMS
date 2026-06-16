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
        private const string BaseUrl = "api/pagetemplates";
        private readonly IIdentityService _identity;
        public PageTemplateService(HttpClient httpClient, IIdentityService identity)
        {
            _httpClient = httpClient;
            _identity = identity;
        }
        public async Task<PageTemplateDto> GetByIdAsync(int id)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.GetFromJsonAsync<PageTemplateDto>($"{BaseUrl}/{id}?userId={userId}");
            return response ?? throw new InvalidOperationException("Kunde inte hämta mall från Api");
        }
        public async Task<IEnumerable<PageTemplateDto>> GetAllAsync()
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<PageTemplateDto>>($"{BaseUrl}?userId={userId}");
            return response ?? Enumerable.Empty<PageTemplateDto>();
        }

        public async Task<PageTemplateDto> CreatePageTemplateAsync(PageTemplateDto pageTemplateDto)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}?userId={userId}", pageTemplateDto);
            response.EnsureSuccessStatusCode();
            var createPageTemplate = await response.Content.ReadFromJsonAsync<PageTemplateDto>();
            return createPageTemplate ?? throw new InvalidOperationException("Api kunde inte skapa mall");
        }
        public async Task<PageTemplateDto> UpdateAsync(PageTemplateDto pageTemplateDto)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{pageTemplateDto.Id}?userId={userId}", pageTemplateDto);
            response.EnsureSuccessStatusCode();
            var updatePageTemplate = await response.Content.ReadFromJsonAsync<PageTemplateDto>();
            return updatePageTemplate ?? throw new InvalidOperationException("Api kunde inte updatera data");
        }
        public async Task<bool> Delete(int id)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}?userId={userId}");
            return response.IsSuccessStatusCode;
        }

    }
}

