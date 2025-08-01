using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPlayerService
{
    Task<List<PlayerDTO>> GetAllAsync();
    Task<PlayerDTO> GetByIdAsync(int id);
    Task<Player> CreateAsync(Player player);
    Task<Player> UpdateAsync(int id, Player player);
    Task<bool> DeleteAsync(int id);
    Task<Player?> GetByEmailAsync(string email);
}

