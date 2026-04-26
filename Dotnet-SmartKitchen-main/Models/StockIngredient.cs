using System.ComponentModel.DataAnnotations;

namespace CuisineApp.Models
{
    public class StockIngredient
    {
        public int Id { get; set; }

        [Required]
        public int StockID { get; set; }
        public Stock? Stock { get; set; }

        [Required]
        public int IngrediantID { get; set; }
        public Ingrediant? Ingrediant { get; set; }

        [Required]
        public int Quantity {  get; set; }

        [Required]
        public DateOnly ExpireDate { get; set; }

    }
}
