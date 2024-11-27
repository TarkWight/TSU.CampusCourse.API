using CampusCourse.Data.DTOs;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Models.AuthModels;
using CampusCourse.Domain.Models.BaseModel;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User?> FindByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(Guid userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task AddTokenToBlackListAsync(TokenDTO dto)
        {
            var blackToken = new TokenModel
            {
                Token = dto.Token,
            };

            await _context.BlacklistedTokens.AddAsync(blackToken);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsBlacklistedAsync(TokenDTO dto)
        {
            return await _context.BlacklistedTokens
                .AnyAsync(t => t.Token == dto.Token);
        }
    }
}
