namespace MyCMS.Infrastructure.Interfaces
{
    public interface IIdentityService
    {
        Task<List<string>> RegisterUserAsync(string email, string password);
        Task<bool> LoginUserAsync(string email, string password);
    }
}