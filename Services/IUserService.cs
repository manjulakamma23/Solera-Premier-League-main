using Solera_Premier_League.Models;

namespace Solera_Premier_League.Services
{
    public interface IUserService
    {
        Task<string> RegisterUserAsync(User user, string password);
        Task<User?> GetUserByEmailAsync(string email);
    }
}
