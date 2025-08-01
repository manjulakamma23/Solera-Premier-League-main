using System.ComponentModel.DataAnnotations;

namespace Solera_Premier_League.DTOs
{
    public class MatchDTO
    {
        [Required]
        public int Team1Id { get; set; }
        [Required]
        public int Team2Id { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime MatchDate { get; set; }

        [Required]
        public string MatchTime { get; set; } = string.Empty;
        public string Location { get; set; }
    }
}
