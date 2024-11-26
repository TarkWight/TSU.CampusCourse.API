using CampusCourse.Domain.Models.BaseModel;

namespace CampusCourse.Data.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> ExistsByEmailAsync(string email);
        Task<User?> FindByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid userId);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
    }
}
