using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Solera_Premier_League.Data;
using Solera_Premier_League.Models;

namespace Solera_Premier_League.Services
{
    public class UserService : IUserService
    {
        private readonly SPLDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(SPLDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<string> RegisterUserAsync(User user, string passwordHash)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
            if (existingUser != null)
                return "exists";

            user.PasswordHash = _passwordHasher.HashPassword(user, passwordHash);
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return "success";
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
