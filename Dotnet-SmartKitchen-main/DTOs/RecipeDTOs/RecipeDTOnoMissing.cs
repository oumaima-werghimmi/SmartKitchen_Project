namespace CuisineApp.DTOs.RecipeDTOs
{
    public record RecipeDTOnoMissing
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
        List<IngrediantDTO> Ingredients
     );
}
