using Microsoft.Extensions.Logging;
using MyCMS.Application.DTOs;
using MyCMS.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;


namespace MyCMS.Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "api/projects";
        private readonly IIdentityService _identity;
        public ProjectService(HttpClient httpClient, IIdentityService identity)
        {
            _httpClient = httpClient;
            _identity = identity;
        }
        public async Task<ProjectDto> GetByIdAsync(int id)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.GetFromJsonAsync<ProjectDto>($"{BaseUrl}/{id}?userId={userId}");
            return response ?? throw new InvalidOperationException("Kunde inte hämta project från Api");
        }
        public async Task<IEnumerable<ProjectDto>> GetAllAsync()
        {
            try
            {
                var userId = await _identity.GetUserIdAsync();
                var response = await _httpClient.GetFromJsonAsync<IEnumerable<ProjectDto>>($"{BaseUrl}?userId={userId}");
                return response ?? Enumerable.Empty<ProjectDto>();
            } 
            catch(HttpRequestException)
            {
                Console.WriteLine("API-anrop misslyckades i GetAllAsync");
                return Enumerable.Empty<ProjectDto>();
            }    
        }
        public async Task<ProjectDto> CreateProjectAsync(ProjectDto projectDto)
        {
            if (projectDto == null) { throw new ArgumentNullException(nameof(ProjectDto)); }

            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}?userId={userId}", projectDto);
            response.EnsureSuccessStatusCode();
            var createProject = await response.Content.ReadFromJsonAsync<ProjectDto>();
            return createProject ?? throw new InvalidOperationException("Api kunde inte skapa project");

        }
        public async Task<ProjectDto> UpdateAsync(ProjectDto projectDto)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{projectDto.Id}?userId={userId}", projectDto);
            response.EnsureSuccessStatusCode();
            var updateProject = await response.Content.ReadFromJsonAsync<ProjectDto>();
            return updateProject ?? throw new InvalidOperationException("Api kunde inte updatera data");
        }
        public async Task<bool> Delete(int id)
        {
            var userId = await _identity.GetUserIdAsync();
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}?userId={userId}");
            return response.IsSuccessStatusCode;
        }
    }
}
