
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LandMapping.Models
{
    public class AreaBoundary
    {
        public int Id { get; set; }

        [Required]
        public int HistoricalAreaId { get; set; }

        [Required]
        public string GeoJsonData { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ValidateNever]
        public HistoricalArea HistoricalArea { get; set; } = null!;
    }
}
