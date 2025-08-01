using System.ComponentModel.DataAnnotations;

namespace Solera_Premier_League.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        //[StringLength(50)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string PasswordHash { get; set; }

        [Required]
       // [RegularExpression("^(Organization|TeamHead|Player)$", ErrorMessage = "Role must be either Organization, TeamHead, or Player.")]
        public string Role { get; set; }
        public string? Organization { get; set; }

    }
}
