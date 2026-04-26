using CuisineApp.Data;
using CuisineApp.DTOs.ShopDTOs;
using CuisineApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CuisineApp.Services
{
    public class ShopService
    {
        private readonly ApplicationDbContext _context;

        public ShopService(ApplicationDbContext context)
        {
            _context = context;
        }

        //Ajouter un Ingrediant to shop
        public async Task<Shop> AddShop(List<ShopIngrediants> shop, int UserId)
        {
            var shops = await _context.Shops.Include(i => i.ShopIngrediants).Where(u => u.UserID == UserId).FirstOrDefaultAsync();
            if (shops == null)
            {
                var addshop = new Shop
                {
                    UserID = UserId,
                    ShopIngrediants = shop.Select(sh => new ShopIngrediants
                    {
                        IngrediantID = sh.IngrediantID,
                        Quantity = sh.Quantity,
                        Status = sh.Status,
                        CreatedAt = DateTime.UtcNow
                    }).ToList(),
                };
                 _context.Shops.Add(addshop);
            }
            else
            {
                foreach (var Ingre in shop)
                {
                    var ingreExist = shops.ShopIngrediants.FirstOrDefault(i => i.IngrediantID == Ingre.IngrediantID);
                    if (ingreExist == null)
                    {
                        shops.ShopIngrediants.Add(new ShopIngrediants
                        {
                            IngrediantID = Ingre.IngrediantID,
                            Quantity = Ingre.Quantity,
                            CreatedAt= DateTime.UtcNow
                        });                        
                    }
                    else
                    {
                        ingreExist.Quantity += Ingre.Quantity;
                        ingreExist.CreatedAt = DateTime.UtcNow;
                    }                   
                }
            }
            await _context.SaveChangesAsync();
            return shops;
        }

        //Displat Shop Items
        public async Task<List<ShopDTO>> FindAllShopIngrediants(int UserId)
        {
            var shop = await _context.Shops.Where(s => s.UserID == UserId)
                .Select(si => new ShopDTO(
                    si.ShopID,
                    si.User.Name,
                    si.ShopIngrediants.Select(shi => new IngrediantShopDTO(
                        shi.Ingrediant.Id,
                        shi.Ingrediant.Name,
                        shi.Ingrediant.Icons,
                        shi.Ingrediant.EstimedPrice,
                        shi.Ingrediant.Unit,
                        shi.Ingrediant.Category,
                        shi.Quantity,
                        shi.Status,
                        shi.CreatedAt
                    )).ToList()
                 )).ToListAsync();

            return shop;
              
        }









    }
}
