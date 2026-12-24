
using System.ComponentModel.DataAnnotations;

namespace LandMapping.Models
{
    public class HistoricalArea
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string OldAreaName { get; set; } = string.Empty;

        [StringLength(150)]
        public string? OldMunicipalityName { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        // Navigation properties
        public AreaBoundary? AreaBoundary { get; set; }

        public ICollection<HistoricalAreaMapping> AreaMappings { get; set; }
            = new List<HistoricalAreaMapping>();
    }
}
