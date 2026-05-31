using MyCMS.Infrastructure.Interfaces;
using System.Net.Http.Json;


namespace MyCMS.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly HttpClient _httpClient;

        public IdentityService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<string>> RegisterUserAsync(string email, string password)
        {
            var errorList = new List<string>();

            var response = await _httpClient.PostAsJsonAsync("register", new { email, password });

            if (response.IsSuccessStatusCode)
            {
                return errorList;
            }

            var problems = await response.Content.ReadFromJsonAsync<ProblemValidation>();

            if (problems?.Errors != null)
            {
                foreach (var error in problems.Errors)
                {
                    errorList.AddRange(error.Value);
                }
            }
            else
            {
                errorList.Add("Ett okänt fel uppstod vid registrering");
            }
            return errorList;
        }
        public async Task<bool> LoginUserAsync(string email, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("login?useCookies=true", new
            {
                email,
                password,
                twoFactorCode = "",
                twoFactorRecoveryCode = ""
            });
            return response.IsSuccessStatusCode;
        }
    }

    public class ProblemValidation
    {
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
