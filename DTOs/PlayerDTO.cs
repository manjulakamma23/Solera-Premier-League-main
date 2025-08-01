using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Solera_Premier_League.DTOs
{
    public class PlayerDTO
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        // public string TeamName {  get; set; }

        public int? TeamId { get; set; }
        public string? Role { get; set; }
    }
}
