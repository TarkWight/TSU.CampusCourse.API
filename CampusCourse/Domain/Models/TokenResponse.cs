using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class TokenResponse
    {
        [MinLength(1)]
        public string Token { get; set; }
    }
}
