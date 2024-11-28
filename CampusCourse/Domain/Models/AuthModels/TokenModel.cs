using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.AuthModels
{
    public class TokenModel
    {
        [Key]
        public string Token { get; set; }
    }

}
