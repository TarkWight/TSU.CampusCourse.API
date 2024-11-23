using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class TokenResponse
    {
        [Required]
        [MinLength(1)]
        public required string Token { get; set; }
    }
}
