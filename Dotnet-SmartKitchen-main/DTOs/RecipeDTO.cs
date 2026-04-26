using CuisineApp.Models;
using System.ComponentModel.DataAnnotations;

namespace CuisineApp.DTOs
{
    public record RecipeDTO
    (
        int Id,
        string Title,
        string Description,
        string ImagePath,
        string Categories,
        int Calories,
        int PreparationTime,
        string Instructions,
        string Difficulty,
        string Cuisine,
        double Estimedcost,
        DateTime CreatedAt,
        int Matched,
        List<IngrediantDTO> Missing,
        int Total,
        double Match,
        List<IngrediantDTO> Ingredients
     );

   
}
