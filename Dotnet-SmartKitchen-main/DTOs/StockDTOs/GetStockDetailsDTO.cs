using CuisineApp.Models;

namespace CuisineApp.DTOs.StockDTOs
{
    public record GetStockDetailsDTO
    (
        int Id,
        int UserId,
        string Status,
        List<IngrediantDTOsStock> StockIngredient
    );
}
