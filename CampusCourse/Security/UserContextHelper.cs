using CampusCourse.Middleware.Exception;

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
                throw new UnauthorizedException("User ID not found in token.");

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedException("Invalid User ID format.");

            return userId;
        }
    }
}
