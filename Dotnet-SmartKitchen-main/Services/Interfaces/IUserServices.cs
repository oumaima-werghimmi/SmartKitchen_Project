using CuisineApp.Models;

namespace CuisineApp.Services.Interfaces
{
    public interface IUserServices
    {
        Task<Users> createUserAsync(Users user);
        Task<IEnumerable<Users>> getAllUsersAsync();
        Task<string> deleteUserAsync(int id);
    }
}
