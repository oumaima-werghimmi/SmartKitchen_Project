namespace CuisineApp.DTOs
{
    public record IngrediantDTO
    (
        int Id,
        string Name,
        string Icons,
        double EstimedPrice,
        string Unit,
        string Category,
        int Quantity
    );
}
