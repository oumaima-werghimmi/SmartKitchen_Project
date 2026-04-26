using CuisineApp.Models;
using CuisineApp.Repositories.Interfaces;
using CuisineApp.Services.Interfaces;

namespace CuisineApp.Services
{
    public class UserService : IUserServices
    {
        public readonly IUserRepositorie _userRepositorie;
        public UserService(IUserRepositorie userRepositorie) {
            _userRepositorie = userRepositorie;
        }

        public async Task<Users> createUserAsync(Users user)
        {
             await _userRepositorie.AddUserAsync(user);
            return user;
        }

        public async Task<string> deleteUserAsync(int id)
        {
             return await _userRepositorie.DeleteUserAsync(id);
        }

        public async Task<IEnumerable<Users>> getAllUsersAsync()
        {
            return await _userRepositorie.GetAllAsync();
        }

        
    }
}
