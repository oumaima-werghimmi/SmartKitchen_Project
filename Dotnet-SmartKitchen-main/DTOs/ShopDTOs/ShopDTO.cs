using CuisineApp.Models;

namespace CuisineApp.DTOs.ShopDTOs
{
    public record ShopDTO
    (
        int Id,
        string Username,
        List<IngrediantShopDTO> Ingrediants     
        );

}
