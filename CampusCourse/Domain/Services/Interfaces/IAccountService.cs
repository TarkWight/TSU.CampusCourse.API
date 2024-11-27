using CampusCourse.Data.DTOs;

namespace CampusCourse.Domain.Services.Interfaces
{
    public interface IAccountService
    {
        Task<TokenDTO> RegisterAsync(UserRegisterDTO dto);
        Task<TokenDTO> LoginAsync(UserLoginDTO dto);
        Task<bool> LogoutAsync();
        Task<UserProfileDTO> GetProfileAsync();
        Task<UserProfileDTO> UpdateProfileAsync(EditUserProfileDTO dto);
    }
}
