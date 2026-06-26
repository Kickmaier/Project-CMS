using MyCMS.Application.DTOs;
using MyCMS.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MyCMS.Infrastructure.Services
{
    public class PublicService : IPublicService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "api/public";
        public PublicService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<PageDto>> GetMenuAsync(string projectName)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseUrl}/project/{projectName}/pages");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<PageDto>>() ?? new List<PageDto>();
                }
                Console.WriteLine($"API-fel: {response.StatusCode}");
                return new List<PageDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kunde inte hämta menyn: {ex.Message}");
                return new List<PageDto>();
            }
        }

        public async Task<PageDto> GetPageAsync(string projectName, int id)
        {
            var response = await _httpClient.GetFromJsonAsync<PageDto>($"{BaseUrl}/project/{projectName}/pages/{id}");
            return response ?? throw new Exception("Sidan hittades inte");
        }
    }
}
