using CampusCourse.Data.DTOs;
using CampusCourse.Middleware.Exception;
using System.Security.Claims;

namespace CampusCourse.Security
{
    public class UserContextHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("user_id");

            if (userIdClaim == null)
                throw new UnauthorizedException("Unauthorized.");

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedException("Invalid User ID format.");

            return userId;
        }

        public TokenDTO GetTokenFromRequest()
        {
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            if (string.IsNullOrEmpty(token))
                throw new UnauthorizedException("Token is missing.");

            return new TokenDTO { Token = token };
        }

        public bool IsCurrentUserAdmin()
        {
            var roleClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role);

            if (roleClaim == null || roleClaim.Value != "Admin")
                throw new ForbiddenException("Access denied. Admin privileges required.");

            return true;
        }
    }
}
