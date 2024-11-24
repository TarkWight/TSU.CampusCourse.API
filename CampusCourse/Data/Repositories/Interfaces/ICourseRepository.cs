using CampusCourse.Data.DTOs;

namespace CampusCourse.Data.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        Task<CourseDetailDTO?> GetCourseDetailsAsync(Guid courseId);
        Task SignUpForCourseAsync(Guid courseId);
        Task EditCourseStatusAsync(Guid courseId, EditCourseStatusDTO dto);
        Task EditStudentStatusAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto);
        Task CreateNotificationAsync(Guid courseId, NotificationDTO dto);
        Task<CourseDetailDTO?> EditStudentMarkAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto);
        Task<GroupCoursesDTO> CreateCourseForGroupAsync(Guid groupId, CreateCampusCourseDTO dto);
        Task<CourseFullDetailDTO?> EditRequirementsAndAnnotationsAsync(Guid courseId, EditCampusCourseRequirementsAndAnnotationsDTO dto);
        Task<CourseFullDetailDTO?> EditCampusCourseAsync(Guid courseId, EditCampusCourseDTO dto);
        Task DeleteCampusCourseAsync(Guid courseId);
        Task<CourseFullDetailDTO?> AddTeacherToCourseAsync(Guid courseId, AddTeacherToCourseDTO dto);
        Task<GroupCoursesDTO> GetUserCoursesAsync();
        Task<GroupCoursesDTO> GetTeachingCoursesAsync();
    }
}
