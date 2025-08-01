using Solera_Premier_League.DTOs;
using System.Security.Claims;

namespace Solera_Premier_League.Services
{
    public interface IMatchService
    {
        Task<string> CreateMatchAsync(MatchDTO dto, ClaimsPrincipal user);
    }
}
