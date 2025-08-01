using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
[Route("api/[controller]")]
[ApiController]
public class TournamentController : ControllerBase
{
    private readonly ITournamentService _service;
    public TournamentController(ITournamentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item == null ? NotFound() : Ok(item);
    }
    [Authorize(Roles = "Organization")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TournamentDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // ✅ Get the organizer name from the JWT token (i.e., Username)
        // var OrganizationFromToken = User.Identity?.Name;
        var OrganizationFromToken = User.FindFirstValue(ClaimTypes.Name);
        //User.FindFirstValue(ClaimTypes.Email);

        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrWhiteSpace(OrganizationFromToken))
            return Unauthorized("Organizer identity not found in token.");

        // ✅ Ensure the organization name in DTO matches the token
        if (!string.IsNullOrEmpty(dto.Organization) &&
            !string.Equals(dto.Organization, OrganizationFromToken, StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Organization name in request does not match the logged-in user's identity.");
        }

        // ✅ Parse the dates (if needed)
        DateTime startDate, endDate;
        try
        {
            startDate = DateTime.ParseExact(dto.StartDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            endDate = DateTime.ParseExact(dto.EndDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            return BadRequest("Date format must be dd/MM/yyyy.");
        }
        try { 
        var tournament = new Tournament
        {
            Name = dto.Name,
            LogoUrl = dto.LogoUrl,
            Organization = OrganizationFromToken,
            OrganizationPhone = dto.OrganizationPhone,
            StartDate = startDate.ToString("dd/MM/yyyy"),
            EndDate = endDate.ToString("dd/MM/yyyy"),
            Location = dto.Location,
            Description = dto.Description,
            Purpose = dto.Purpose,
            DurationInDays = dto.DurationInDays   
        };

        var created = await _service.CreateAsync(tournament);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TournamentDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Parse date strings
        DateTime startDate = DateTime.ParseExact(dto.StartDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        DateTime endDate = DateTime.ParseExact(dto.EndDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

        var tournament = new Tournament
        {
            Id = dto.Id,
            Name = dto.Name,
            StartDate = startDate.ToString(),
            EndDate = endDate.ToString(),
            Location = dto.Location,
            Description = dto.Description,
            LogoUrl = dto.LogoUrl,
            Organization = dto.Organization,
            OrganizationPhone=dto.OrganizationPhone,
            Purpose=dto.Purpose,
            DurationInDays = dto.DurationInDays
        };

        var updated = await _service.UpdateAsync(id, tournament);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
