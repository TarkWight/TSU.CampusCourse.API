using CampusCourse.Domain.Models.BaseModel;
using System.Security.Claims;

namespace CampusCourse.Security.Token
{
    public interface ITokenService
    {
        string GenerateToken(User user);
        ClaimsPrincipal? ValidateToken(string token);
    }

}
