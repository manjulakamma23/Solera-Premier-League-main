using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;

public class PlayerService : IPlayerService
{
    private readonly SPLDbContext _context;
    public PlayerService(SPLDbContext context) => _context = context;

    public async Task<List<PlayerDTO>> GetAllAsync()
    {
        //var d = await _context.Players.Include(p => p.Team).Select(p => p.TeamId != null ? p.TeamId : null).ToListAsync();
        var d = await _context.Players.Select<Player, PlayerDTO>(p => new PlayerDTO
        {
            Id = p.Id,
            City = p.City,
            Email = p.Email,
            Name = p.Name,
            Role = p.Role,
            TeamId = (p.TeamId.HasValue) ? p.TeamId : null
        }).ToListAsync();
        return d;
    }


    public async Task<PlayerDTO> GetByIdAsync(int id) {
        List<PlayerDTO> players = await GetAllAsync();
        var result = players.FirstOrDefault(p=>p.Id==id);
        return result;
    }

    public async Task<Player> CreateAsync(Player player)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == player.Email);
        if (user != null)
        {
            player.Role = user.Role; // ✅ Automatically set the role
        }
        else
        {
            player.Role = "Player"; // Optional fallback role
        }
        _context.Players.Add(player);
        await _context.SaveChangesAsync();
        return player;
    }

    public async Task<Player> UpdateAsync(int id, Player player)
    {
        var existing = await _context.Players.FindAsync(id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(player);
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player == null) return false;

        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<Player?> GetByEmailAsync(string email)
    {
        return await _context.Players.FirstOrDefaultAsync(p => p.Email == email);
    }

}

