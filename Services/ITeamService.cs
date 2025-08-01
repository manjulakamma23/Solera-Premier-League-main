using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITeamService
{
  Task<List<TeamGetAllDTO>> GetAllAsync();
    Task<Team> GetByIdAsync(int id);
    Task<Team> CreateAsync(TeamDTO dto);
    Task<Team> UpdateAsync(int id, Team team);
    Task<bool> DeleteAsync(int id);
}

