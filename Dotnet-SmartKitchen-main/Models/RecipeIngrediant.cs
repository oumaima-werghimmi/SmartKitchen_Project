using System.ComponentModel.DataAnnotations;

namespace CuisineApp.Models
{
    public class RecipeIngrediant
    {
        [Key]
        public int Id { get; set; }

        
        public int RecipeId { get; set; }
        public Recipe Recipe { get; set; }

        
        public int IngrediantId { get; set; }
        public Ingrediant Ingrediant { get; set; }

        [Required]
        public int Quantity { get; set; }

    }
}
