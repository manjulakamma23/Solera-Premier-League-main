using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Solera_Premier_League.Models

{
    public class Team
    {
        public int Id { get; set; }

        [Required]
        public string TeamName { get; set; }

        [Required]
        public string City { get; set; }

        public string LogoUrl { get; set; }

        [Required]
        public string CaptainName { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be a 10-digit number.")]
        public string PhoneNumber { get; set; }

        // Foreign key to User (Team Head)
        //[Required]
        //public int TeamHeadId { get; set; }
        [ForeignKey("TeamHeadId")]
        public int? TeamHeadId { get; set; }
        [Required]
        public int? TournamentId { get; set; }

        [ForeignKey("TournamentId")]
        public Tournament? Tournament { get; set; }

        
        //public User TeamHead { get; set; }

        // Navigation property for players in the team
        public ICollection<Player> Players { get; set; }
    }
}

