using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Models.User;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Data.Repositories
{
    

    public class AccountRepository : IAccountRepository
    {
        private readonly DbContext _context;

        public AccountRepository(DbContext context)
        {
            _context = context;
        }

        public Task AddUserAsync(User user)
        {
            throw new NotImplementedException();
        }

        public Task<User?> GetUserByCredentialsAsync(string username, string password)
        {
            throw new NotImplementedException();
        }

        public Task<User?> GetUserByIdAsync(Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateUserAsync(User user)
        {
            throw new NotImplementedException();
        }
    }
}
