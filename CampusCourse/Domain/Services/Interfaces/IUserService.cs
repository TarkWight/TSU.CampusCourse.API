using CampusCourse.Data.DTOs;

namespace CampusCourse.Domain.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDTO>> GetAllUsersAsync();
        Task<UserRolesDTO> GetUserRolesAsync();
    }
}
