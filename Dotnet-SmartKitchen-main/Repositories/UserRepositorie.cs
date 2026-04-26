using CuisineApp.Data;
using CuisineApp.Models;
using CuisineApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuisineApp.Repositories
{
    public class UserRepositorie : IUserRepositorie

    {
        private readonly ApplicationDbContext _context;

        public UserRepositorie (ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddUserAsync(Users user)
        {       

            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<Users>> GetAllAsync()
        {
           return await _context.User.ToListAsync();
        }

        public async Task<Users> GetByIdAsync(int id)
        {
            return await _context.User.FindAsync(id);
        }

        public async Task<string> DeleteUserAsync(int id)
        {
            if (_context.User.FindAsync(id) != null)
            {
                _context.Remove(id);
                _context.SaveChangesAsync();
                return "Removed with succes";
            }
            return "User Not Found ! ";
            
        }

        
    }
}
