using CuisineApp.Models;

namespace CuisineApp.DTOs
{
    public class CreateRecipeDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Categories { get; set; }
        public int Calories { get; set; }
        public int PreparationTime { get; set; }
        public string Instructions { get; set; }
        public string Difficulty { get; set; }
        public string Cuisine { get; set; }
        public double Estimedcost { get; set; }

        public List<CreateRecipeIngrediantDTO> Ingredients { get; set; }
    }
}
