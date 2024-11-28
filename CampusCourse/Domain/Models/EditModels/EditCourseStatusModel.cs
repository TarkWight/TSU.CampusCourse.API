using CampusCourse.Data.Enums;

namespace CampusCourse.Domain.Models.EditModels
{
    public class EditCourseStatusModel
    {
        public Guid Id { get; set; }

        public CourseStatuses Status { get; set; }
    }

}
