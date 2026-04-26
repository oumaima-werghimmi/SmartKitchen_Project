using CuisineApp.DTOs;
using CuisineApp.Models;
using CuisineApp.Services;
using CuisineApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CuisineApp.Controllers
{
    [Authorize(Roles = "USER")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userServices;

        private readonly RecipeService _recipeService;

        public UserController(IUserServices userServices, RecipeService recipeService)
        {
            _userServices = userServices;
            _recipeService = recipeService;
        }


        [HttpGet("getAll")]
        public async Task<ActionResult> GetAllUsers()
        {
            return Ok(await _userServices.getAllUsersAsync());
        }

        [HttpPost("save")]
        public async Task<ActionResult> SaveUser(Users user)
        {
            return Ok(await _userServices.createUserAsync(user));
        }

        [HttpGet("getByID/{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            return Ok(await _recipeService.GetRecipeById(id));
        }

        


    }
}
