using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KingStoreApp.Models
{
    public class Preorders
    {
        public int Id { get; set; }
        public string? Title { get; set; }

        public string? Memory { get; set; }

        public string? Color { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        public string? WhereFrom { get; set; }
        public string? Where { get; set; }

        public DateOnly? ReleaseDate { get; set; }

        public DateOnly? ArrivalDate { get; set; }

        public string? LineCode { get; set; }
    }
}
