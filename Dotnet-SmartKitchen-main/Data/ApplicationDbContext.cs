using CuisineApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CuisineApp.Data
{
    public class ApplicationDbContext:DbContext
    {
       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) { 
       }
        public DbSet<Users> User { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingrediant> Ingrediants { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<RecipeIngrediant> RecipeIngrediants { get; set; }
        public DbSet<StockIngredient> StockIngredients { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<ShopIngrediants> ShopInregiants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>()
                .HasOne(u => u.Stock)
                .WithOne(s => s.User)
                .HasForeignKey<Stock>(s => s.UserID);
        }
    }
}
