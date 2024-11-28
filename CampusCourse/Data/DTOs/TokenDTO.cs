using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class TokenDTO
    {
        [MinLength(1)]
        public string Token { get; set; }
    }
}
