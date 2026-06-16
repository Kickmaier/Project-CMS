using Microsoft.Extensions.Http;
using System.Net.Http.Json;
using System;
using System.Collections.Generic;
using System.Text;
using MyCMS.Application.DTOs;
using System.Linq;
using System.Linq.Expressions;
using MyCMS.Infrastructure.Interfaces;

namespace MyCMS.Infrastructure.Services
{
    public class PageService : IPageService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "api/pages";
        private readonly IIdentityService _identity;

        public PageService(HttpClient httpClient, IIdentityService identity)
        {
            _httpClient = httpClient;
            _identity = identity;
        }

        public async Task<PageDto> GetByIdAsync(int id)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.GetFromJsonAsync<PageDto>($"{_baseUrl}/{id}?userId={userId}");
            return response ?? throw new InvalidOperationException("Kunde inte hämta sida från Api");
        }
        public async Task<IEnumerable<PageDto>> GetAllAsync()
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<PageDto>>($"{_baseUrl}?userId={userId}");
                return response ?? Enumerable.Empty<PageDto>();        
        }
        public async Task<PageDto> CreatePageAsync(PageDto pageDto)
        {

            if (pageDto == null) { throw new ArgumentNullException(nameof(PageDto)); }
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}?userId={userId}", pageDto);
            response.EnsureSuccessStatusCode();
            var createPage = await response.Content.ReadFromJsonAsync<PageDto>();
            return createPage ?? throw new InvalidOperationException("Api kunde inte skapa sida");

        }
        public async Task<PageDto> UpdateAsync(PageDto pageDto)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/{pageDto.Id}?userId={userId}", pageDto);
            response.EnsureSuccessStatusCode();
            var updatePage = await response.Content.ReadFromJsonAsync<PageDto>();
            return updatePage ?? throw new InvalidOperationException("Api kunde inte updatera data");
        }
        public async Task<bool> Delete(int id)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}?userId={userId}");
            return response.IsSuccessStatusCode;
        }
    }
}
