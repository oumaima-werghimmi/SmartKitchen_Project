using CuisineApp.Data;
using CuisineApp.DTOs;
using CuisineApp.DTOs.StockDTOs;
using CuisineApp.Models;
using Microsoft.EntityFrameworkCore;


namespace CuisineApp.Services
{
    public class StockService(ApplicationDbContext _context)
    {

        //Done : Add a stockIngredient And send the id To table Stock       
        public async Task<Stock> AddStockIngredient(List<StockIngredient> StockIngredient, int UserID)
        {
            var stock = await _context.Stocks
                .Include(s => s.StockIngredient)
                .FirstOrDefaultAsync(u =>  u.UserID == UserID);
            if (stock == null)
            {
                stock = new Stock
                {
                    UserID = UserID,
                    Status = "Active",
                    StockIngredient = StockIngredient.Select(r => new StockIngredient
                    {
                        IngrediantID = r.IngrediantID,
                        Quantity = r.Quantity,
                        ExpireDate = r.ExpireDate
                    }).ToList()                    
                };
                _context.Stocks.Add(stock);
            }
            
            else
            {
                foreach (var ingredient in StockIngredient)
                {
                    var existingIngredient = stock.StockIngredient.FirstOrDefault(i => i.IngrediantID == ingredient.IngrediantID);
                    if (existingIngredient != null)
                    {
                        existingIngredient.Quantity += ingredient.Quantity;
                        existingIngredient.ExpireDate = ingredient.ExpireDate;

                    }
                    else
                    {
                        stock.StockIngredient.Add(new StockIngredient
                        {
                            IngrediantID = ingredient.IngrediantID,
                            Quantity = ingredient.Quantity,
                            ExpireDate = ingredient.ExpireDate
                        });                        
                    }
                }
            }
            await _context.SaveChangesAsync();
            return stock;
        }

        /*public async Task<string> AddOneIngrediant(int UserId, int IngrediantId, int Quantity)
        {

        }*/
        //Done : Delete Stock Ingredient By Id
        public async Task<string> DeleteStock(int StockIngrediantId)
        {
            var stock = await _context.StockIngredients.FindAsync(StockIngrediantId);
            if (stock != null)
                _context.StockIngredients.Remove(stock);
            return await _context.SaveChangesAsync() > 0 ? "Deleted Successfully" : "Failed to Delete, Not Found";            
         }

        //Done : Get Stock By User Id
        public async Task<GetStockDetailsDTO> GetStockByUser(int UserId, string? search)
        {   
            var query = _context.Stocks
                    .Where(s => s.UserID == UserId);

            return await query
                .Select(s => new GetStockDetailsDTO(
                    s.Id,
                    s.UserID,
                    s.Status,
                    s.StockIngredient
                        .Where(si => string.IsNullOrEmpty(search)
                            || EF.Functions.Like(si.Ingrediant.Name, $"%{search}%"))
                        .Select(si => new IngrediantDTOsStock(
                            si.Id,
                            si.Ingrediant.Name,
                            si.Ingrediant.Icons,
                            si.Ingrediant.EstimedPrice,
                            si.Ingrediant.Unit,
                            si.Ingrediant.Category,
                            si.Quantity,
                            si.ExpireDate
                        ))
                        .ToList()
                ))
                .FirstOrDefaultAsync();
        }


    }

}
