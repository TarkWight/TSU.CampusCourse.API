using CampusCourse.Data.Enums;

namespace CampusCourse.Data.DTOs
{
    public class GroupCourseDetailDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int StartYear { get; set; }
        public int MaximumStudentsCount { get; set; }
        public int RemainingSlotsCount { get; set; }
        public CourseStatuses CourseStatus { get; set; }
        public Semesters Semester { get; set; }
    }
}
