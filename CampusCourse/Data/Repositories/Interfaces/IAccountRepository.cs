using CampusCourse.Domain.Models.User;

namespace CampusCourse.Data.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        Task<User?> GetUserByCredentialsAsync(string username, string password);
        Task<User?> GetUserByIdAsync(Guid userId);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
    }
}
