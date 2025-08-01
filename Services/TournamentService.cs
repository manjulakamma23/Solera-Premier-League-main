using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.Models;

public class TournamentService : ITournamentService
{
    private readonly SPLDbContext _context;
    public TournamentService(SPLDbContext context) => _context = context;

    public async Task<List<Tournament>> GetAllAsync() => await _context.Tournaments.ToListAsync();

    public async Task<Tournament> GetByIdAsync(int id) => await _context.Tournaments.FindAsync(id);

    public async Task<Tournament> CreateAsync(Tournament tournament)
    {
        var existing = await _context.Tournaments
       .FirstOrDefaultAsync(t => t.Name == tournament.Name);

        if (existing != null)
            throw new Exception("Tournament name already exists.");

        _context.Tournaments.Add(tournament);
        await _context.SaveChangesAsync();
        return tournament;
    }

    public async Task<Tournament> UpdateAsync(int id, Tournament tournament)
    {
        var existing = await _context.Tournaments.FindAsync(id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(tournament);
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament == null) return false;

        _context.Tournaments.Remove(tournament);
        await _context.SaveChangesAsync();
        return true;
    }
}
