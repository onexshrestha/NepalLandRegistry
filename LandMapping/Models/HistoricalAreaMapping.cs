
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LandMapping.Models
{
    public class HistoricalAreaMapping
    {
        public int Id { get; set; }

        public int HistoricalAreaId { get; set; }

        public int CurrentAreaId { get; set; }

        // Navigation properties
       [ValidateNever]
        public HistoricalArea HistoricalArea { get; set; } = null!;
        [ValidateNever]
        public CurrentArea CurrentArea { get; set; } = null!;
    }
}
