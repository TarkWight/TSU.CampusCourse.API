using CampusCourse.Data.DTOs;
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
        private readonly UserContextHelper _userContextHelper;

        public AccountService(IUserRepository userRepository, ITokenService tokenService, UserContextHelper userContextHelper)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _userContextHelper = userContextHelper;
        }

        public async Task<TokenDTO> RegisterAsync(UserRegisterDTO dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                throw new BadRequestException("Passwords do not match.");

            if (await _userRepository.ExistsByEmailAsync(dto.Email))
                throw new BadRequestException("User with this email already exists.");

            var user = new User
            {
                FullName = dto.FullName,
                BirthDate = dto.BirthDate,
                Email = dto.Email,
                Password = HashingHelper.HashPassword(dto.Password)
            };

            await _userRepository.AddAsync(user);
            var token = _tokenService.GenerateToken(user);
            return new TokenDTO { Token = token };
        }

        public async Task<TokenDTO> LoginAsync(UserLoginDTO dto)
        {
            var user = await _userRepository.FindByEmailAsync(dto.Email)
                        ?? throw new BadRequestException("Invalid email or password.");

            if (!HashingHelper.VerifyPassword(dto.Password, user.Password))
                throw new BadRequestException("Invalid email or password.");

            var token = _tokenService.GenerateToken(user);
            return new TokenDTO { Token = token };
        }

        public async Task<bool> LogoutAsync()
        {
            var token = _userContextHelper.GetTokenFromRequest();

            if (string.IsNullOrEmpty(token.Token))
                throw new UnauthorizedException("Token is missing.");

            if (await _userRepository.IsBlacklistedAsync(token))
                throw new BadRequestException("Token is already blacklisted.");
            

            var response = new TokenDTO
            {
                Token = token.Token
            };

            await _userRepository.AddTokenToBlackListAsync(response);
            return true;
        }



        public async Task<UserProfileDTO> GetProfileAsync()
        {
            var userId = _userContextHelper.GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(userId)
                        ?? throw new NotFoundException("User not found.");

            return new UserProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                BirthDate = user.BirthDate
            };
        }

        public async Task<UserProfileDTO> UpdateProfileAsync(EditUserProfileDTO dto)
        {
            var userId = _userContextHelper.GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(userId)
                        ?? throw new NotFoundException("User not found.");

            if (dto.BirthDate != default)
            {
                if (dto.BirthDate > DateTime.Now)
                    throw new BadRequestException("Birth date cannot be in the future.");

                var age = DateTime.Now.Year - dto.BirthDate.Year;
                if (dto.BirthDate > DateTime.Now.AddYears(-age)) age--;

                if (age < 16)
                    throw new BadRequestException("User must be at least 16 years old.");
            }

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



    }
}
