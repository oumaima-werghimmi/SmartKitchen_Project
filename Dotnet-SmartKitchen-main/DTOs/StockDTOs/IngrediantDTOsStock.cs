namespace CuisineApp.DTOs.StockDTOs
{
    public record IngrediantDTOsStock
    (
        int Id,
        string Name,
        string Icons,
        double EstimedPrice,
        string Unit,
        string Category,
        int Quantity,
        DateOnly ExpireDate
    );
}
