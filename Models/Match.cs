using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Solera_Premier_League.Models
{
    public class Match
    {
        public int Id { get; set; }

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


        [Required]
        public string Location { get; set; }
        [ForeignKey(nameof(Team1Id))]
        public Team? Team1 { get; set; }
        [ForeignKey(nameof(Team2Id))]
        public Team? Team2 { get; set; }
    }
}
