using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;

namespace Solera_Premier_League.Services
{
    public interface IAuthService
    {
        Task<User?> UserExistsAsync(string username, string email);
        bool IsValidRole(string role);
        Task<RegisterResponse> RegisterAsync(string username, RegisterDTO dto);
        //  Task<string?> LoginAsync(LoginDTO dto);
        Task<AuthResponseDTO?> LoginAsync(LoginDTO dto);
    }
}
