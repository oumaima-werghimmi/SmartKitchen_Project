using CuisineApp.Data;
using CuisineApp.DTOs;
using CuisineApp.DTOs.RecipeDTOs;
using CuisineApp.Models;
using Microsoft.EntityFrameworkCore;


namespace CuisineApp.Services
{
    public class RecipeService
    {
        private readonly ApplicationDbContext _context;

        public RecipeService(ApplicationDbContext Context)
        {
            _context = Context;
        }
        //Done
        public async Task<Recipe> AddRecipe(CreateRecipeDTO RecipeDTO)
        {     
            var recipeExist = await _context.Recipes.AnyAsync(r => r.Title == RecipeDTO.Title);
            
            if (recipeExist)
            {
                return null;
            }           

            else
            {
                var recipe = new Recipe
                {
                    Title = RecipeDTO.Title,
                    Calories = RecipeDTO.Calories,
                    Categories = RecipeDTO.Categories,
                    Cuisine = RecipeDTO.Cuisine,
                    Description = RecipeDTO.Description,
                    Difficulty = RecipeDTO.Difficulty,
                    Estimedcost = RecipeDTO.Estimedcost,
                    ImagePath = RecipeDTO.ImagePath,
                    Instructions = RecipeDTO.Instructions,
                    PreparationTime = RecipeDTO.PreparationTime,
                    RecipesIngrediant = RecipeDTO.Ingredients.Select(i => new RecipeIngrediant
                    {
                        IngrediantId = i.IngrediantId,
                        Quantity = i.Quantity
                    }).ToList()

                };
                _context.Recipes.Add(recipe);
                await _context.SaveChangesAsync();
                return recipe;
            }            
        }
        //Done
        public async Task<Ingrediant> AddIngrediant(Ingrediant ingr)
        {
            _context.Ingrediants.Add(ingr);
            await _context.SaveChangesAsync();
            return ingr;
        }
        //Done
        public async Task<List<Ingrediant>> GetAllIngrediants(string? search)   
        {
            var query = _context.Ingrediants.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var value = search.Trim();

                query = query.Where(i =>
                    EF.Functions.Like(i.Name, $"{value}%"));
            }

            return await query.ToListAsync();

        }

        public async Task<Recipe> UpdateRecipe(int id, Recipe recipe)
        {
            recipe.Id = id;
            _context.Recipes.Update(recipe);
            await _context.SaveChangesAsync();
            return recipe;
        }

        public async Task<String> DeleteRecipe(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
             _context.Recipes.Remove(recipe);
            return await _context.SaveChangesAsync() > 0 ? "Deleted With Success" : "Failed To Delete";
            
        }

        //Done
        public async Task<List<RecipeDTO>> GetAllrecipes(RecipeFilter? filter, int userId)
        {
            var query = _context.Recipes
                .AsNoTracking()
                .AsQueryable();

            // 🔹 Filters
            if (!string.IsNullOrEmpty(filter?.Cuisine))
                query = query.Where(r => EF.Functions.Like(r.Cuisine, $"%{filter.Cuisine.Trim()}%"));

            if (!string.IsNullOrEmpty(filter?.Title))
                query = query.Where(r => EF.Functions.Like(r.Title.ToLower(), $"%{filter.Title.ToLower().Trim()}%"));

            if (!string.IsNullOrEmpty(filter?.Category))
                query = query.Where(r => EF.Functions.Like(r.Categories, $"%{filter.Category}%"));

            if (!string.IsNullOrEmpty(filter?.Difficulty))
                query = query.Where(r => EF.Functions.Like(r.Difficulty, $"%{filter.Difficulty}%"));

            if (filter?.MaxCalories.HasValue == true)
                query = query.Where(r => r.Calories <= filter.MaxCalories.Value);

            if (filter?.MaxPreparationTime.HasValue == true)
                query = query.Where(r => r.PreparationTime <= filter.MaxPreparationTime.Value);

            // 🔹 Get user ingredient IDs
            var userIngredients = await _context.StockIngredients
                .Where(si => si.Stock.UserID == userId)
                .Select(si => si.IngrediantID)
                .ToListAsync();

            // 🔹 Step 1: Get data from DB (ONLY DATA, no logic)
            var recipes = await query
                .Select(r => new
                {
                    r.Id,
                    r.Title,
                    r.Description,
                    r.ImagePath,
                    r.Categories,
                    r.Calories,
                    r.PreparationTime,
                    r.Instructions,
                    r.Difficulty,
                    r.Cuisine,
                    r.Estimedcost,
                    r.CreatedAt,
                    Ingredients = r.RecipesIngrediant.Select(ri => new
                    {
                        ri.Id,
                        ri.IngrediantId,
                        ri.Quantity,
                        ri.Ingrediant.Name,
                        ri.Ingrediant.Icons,
                        ri.Ingrediant.EstimedPrice,
                        ri.Ingrediant.Unit,
                        ri.Ingrediant.Category
                    }).ToList()
                })
                .ToListAsync();

            // 🔹 Step 2: Apply business logic (match + missing)
            var result = recipes
                .Select(r =>
                {
                    var total = r.Ingredients.Count;

                    var matched = r.Ingredients
                        .Count(i => userIngredients.Contains(i.IngrediantId));

                    var missing = r.Ingredients
                        .Where(i => !userIngredients.Contains(i.IngrediantId))
                        .Select(i => new IngrediantDTO(
                            i.IngrediantId,
                            i.Name,
                            i.Icons,
                            i.EstimedPrice,
                            i.Unit,
                            i.Category,
                            i.Quantity
                        ))
                        .ToList();

                    var match = total == 0 ? 0 : (double)matched / total * 100;

                    return new RecipeDTO(
                        r.Id,
                        r.Title,
                        r.Description,
                        r.ImagePath,
                        r.Categories,
                        r.Calories,
                        r.PreparationTime,
                        r.Instructions,
                        r.Difficulty,
                        r.Cuisine,
                        r.Estimedcost,
                        r.CreatedAt,
                        matched,
                        missing,
                        total,
                        match,
                        r.Ingredients.Select(i => new IngrediantDTO(
                            i.IngrediantId,
                            i.Name,
                            i.Icons,
                            i.EstimedPrice,
                            i.Unit,
                            i.Category,
                            i.Quantity
                        )).ToList()
                    );
                })
                .OrderByDescending(r => r.Match)
                .ToList();

            return result;
        }

        //Done
        public async Task<RecipeDTOnoMissing> GetRecipeById(int id)
        {
            return await _context.Recipes.Where(r => r.Id == id).Select(r => new RecipeDTOnoMissing(
                r.Id,
                r.Title,
                r.Description,
                r.ImagePath,
                r.Categories,
                r.Calories,
                r.PreparationTime,
                r.Instructions,
                r.Difficulty,
                r.Cuisine,
                r.Estimedcost,
                r.CreatedAt,
                r.RecipesIngrediant
                .Select(
                    ri => new IngrediantDTO
                    (
                        ri.Id,
                        ri.Ingrediant.Name,
                        ri.Ingrediant.Icons,
                        ri.Ingrediant.EstimedPrice,
                        ri.Ingrediant.Unit,
                        ri.Ingrediant.Category,
                        ri.Quantity
                    )).ToList()
            )).FirstAsync();
        }        
    }
}
