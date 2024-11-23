using CampusCourse.Domain.Models.User;
using System.Security.Claims;

namespace CampusCourse.Security
{
    public interface ITokenService
    {
        string GenerateToken(User user);
        ClaimsPrincipal? ValidateToken(string token);
    }

}
