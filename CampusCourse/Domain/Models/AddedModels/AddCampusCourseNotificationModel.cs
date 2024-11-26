using System.ComponentModel.DataAnnotations;

namespace CampusCourse.Domain.Models.AddedModels
{
    public class AddCampusCourseNotificationModel
    {
        [MinLength(1)]
        public string Text { get; set; }

        public bool IsImportant { get; set; }
    }
}
