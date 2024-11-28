using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Security.Token;
using CampusCourse.Security;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Middleware.Exception;
using Microsoft.EntityFrameworkCore;
using CampusCourse.Data;
using CampusCourse.Domain.Models.AuthModels;

namespace CampusCourse.Domain.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ITokenService _tokenService;
        private readonly UserContextHelper _userContextHelper;

        public AccountService(ITokenService tokenService, UserContextHelper userContextHelper, ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _tokenService = tokenService;
            _userContextHelper = userContextHelper;
        }

        public async Task<TokenDTO> RegisterAsync(UserRegisterDTO dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                throw new BadRequestException("Passwords do not match.");

            if (await _dbContext.Users.AnyAsync(u => u.Email == dto.Email))
                throw new BadRequestException("User with this email already exists.");

            var user = new User
            {
                FullName = dto.FullName,
                BirthDate = dto.BirthDate,
                Email = dto.Email,
                Password = HashingHelper.HashPassword(dto.Password)
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var token = _tokenService.GenerateToken(user);
            return new TokenDTO { Token = token };
        }

        public async Task<TokenDTO> LoginAsync(UserLoginDTO dto)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == dto.Email)
                        ?? throw new BadRequestException("Invalid email.");

            if (!HashingHelper.VerifyPassword(dto.Password, user.Password))
                throw new BadRequestException("Invalid password.");

            var token = _tokenService.GenerateToken(user);
            return new TokenDTO { Token = token };
        }

        public async Task LogoutAsync()
        {
            var tokenDto = _userContextHelper.GetTokenFromRequest();

            if (string.IsNullOrEmpty(tokenDto.Token))
                throw new UnauthorizedException("Token is missing.");

            if (await _dbContext.BlacklistedTokens.AnyAsync(t => t.Token == tokenDto.Token))
                throw new BadRequestException("Token is already blacklisted.");


            var response = new TokenDTO
            {
                Token = tokenDto.Token
            };

            var blackToken = new TokenModel
            {
                Token = tokenDto.Token,
            };

            await _dbContext.BlacklistedTokens.AddAsync(blackToken);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<UserProfileDTO> GetProfileAsync()
        {
            var userId = _userContextHelper.GetCurrentUserId();
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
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
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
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

            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();

            return new UserProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                BirthDate = user.BirthDate
            };
        }
    }
}
