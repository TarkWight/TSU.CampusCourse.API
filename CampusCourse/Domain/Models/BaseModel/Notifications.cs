using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.BaseModel
{
    public class Notifications
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CampusCourseId { get; set; }
        //public CampusCoursesModel CampusCourse { get; set; }

        public string Text { get; set; }
        public bool IsImportant { get; set; }
    }
}
