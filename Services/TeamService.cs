using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;

public class TeamService : ITeamService
{
    private readonly SPLDbContext _context;
    private readonly IPlayerService _playerService;
    public TeamService(SPLDbContext context, IPlayerService playerService)
    {
        _context = context;
        _playerService = playerService;
    }



    //public async Task<List<Team>> GetAllAsync() =>
    //    await _context.Teams.Include(t => t.Tournament)
    //    .Include(t => t.Players)
    //     .Include(t => t.TeamHead)
    //     .ToListAsync();
    public async Task<List<TeamGetAllDTO>> GetAllAsync()
    {
        return await _context.Teams
            .Select(t => new TeamGetAllDTO
            {
                Id = t.Id,
                TeamName = t.TeamName
            })
            .ToListAsync();
    }

    public async Task<Team> GetByIdAsync(int id) =>
        await _context.Teams.Include(t => t.Tournament)
        .Include(t => t.Players)
         //.Include(t => t.TeamHead)
        .FirstOrDefaultAsync(t => t.Id == id);


    //public Player ToPlayer(PlayerDTO dto)
    //{

    //}
    public async Task<Team> CreateAsync(TeamDTO dto)
    {
        var teamHead = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.TeamHeadId && u.Role == "TeamHead");
        if (teamHead == null)
            throw new Exception("Invalid TeamHeadId or user is not a TeamHead");

        var team = new Team
        {
            TeamName = dto.TeamName,
            City = dto.City,
            LogoUrl = dto.LogoUrl,
            CaptainName = dto.CaptainName,
            PhoneNumber = dto.PhoneNumber,
            TeamHeadId = dto.TeamHeadId,
            TournamentId = dto.TournamentId,
            Players = new List<Player>()
        };

        if (dto.PlayerIds != null && dto.PlayerIds.Any())
        {
            var freePlayers = await _context.Players
                .Where(p => dto.PlayerIds.Contains(p.Id) && p.TeamId == null) // only unassigned
                .ToListAsync();

            foreach (var player in freePlayers)
            {
                player.TeamId = team.Id;      // associate player to team
                team.Players.Add(player);     // also add to team.Players list
            }
        }

        _context.Teams.Add(team);
        await _context.SaveChangesAsync();

        return await _context.Teams
            .Include(t => t.Players) // include players in response
            .FirstOrDefaultAsync(t => t.Id == team.Id);
    }


    /* public async Task<Team> CreateAsync(TeamDTO dto)
     {
         var teamHead = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.TeamHeadId && u.Role == "TeamHead");
         if (teamHead == null)
             throw new Exception("Invalid TeamHeadId or user is not a TeamHead");

         // Create Team entity
         var team = new Team
         {
             TeamName = dto.TeamName,
             City = dto.City,
             LogoUrl = dto.LogoUrl,
             CaptainName = dto.CaptainName,
             PhoneNumber = dto.PhoneNumber,
             TeamHeadId = dto.TeamHeadId,
             TournamentId = dto.TournamentId,
             Players = new List<Player>()
         };
         if (dto.PlayerIds != null && dto.PlayerIds.Any())
         {
             //var players = await _context.Players.Select<Player, PlayerDTO>(p => new PlayerDTO
             //{
             //    Id = p.Id,
             //    City = p.City,
             //    Email = p.Email,
             //    Name = p.Name,
             //    Role = p.Role,
             //    TeamId = p.TeamId == 1 ? p.TeamId : null
             //}).Where(p => dto.PlayerIds.Contains(p.Id)).ToListAsync();
             ////foreach (var playerId in dto.PlayerIds)
             ////{
             ////    var player = await _context.Players.FindAsync(playerId);
             ////    if (player != null)


             foreach (var playerId in dto.PlayerIds)
             {
                 PlayerDTO playerDtos = await _playerService.GetByIdAsync(playerId);
                 List<Player> k  =await  _context.Players.Where(p=>p.TeamId==null).ToListAsync();
                 //Player playerInstance = _context.Players.Find(p.Id); // FirstOrDefault(player => player.Id == p.Id);
                 //Player playerInstance = new Player
                 //{
                 //    Id = p.Id,
                 //    City = p.City,
                 //    Email = p.Email,


                 //};



                 foreach(var player in k)
                 {
                     if (k != null && k.Any(playerItem=>playerItem.Id==playerId))
                     {
                         team.Players.Add(player);

                     } 

                 } // assign team to player


             }
         }

         _context.Teams.Add(team);

         await _context.SaveChangesAsync();
         Console.WriteLine("Saved successfully");
         return team;
     } */
    public async Task<Team> UpdateAsync(int id, Team UpdatedTeam)
    {
        var existing = await _context.Teams.FindAsync(id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(UpdatedTeam);
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team == null) return false;

        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();
        return true;
    }
}

