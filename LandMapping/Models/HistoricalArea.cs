using System.ComponentModel.DataAnnotations;

namespace LandMapping.Models
{
    public class HistoricalArea
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string District { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string OldMunicipalityName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string OldWardNumber { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? Description { get; set; }

        public AreaBoundary? AreaBoundary { get; set; }

        public ICollection<HistoricalAreaMapping> AreaMappings
        { get; set; } = new List<HistoricalAreaMapping>();
    }
}