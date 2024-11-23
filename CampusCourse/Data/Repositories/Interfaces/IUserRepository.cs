using CampusCourse.Domain.Models.BaseModel;

namespace CampusCourse.Data.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> ExistsByEmailAsync(string email);
        Task<UserModel?> FindByEmailAsync(string email);
        Task<UserModel?> GetByIdAsync(Guid userId);
        Task AddAsync(UserModel user);
        Task UpdateAsync(UserModel user);
    }
}
