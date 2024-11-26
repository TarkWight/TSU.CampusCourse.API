using CampusCourse.Data.Enums;
using CampusCourse.Domain.Models.JoinTables;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.BaseModel
{
    public class CampusCourses
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int StartYear { get; set; }
        public int MaximumStudentsCount { get; set; }
        public int StudentsEnrolledCount { get; set; }
        public int StudentsInQueueCount { get; set; }
        public CourseStatuses Status { get; set; }
        public Semesters Semester { get; set; }
        public string Requirements { get; set; }
        public string Annotations { get; set; }
        public Guid MainTeacherId { get; set; }
        public List<CampusCourseStudents> CampusCourseStudents { get; set; }
        public List<CampusCourseStudentsQueue> CampusCourseStudentsQueue { get; set; }
        public List<CampusCourseTeachers> CampusCourseTeachers { get; set; }
        public List<StudentCourseMarks> StudentCourseMarks { get; set; }
        public List<CampusCourseNotifications> CampusCourseNotifications { get; set; }
    }
}
