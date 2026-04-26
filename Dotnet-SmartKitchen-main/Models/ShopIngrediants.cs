using System.ComponentModel.DataAnnotations;

namespace CuisineApp.Models
{
    public class ShopIngrediants
    {
        [Key]
        public int Id { get; set; }

        public int? ShopID { get; set; }
        public Shop? Shop { get; set; }

        [Required]
        public int IngrediantID { get; set; }
        public Ingrediant? Ingrediant { get; set; }

        [Required]
        public int Quantity { get; set; }
        
        public string? Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
