using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models
{
    public class EditCourseStatusModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public CourseStatuses Status { get; set; }
    }

}
