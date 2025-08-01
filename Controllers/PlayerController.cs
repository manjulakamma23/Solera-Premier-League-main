using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using Solera_Premier_League.Services;
using System.Security.Claims;
namespace Solera_Premier_League.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _service;
        private readonly SPLDbContext _context;
        public PlayerController(IPlayerService service, SPLDbContext context)
        {
            _service = service;
            _context = context;
        }

        // GET: api/player
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var players = await _service.GetAllAsync();
            //var result = players.Select(p => new PlayerDTO
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Email = p.Email,
            //    City=p.City,
            //    Role=p.Role,
            //    TeamId=p.TeamId
            //});

            return Ok(players);
        }

        // GET: api/player/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var player = await _service.GetByIdAsync(id);
            if (player == null)
                return NotFound();

            var result = new PlayerDTO
            {
                Id = player.Id,
                Name = player.Name,
                Email = player.Email,
                City=player.City,
                Role=player.Role,
            };

            return Ok(result);
        }
        [Authorize(Roles = "Player,TeamHead")]
        // POST: api/player
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PlayerDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            Console.WriteLine(User);
            var loggedInEmail = User.Identity.Name;
            if (string.IsNullOrEmpty(loggedInEmail))
                return Unauthorized("User email not found in token.");
            if (!string.Equals(dto.Email, loggedInEmail, StringComparison.OrdinalIgnoreCase))
                return BadRequest("Email in request does not match logged-in user's email.");
            var existingPlayer = await _service.GetByEmailAsync(dto.Email);
            if (existingPlayer != null)
                return Conflict("Player already registered with this email.");

            if (dto.TeamId.HasValue)
            {
                var existingInTeam = await _context.Players
                    .FirstOrDefaultAsync(p => p.Id == dto.Id && p.TeamId != null);
                if (existingInTeam != null)
                    return Conflict("Player is already assigned to another team.");
            }
            var player = new Player
            {
                Name = dto.Name,
                Email = dto.Email,
                City = dto.City,
                Role = dto.Role,
                TeamId = null  // Not assigned yet
            };

            var created = await _service.CreateAsync(player);

            dto.Id = created.Id; // Set Id to return in response

            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        // PUT: api/player/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PlayerDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var player = new Player
            {
                Id = id,
                Name = dto.Name,
                Email = dto.Email, 
                City = dto.City,
                Role = dto.Role
                
            };

            var updated = await _service.UpdateAsync(id, player);
            if (updated == null)
                return NotFound();

            dto.Id = updated.Id;
            return Ok(dto);
        }

        // DELETE: api/player/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}






//using Microsoft.AspNetCore.Mvc;
//using Solera_Premier_League.Models;

//[Route("api/[controller]")]
//[ApiController]
//public class PlayerController : ControllerBase
//{
//    private readonly IPlayerService _service;
//    public PlayerController(IPlayerService service) => _service = service;

//    [HttpGet]
//    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

//    [HttpGet("{id}")]
//    public async Task<IActionResult> Get(int id)
//    {
//        var item = await _service.GetByIdAsync(id);
//        return item == null ? NotFound() : Ok(item);
//    }

//    [HttpPost]
//    public async Task<IActionResult> Create([FromBody] Player player)
//    {
//        if (!ModelState.IsValid) return BadRequest(ModelState);
//        var created = await _service.CreateAsync(player);
//        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
//    }

//    [HttpPut("{id}")]
//    public async Task<IActionResult> Update(int id, [FromBody] Player player)
//    {
//        if (!ModelState.IsValid) return BadRequest(ModelState);
//        var updated = await _service.UpdateAsync(id, player);
//        return updated == null ? NotFound() : Ok(updated);
//    }

//    [HttpDelete("{id}")]
//    public async Task<IActionResult> Delete(int id)
//    {
//        var deleted = await _service.DeleteAsync(id);
//        return deleted ? NoContent() : NotFound();
//    }
//}

