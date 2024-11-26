using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models.AuthModels;

namespace CampusCourse.Domain.Services.Interfaces
{
    public interface IAccountService
    {
        Task<TokenResponse> RegisterAsync(UserRegisterDTO dto);
        Task<TokenResponse> LoginAsync(UserLoginDTO dto);
        Task<bool> LogoutAsync();
        Task<UserProfileDTO> GetProfileAsync();
        Task<UserProfileDTO> UpdateProfileAsync(EditUserProfileDTO dto);
    }
}
