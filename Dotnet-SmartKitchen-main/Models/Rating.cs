using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuisineApp.Models
{
    public class Rating
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int RecipeId { get; set; }

        [Required]
        public double Score { get; set; }

        public DateTime CreatedAt = DateTime.UtcNow;

        [ForeignKey(nameof(UserId))]
        public Users user;

        [ForeignKey(nameof(RecipeId))]
        public Recipe recipe;
    }
}
