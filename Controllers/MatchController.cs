using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Services;

[Route("api/[controller]")]
[ApiController]
public class MatchController : ControllerBase
{
    private readonly IMatchService _service;
    private readonly SPLDbContext _context;


    public MatchController(IMatchService service, SPLDbContext context)
    {
        _service = service;
        _context = context;
    }

    [HttpPost]
    [Authorize(Roles = "Organization")]
    public async Task<IActionResult> CreateMatch([FromBody] MatchDTO dto)
    {
        var result = await _service.CreateMatchAsync(dto,User);
        if (result.Contains("success"))
            return Ok(result);
        return BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMatches()
    {
        // Optional: return all matches
        var matches = await _context.Matches
            .Include(m => m.Team1)
            .Include(m => m.Team2)
            .ToListAsync();

        return Ok(matches);
    }
}

