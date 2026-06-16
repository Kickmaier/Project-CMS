namespace MyCMS.Infrastructure.Interfaces
{
    public interface IIdentityService
    {
        Task<string> GetUserIdAsync();
    }
}