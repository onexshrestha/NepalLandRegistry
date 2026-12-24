
namespace LandMapping.Models
{
    public class HistoricalAreaMapping
    {
        public int Id { get; set; }

        public int HistoricalAreaId { get; set; }

        public int CurrentAreaId { get; set; }

        // Navigation properties
        public HistoricalArea HistoricalArea { get; set; } = null!;

        public CurrentArea CurrentArea { get; set; } = null!;
    }
}
