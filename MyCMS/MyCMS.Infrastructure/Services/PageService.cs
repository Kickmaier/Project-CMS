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
        private const string BaseUrl = "/api/pages";
        public PageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<PageDto> GetPageByIdAsync(int Id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<PageDto>($"{BaseUrl}/{Id}");
                return response ?? new PageDto();
            }
            catch
            {
                return new PageDto();
            }
        }
        public async Task<IEnumerable<PageDto>> GetPagesByUserId(string userId)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<IEnumerable<PageDto>>($"{BaseUrl}?userId={userId}");
                return response ?? Enumerable.Empty<PageDto>();
            }
            catch
            {
                return Enumerable.Empty<PageDto>();
            }
        }

        public async Task<PageDto> CreatePage(PageDto pageDto)
        {
            if (pageDto == null)
            {
                return new PageDto();
            }
            try
            {
                var response = await _httpClient.PostAsJsonAsync(BaseUrl, pageDto);
                response.EnsureSuccessStatusCode();
                var createPage = await response.Content.ReadFromJsonAsync<PageDto>();
                return createPage;
            }
            catch
            {
                return new PageDto();
            }
        }
        public async Task<PageDto> UpdatePageAsync(PageDto pageDto, int Id)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{Id}", pageDto);
                response.EnsureSuccessStatusCode();
                var updatePage = await response.Content.ReadFromJsonAsync<PageDto>();
                return updatePage;
            }
            catch
            {
                return new PageDto();
            }
        }
        public async Task<bool> DeletePage(int Id)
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
