using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class EditCourseStatusDTO
    {
        [Required]
        public CourseStatuses Status { get; set; }
    }

}
