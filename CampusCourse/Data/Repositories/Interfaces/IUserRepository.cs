using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models.BaseModel;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Data.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> ExistsByEmailAsync(string email);
        Task<User?> FindByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid userId);
        Task AddAsync(User user);
        Task AddTokenToBlackListAsync(TokenDTO dto);
        Task<bool> IsBlacklistedAsync(TokenDTO dto);
        Task UpdateAsync(User user);
    }
}
