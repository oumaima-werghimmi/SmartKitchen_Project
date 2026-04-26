using CuisineApp.DTOs;
using CuisineApp.Models;
using CuisineApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CuisineApp.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly StockService _stockService;
        public StockController(StockService stockService)
        {
            _stockService = stockService;
        }

        //Done : Add Ingredient To Stock, also make update Automaticlly when Inngrediant Found
        [HttpPost]
        public async Task<ActionResult> AddStock([FromBody] List<StockIngredient> stock)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var UserId = int.Parse(userIdClaim.Value);            

            var result = await _stockService.AddStockIngredient(stock, UserId);
            if (result != null)
            {
                return Ok(new {message = true});
            }
            else
            {
                return BadRequest(new { message = false });
            }
        }

        //Done : Get Stock By User Id
        [HttpGet]
        public async Task<ActionResult> GetStock ([FromQuery] string? search) {

            var UserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (UserIdClaim == null)
                return Unauthorized();

            var UserId = int.Parse(UserIdClaim.Value);            
            
            var result = await _stockService.GetStockByUser(UserId, search);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return NotFound("Stock not found for the user");
            }
          }

        //Done : Delete Stock Ingredient By Stock Ingredient Id
        [HttpDelete("{StockIngrId}")]
        public async Task<ActionResult> Delete(int StockIngrId)
        {
            var result = await _stockService.DeleteStock(StockIngrId);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest("Failed to delete ingredient from stock.");
            }
        }

        
    }
}
