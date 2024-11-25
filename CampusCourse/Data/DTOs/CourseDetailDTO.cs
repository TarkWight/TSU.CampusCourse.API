using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Data.DTOs
{
    public class CourseDetailDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int StartYear { get; set; }
        public int MaximumStudentsCount { get; set; }
        public int StudentsEnrolledCount { get; set; }
        public int StudentsInQueueCount { get; set; }
        public string Requirements { get; set; }
        public string Annotations { get; set; }
        public CourseStatuses CourseStatus { get; set; }
        public Semesters Semester { get; set; }
        public List<StudentInfoDTO>? Students { get; set; }
    }
}
