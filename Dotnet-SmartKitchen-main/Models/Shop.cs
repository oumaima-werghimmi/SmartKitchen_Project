using System.ComponentModel.DataAnnotations;

namespace CuisineApp.Models
{
    public class Shop
    {
        [Key]
        public int ShopID { get; set; }

        [Required]
        public int UserID { get; set; }
        public Users? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<ShopIngrediants>? ShopIngrediants { get; set; }

    }
}
