namespace CuisineApp.DTOs.ShopDTOs
{
    public record IngrediantShopDTO
    (
        int Id,
        string Name,
        string Icons,
        double EstimedPrice,
        string Unit,
        string Category,
        int Quantity,
        string Status,
        DateTime CreatedAt
    );
}
