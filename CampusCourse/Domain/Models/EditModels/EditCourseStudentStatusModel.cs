using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.EditModels
{
    public class EditCourseStudentStatusModel
    {
        public Guid CourseId { get; set; }

        public Guid StudentId { get; set; }

        public StudentStatuses Status { get; set; }
    }
}
