using CuisineApp.DTOs;
using CuisineApp.DTOs.RecipeDTOs;
using CuisineApp.Models;
using CuisineApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CuisineApp.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RecipeController : ControllerBase
    {
        private readonly RecipeService _recipeService;

        public RecipeController(RecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        //Done : Add Recipe, also make sure that the recipe is not exist before
        [HttpPost]
        public async Task<ActionResult> SaveRecipe([FromBody] CreateRecipeDTO recipe)
        {    
            var result  = await _recipeService.AddRecipe(recipe);
            if(result != null)
            {
                return Ok(new { message = "Recipe added successfully." });
            }
            else
            {
                return BadRequest(new { message = "Failed to add recipe, Recipe Exists! or recipe title is too long." });
            }   
        }

        //Done : Add ingrediant To database
        [HttpPost]
        public async Task<ActionResult> AddIngrediants([FromBody] Ingrediant ingr)
        {
            var result = await _recipeService.AddIngrediant(ingr);
            if (result != null)
            {
                return Ok(new { message = "Ingrediant added successfully." });
            }
            else
            {
                return BadRequest(new { message = "Failed to add ingrediant." });
            }
        }
        
        //Get Ingrediants From Database to facilate User Suggestion
        [HttpGet]
        public async Task<ActionResult<List<Ingrediant>>> GetAllIngrediants([FromQuery] string? Search)
        {
            var result = await _recipeService.GetAllIngrediants(Search);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(new { message = "No ingrediant Found." });
            }
        }

        //Done, the main recipe display with advanced search filtring.
        [HttpGet]
        public async Task<ActionResult<RecipeDTO>> GetAllRecipeByFilter([FromQuery] RecipeFilter Filter)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var UserId = int.Parse(userIdClaim.Value);

            var result = await _recipeService.GetAllrecipes(Filter, UserId);
            if (result != null || result.Any())
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(new { message = "No recipe Found." });
            }

        }

        //Done
        [HttpGet("{id}")]
        public async Task<ActionResult<RecipeDTOnoMissing>> GetRecipeByid(int id)
        {
            var recipe = await _recipeService.GetRecipeById(id);
            if (recipe == null)
            {
                return NotFound(new { message = "Recipe not found." });
            }
            return Ok(recipe);
        } 
    }
}
