using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Solera_Premier_League.Models
{
    public class Player
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        public string City {  get; set; }

        [Required]
        
         public string? Role { get; set; }
         [Required]
        // public String TeamName { get; set; }

        // Nullable initially, team will pick the player later

        
        public int? TeamId { get; set; }

        [ForeignKey("TeamId")]
        public Team? Team { get; set; }

        //public int UserId {  get; set; }
        //[ForeignKey("UserId")]
        //public User User { get; set; }
    }
}



