
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Solera_Premier_League.Models

{
    public class Tournament
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string LogoUrl { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Purpose { get; set; }
        [Required]
        public string Location { get; set; }

        [Required]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationInDays { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be a 10-digit numeric value.")]
        public string OrganizationPhone { get; set; }
        [SwaggerSchema(Format = null, Description = "Start Date in dd/MM/yyyy")]
        [Required]
        [DateRangeValidation(ErrorMessage = "Start Date must be between 01/01/2025 and 31/12/2027")]
        public string StartDate { get; set; }
        [SwaggerSchema(Format = null, Description = "end Date in dd/MM/yyyy")]
        [Required]
        [DateRangeValidation(ErrorMessage = "End Date must be between 01/01/2025 and 31/12/2027")]
        public string EndDate { get; set; }

        [Required]
        public string Organization { get; set; }
    }
}

