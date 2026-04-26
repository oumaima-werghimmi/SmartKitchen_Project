using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuisineApp.Models
{
    public class Recipe
    {

        [Key]
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [MaxLength(260)]
        public string ImagePath { get; set; }

        [Required]
        public string Categories { get; set; }

        [Required]
        public int Calories { get; set; }

        [Required]
        public int PreparationTime { get; set; }

        [Required]
        public string Instructions { get; set; }

        [Required]
        public string Difficulty { get; set; }

        [Required]
        public string Cuisine { get; set; }

        [Required]
        public double Estimedcost { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<RecipeIngrediant> RecipesIngrediant { get; set; }

    }
}
