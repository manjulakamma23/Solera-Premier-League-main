using Solera_Premier_League.Models;
using System.ComponentModel.DataAnnotations;

namespace Solera_Premier_League.DTOs
{
    public class RegisterDTO
    {
        public string Username { get; set; }= string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
       // [EnumDataType(typeof(RoleType))]
        public string Role { get; set; } = string.Empty;
    }
}
