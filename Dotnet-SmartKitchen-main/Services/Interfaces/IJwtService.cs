using CuisineApp.Models;

namespace CuisineApp.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(Users user);
    }
}
