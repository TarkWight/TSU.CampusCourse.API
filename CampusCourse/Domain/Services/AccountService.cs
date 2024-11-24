using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security.Token;
using CampusCourse.Security;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Services.Interfaces;

namespace CampusCourse.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountService(IUserRepository userRepository, ITokenService tokenService, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<TokenResponse> RegisterAsync(UserRegisterDTO dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                throw new BadRequestException("Passwords do not match.");

            if (await _userRepository.ExistsByEmailAsync(dto.Email))
                throw new BadRequestException("UserModel with this email already exists.");

            var user = new UserModel
            {
                FullName = dto.FullName,
                BirthDate = dto.BirthDate,
                Email = dto.Email,
                Password = HashingHelper.HashPassword(dto.Password)
            };

            await _userRepository.AddAsync(user);
            var token = _tokenService.GenerateToken(user);
            return new TokenResponse { Token = token };
        }

        public async Task<TokenResponse> LoginAsync(UserLoginDTO dto)
        {
            var user = await _userRepository.FindByEmailAsync(dto.Email)
                        ?? throw new UnauthorizedException("Invalid email or password.");

            if (!HashingHelper.VerifyPassword(dto.Password, user.Password))
                throw new UnauthorizedException("Invalid email or password.");

            //var token = _tokenService.GenerateToken(user);
            return new TokenResponse { Token = "token" };
        }

        public Task<bool> LogoutAsync()
        {
            //TODO: добавить поддержку черного списка.
            return Task.FromResult(true);
        }

        public async Task<UserProfileDTO> GetProfileAsync()
        {
            var userId = GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(userId)
                        ?? throw new NotFoundException("UserModel not found.");

            return new UserProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                BirthDate = user.BirthDate
            };
        }

        public async Task<UserProfileDTO> UpdateProfileAsync(EditUserProfileDTO dto)
        {
            var userId = GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(userId)
                        ?? throw new NotFoundException("UserModel not found.");

            user.FullName = dto.FullName ?? user.FullName;
            user.BirthDate = dto.BirthDate != default ? dto.BirthDate : user.BirthDate;

            await _userRepository.UpdateAsync(user);

            return new UserProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                BirthDate = user.BirthDate
            };
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("user_id");
            if (userIdClaim == null)
                throw new UnauthorizedException("UserModel ID not found in token.");
            return Guid.Parse(userIdClaim.Value);
        }
    }
}
