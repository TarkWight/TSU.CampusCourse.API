using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Data.Repositories
{
    public interface IAccountRepository
    {
        Task<User?> GetUserByCredentialsAsync(string username, string password);
        Task<User?> GetUserByIdAsync(Guid userId);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
    }

    public class AccountRepository : IAccountRepository
    {
        private readonly DbContext _context;

        public AccountRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByCredentialsAsync(string username, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == password);
        }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
