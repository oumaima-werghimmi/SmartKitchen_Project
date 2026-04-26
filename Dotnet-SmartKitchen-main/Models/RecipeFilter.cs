namespace CuisineApp.Models
{
    public class RecipeFilter
    {
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? Cuisine { get; set; }
        public string? Difficulty { get; set; }
        public int? MaxCalories { get; set; }
        public int? MaxPreparationTime { get; set; }
    }
}
