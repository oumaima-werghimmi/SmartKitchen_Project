using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace CuisineApp.Models
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }

        public string? Status { get; set; }

        [Required]
        public int UserID { get; set; }
        public Users? User { get; set; }

        [Required]
        public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

        public List<StockIngredient>? StockIngredient { get; set; }

    }
    
}
