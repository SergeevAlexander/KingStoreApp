using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace KingStoreApp.Models
{
    public class Votkinsk
    {
        public int Id { get; set; }
        public string? Title { get; set; }

        public string? Memory { get; set; }

        public string? Color { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal Price { get; set; }

        public Boolean Sold  { get; set; } = true;

        public DateOnly? ReleaseDate { get; set; }

        public DateOnly? SoldDate { get; set; }

        public  string? LineCode { get; set; }


    }
}
