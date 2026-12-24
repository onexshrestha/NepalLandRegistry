
using System.ComponentModel.DataAnnotations;

namespace LandMapping.Models
{
    public class CurrentArea
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Province { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string District { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Municipality { get; set; } = string.Empty;

        [Required]
        public int WardNumber { get; set; }

        // Navigation property
        public ICollection<HistoricalAreaMapping> AreaMappings { get; set; }
            = new List<HistoricalAreaMapping>();
    }
}
