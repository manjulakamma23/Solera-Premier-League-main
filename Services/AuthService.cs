using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Solera_Premier_League.Data;
using Solera_Premier_League.DTOs;
using Solera_Premier_League.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Solera_Premier_League.Services
{
    public class AuthService: IAuthService
    {
        private readonly SPLDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(SPLDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<User?> UserExistsAsync(string username, string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username || u.Email == email);
        }

        public bool IsValidRole(string role)
        {
            var allowed = new[] { "Organization", "TeamHead", "Player" };
            return allowed.Contains(role);
        }
        public async Task<RegisterResponse> RegisterAsync(string username, RegisterDTO dto)
        {
            // Validate role
            if (!Enum.TryParse<RoleType>(dto.Role, true, out var parsedRole))
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "Role must be one of the following: Player, Organization, or TeamHead."
                };
            }

            // Check if user already exists
            var existingUser = await UserExistsAsync(dto.Username, dto.Email);
            if (existingUser != null)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "Username or email already exists."
                };
            }

            // Create new user
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
               // PasswordHash = dto.PasswordHash,
                Role = parsedRole.ToString(),
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new RegisterResponse
            {
                Success = true,
                Message = "User registered successfully."
            };
        }


        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user == null)
                return new AuthResponseDTO { Message = "Invalid Credentials" };
            var allowedRoles = new[] { "Player", "Organization", "TeamHead" };
            if (!allowedRoles.Contains(user.Role))
                return null;
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return new AuthResponseDTO { Message = "Invalid Credentials" };

            // JWT Token creation
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                //new Claim(ClaimTypes.Name, user.Username),
                new Claim("Organization", user.Organization ?? "")

            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(48),
                signingCredentials: creds
            );
            return new AuthResponseDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Role = user.Role
            };

            // return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
