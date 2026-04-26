using CuisineApp.Models;
namespace CuisineApp.Repositories.Interfaces
{
    public interface IUserRepositorie
    {
        Task<Users> GetByIdAsync(int id);
        Task<IEnumerable<Users>> GetAllAsync();
        Task AddUserAsync(Users user);
        Task<string> DeleteUserAsync(int id);

    }
}
