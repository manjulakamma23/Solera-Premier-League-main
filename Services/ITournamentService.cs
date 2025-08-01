using Solera_Premier_League.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITournamentService
{
    Task<List<Tournament>> GetAllAsync();
    Task<Tournament> GetByIdAsync(int id);
    Task<Tournament> CreateAsync(Tournament tournament);
    Task<Tournament> UpdateAsync(int id, Tournament tournament);
    Task<bool> DeleteAsync(int id);
}

