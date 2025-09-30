using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KingStoreApp.Models
{
    public class Remont
    {
        public int Id { get; set; }
        public string? Title { get; set; }

        public string? Memory { get; set; }

        public string? Color { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        public Boolean Ready { get; set; } = true;

        public DateOnly? ReleaseRemontDate { get; set; }

        public DateOnly? LastRemontDate { get; set; }

        public string? LineCode { get; set; }
    }
}
