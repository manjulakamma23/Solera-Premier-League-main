using System.ComponentModel.DataAnnotations;

namespace Solera_Premier_League.DTOs
{
    public class TeamDTO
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

        [Required]
        public int? TeamHeadId { get; set; }

        [Required]
        public int? TournamentId { get; set; }

      
        public List<int>? PlayerIds { get; set; }
       
    }

}
