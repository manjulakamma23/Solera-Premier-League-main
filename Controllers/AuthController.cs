using Microsoft.AspNetCore.Mvc;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using Solera_Premier_League.Services;

namespace Solera_Premier_League.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
             if (!RoleTypeHelper.IsValid(dto.Role))
    {
        return BadRequest($"Invalid role. Valid roles are: {RoleTypeHelper.GetValidRoles()}");
    }

    var parsedRole = RoleTypeHelper.Parse(dto.Role);

    var result = await _authService.RegisterAsync(dto.Username, dto);

    return result.Success ? Ok(result) : BadRequest(result.Message);
            
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var result = await _authService.LoginAsync(dto);
            //  if (result == "Invalid credentials")
            if (result == null || result.Token == null)
            {
                return Unauthorized(result);
            }
           return Ok(new { Token = result.Token, Role=result.Role });
         // return Ok(result);
        }
    }
}

