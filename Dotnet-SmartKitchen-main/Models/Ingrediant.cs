using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CuisineApp.Models
{
    public class Ingrediant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Icons { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public Double EstimedPrice { get; set; } = Double.PositiveInfinity;

        [Required]
        public String Unit { get; set; }

        [Required]
        public string Category { get; set; }

        public List<RecipeIngrediant>? RecipesIngrediant { get; private set; }
       
        public List<StockIngredient>? StocksIngrediant { get; set; }

        public List<Shop>? ShopIngredients { get; set; }
    }
}
