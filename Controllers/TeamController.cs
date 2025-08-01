using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using Solera_Premier_League.Services;

[Route("api/[controller]")]
[ApiController]
public class TeamController : ControllerBase
{
    private readonly ITeamService _service;
    private readonly SPLDbContext _context;
    private readonly IPlayerService _playerService;

    public TeamController(ITeamService service, SPLDbContext context,IPlayerService playerService)
    {
        _service = service;
        _context = context;
        _playerService = playerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var teams = await _service.GetAllAsync();
        return Ok(teams);

    }
        //=> Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        var team = new TeamDTO
        {
            Id = item.Id,
            TeamName = item.TeamName,
            City = item.City,
            LogoUrl = item.LogoUrl,
            CaptainName = item.CaptainName,
            PhoneNumber = item.PhoneNumber,
            TeamHeadId = item.TeamHeadId,
            TournamentId = item.TournamentId,
            PlayerIds = item.Players?.Select(p => p.Id).ToList()
        };

        return Ok(team); 
    }


    //[HttpGet("{id}")]
    //public async Task<IActionResult> Get(int id)
    //{
    //    var item = await _service.GetByIdAsync(id);

    //    var team = new TeamDTO
    //    {
    //        TeamName = item.TeamName,
    //        City = item.City,
    //        LogoUrl = item.LogoUrl,
    //        CaptainName = item.CaptainName,
    //        PhoneNumber = item.PhoneNumber,
    //        TeamHeadId = item.TeamHeadId,
    //        TournamentId = item.TournamentId,
    //        PlayerIds = item.Players.Select(player => player.Id).ToList()
    //    };



    //    return item == null ? NotFound() : Ok(id);
    //}
    [Authorize(Roles = "TeamHead")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TeamDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await _context.Teams.AnyAsync(t => t.TeamName == dto.TeamName))
        {
            return Conflict("Team name already exists. Please choose a different name.");
        }

        // ✅ Unique TeamHeadId Check
        if (await _context.Teams.AnyAsync(t => t.TeamHeadId == dto.TeamHeadId))
        {
            return Conflict("This TeamHead is already assigned to a team.");
        }
        var allPlayers = await _playerService.GetAllAsync();
        foreach (var p in allPlayers)
        {
            Console.WriteLine($"Player: Id={p.Id}, Name={p.Name}");
        }

        List<PlayerDTO> players = new();

        if (dto.PlayerIds != null && dto.PlayerIds.Any())
        {
            foreach (var playerId in dto.PlayerIds)
            {
                var player = await _playerService.GetByIdAsync(playerId);

                if (player == null)
                {
                    return NotFound($"Player not found with ID: {playerId}");
                }
                players.Add(player);
            }
        }

        var created = await _service.CreateAsync(dto);

        var team = new TeamDTO
        {
            TeamName = created.TeamName,
            City = created.City,
            LogoUrl = created.LogoUrl,
            CaptainName = created.CaptainName,
            PhoneNumber = created.PhoneNumber,
            TeamHeadId = created.TeamHeadId,
            TournamentId = created.TournamentId,
            PlayerIds = created.Players.Select(player => player.Id).ToList()
        };

        return CreatedAtAction("Get",new { id=created.Id},team);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TeamDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        List<Player> players = new();
        if (dto.PlayerIds != null && dto.PlayerIds.Any())
        {
            //Temprory
            var allPlayers = await _context.Players.ToListAsync();
            foreach (var p in allPlayers)
                Console.WriteLine($"Player Id={p.Id}, TeamId={(p.TeamId.HasValue ? p.TeamId.Value.ToString() : "NULL")}");

            // Also log team head and tournament for updates

            players = await _context.Players
                .Where(p => dto.PlayerIds.Contains(p.Id))
                .ToListAsync();

            var notFoundIds = dto.PlayerIds.Except(players.Select(p => p.Id)).ToList();
            if (notFoundIds.Any())
                return NotFound($"Players not found with IDs: {string.Join(",", notFoundIds)}");
        }

        var team = new Team
        {
            Id = id,
            TeamName = dto.TeamName,
            City = dto.City,
            LogoUrl = dto.LogoUrl,
            CaptainName = dto.CaptainName,
            PhoneNumber = dto.PhoneNumber,
            TeamHeadId = dto.TeamHeadId,
            TournamentId = dto.TournamentId,
            Players = players
        };

        var updated = await _service.UpdateAsync(id, team);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}




//using Microsoft.AspNetCore.Mvc;
//using Solera_Premier_League.Models;

//[Route("api/[controller]")]
//[ApiController]
//public class TeamController : ControllerBase
//{
//    private readonly ITeamService _service;
//    public TeamController(ITeamService service) => _service = service;

//    [HttpGet]
//    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

//    [HttpGet("{id}")]
//    public async Task<IActionResult> Get(int id)
//    {
//        var item = await _service.GetByIdAsync(id);
//        return item == null ? NotFound() : Ok(item);
//    }

//    [HttpPost]
//    public async Task<IActionResult> Create([FromBody] Team team)
//    {
//        if (!ModelState.IsValid) return BadRequest(ModelState);
//        var created = await _service.CreateAsync(team);
//        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
//    }

//    [HttpPut("{id}")]
//    public async Task<IActionResult> Update(int id, [FromBody] Team team)
//    {
//        if (!ModelState.IsValid) return BadRequest(ModelState);
//        var updated = await _service.UpdateAsync(id, team);
//        return updated == null ? NotFound() : Ok(updated);
//    }

//    [HttpDelete("{id}")]
//    public async Task<IActionResult> Delete(int id)
//    {
//        var deleted = await _service.DeleteAsync(id);
//        return deleted ? NoContent() : NotFound();
//    }
//}

