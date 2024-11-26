using CampusCourse.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.CreaterModels
{
    public class CreateCampusCourseModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [MinLength(1)]
        public string Name { get; set; }

        [Range(2000, 2029)]
        public int StartYear { get; set; }

        [Range(1, 200)]
        public int MaximumStudentsCount { get; set; }

        public Semesters Semester { get; set; }

        [MinLength(1)]
        public string Requirements { get; set; }

        [MinLength(1)]
        public string Annotations { get; set; }

        public Guid MainTeacherId { get; set; }
    }
}
