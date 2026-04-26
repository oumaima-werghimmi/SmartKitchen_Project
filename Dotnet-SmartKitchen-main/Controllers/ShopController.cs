using CuisineApp.Models;
using CuisineApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CuisineApp.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ShopController : ControllerBase
    {
        private readonly ShopService _shopService;

        public ShopController(ShopService shopService)
        {
            _shopService = shopService;
        }


        [HttpPost]
        public async Task<ActionResult> AddIngrediant([FromBody] List<ShopIngrediants> ShopIngrediants)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var UserId = int.Parse(userIdClaim.Value);

            var result = await _shopService.AddShop(ShopIngrediants, UserId);
            if (result == null)
                return Ok(new { message = "Insertion Réussi" });
            else
                return Ok(new { message = "Mise a jour effectué" });

        }

        [HttpGet]
        public async Task<ActionResult> GetAllShopItem()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var UserId = int.Parse(userIdClaim.Value);

            var result = await _shopService.FindAllShopIngrediants(UserId);
            if (result == null)
                return NotFound(new { message = "Shop is Empty" });
            else
                return Ok(result);

        }

    }
}
