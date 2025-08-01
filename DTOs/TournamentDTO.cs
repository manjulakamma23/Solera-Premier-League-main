using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Swashbuckle.AspNetCore.Annotations;

namespace Solera_Premier_League.DTOs
{
    public class TournamentDTO
    {
        public int Id { get; set; }  // ✅ Add Tournament ID (no validation needed here)

        [Required(ErrorMessage = "Tournament name is required.")]
        [StringLength(100, ErrorMessage = "Tournament name can't exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
        [Url(ErrorMessage = "Invalid logo URL format.")]
        public string? LogoUrl { get; set; }

        [StringLength(100, ErrorMessage = "Organization name can't exceed 100 characters.")]
        public string? Organization { get; set; }
        [Phone(ErrorMessage = "Invalid phone number.")]
        public string? OrganizationPhone { get; set; }
        [StringLength(300, ErrorMessage = "Purpose can't exceed 300 characters.")]
        public string? Purpose { get; set; }

        [SwaggerSchema(Format = null, Description = "Start Date in dd/MM/yyyy")]
        [Required]
        [DateRangeValidation(ErrorMessage = "Start Date must be between 01/01/2025 and 31/12/2027")]
        public string StartDate { get; set; }

        [SwaggerSchema(Format = null, Description = "End Date in dd/MM/yyyy")]
        [Required]
        [DateRangeValidation(ErrorMessage = "End Date must be between 01/01/2025 and 31/12/2027")]
        public string EndDate { get; set; }
        //[Required(ErrorMessage = "Start date is required.")]
        //[DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        //public DateTime StartDate { get; set; }

        //[Required(ErrorMessage = "End date is required.")]
        //[DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        //public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description can't exceed 500 characters.")]
        public string? Description { get; set; }
        [SwaggerSchema(Description = "Duration of the tournament in days")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationInDays { get; set; }

    }
}
