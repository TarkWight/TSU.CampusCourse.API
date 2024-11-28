using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models;
using CampusCourse.Domain.Models.AuthModels;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using CampusCourse.Security.Token;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace CampusCourse.Controllers
{
    [ApiController]
    [Route("account")]
    public class AccountController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly UserContextHelper _userContextHelper;
        private readonly ApplicationDbContext _dbContext;

        public AccountController(
            ITokenService tokenService,
            UserContextHelper userContextHelper,
            ApplicationDbContext dbContext
            )
        {
            _tokenService = tokenService;
            _userContextHelper = userContextHelper;
            _dbContext = dbContext;
        }


        // POST: account/registration
        [HttpPost("registration")]
        [SwaggerOperation(Summary = "Register new user",
                          Description = "Register a new user in the system and return an authentication token.")]
        [ProducesResponseType(typeof(TokenDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Register([FromBody] UserRegisterDTO dto)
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
            return Ok(token);
        }

        // POST: account/login
        [HttpPost("login")]
        [SwaggerOperation(Summary = "User login",
                          Description = "Authenticate a user and return a JWT token.")]
        [ProducesResponseType(typeof(TokenDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO dto)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == dto.Email)
                        ?? throw new BadRequestException("Invalid email.");

            if (!HashingHelper.VerifyPassword(dto.Password, user.Password))
                throw new BadRequestException("Invalid password.");

            var token = _tokenService.GenerateToken(user);
            return Ok(token);
        }

        // POST: account/logout
        [HttpPost("logout")]
        [SwaggerOperation(Summary = "AddTokenToBlackList the current user",
                  Description = "AddTokenToBlackList the current user and invalidate their session.")]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> Logout()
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

            return Ok(); //TODO: Решить, отправлять ли true\false
        }


        // GET: account/profile
        [HttpGet("profile")]
        [SwaggerOperation(Summary = "Get user profile",
                          Description = "Retrieve the current user's profile information.")]
        [ProducesResponseType(typeof(UserProfileDTO), 200)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> GetProfile()
        {
            var userId = _userContextHelper.GetCurrentUserId();
            var user = await GetUserByIdAsync(userId)
                        ?? throw new NotFoundException("User not found.");
            var result = new UserProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                BirthDate = user.BirthDate
            };

            return Ok(result);
        }

        // PUT: account/profile
        [HttpPut("profile")]
        [SwaggerOperation(Summary = "Update user profile",
                          Description = "Update the current user's profile information.")]
        [ProducesResponseType(typeof(UserProfileDTO), 200)]
        [ProducesResponseType(typeof(Response), 400)]
        [ProducesResponseType(typeof(Response), 401)]
        [ProducesResponseType(typeof(Response), 404)]
        [ProducesResponseType(typeof(Response), 500)]
        public async Task<IActionResult> UpdateProfile([FromBody] EditUserProfileDTO dto)
        {
            var userId = _userContextHelper.GetCurrentUserId();
            var user = await GetUserByIdAsync(userId)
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

            var profile = new UserProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                BirthDate = user.BirthDate
            };

            return Ok(profile);
        }


        private async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}
