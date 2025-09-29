using _NET24FilmBorrowSystem.Data;
using _NET24FilmBorrowSystem.Models;
using _NET24FilmBorrowSystem.Repositories.Interfaces.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace _NET24FilmBorrowSystem.Repositories
{
    public class UserRepository: IUserRepository 
    {
        private readonly AppDBContext _context;
        
        public UserRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<int> AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user.Id;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
           var rowsAffected = await _context.Users.Where(u => u.Id == userId).ExecuteDeleteAsync();
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public Task<List<User>> GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public Task<List<User>> GetAllUsersAsync()
        {
            var users = _context.Users.ToListAsync();
            return users;
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
            return user;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            var result = await _context.SaveChangesAsync();
            if (result !=0)
            {
                return true;
            }
            
            return false; 
        }
    }
}
