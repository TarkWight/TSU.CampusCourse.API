using CampusCourse.Data.DTOs;
using CampusCourse.Data.Enums;

namespace CampusCourse.Domain.Services.Interfaces
{
    public interface ICourseService
    {
        Task<CourseFullDetailDTO> GetCourseDetailsAsync(Guid courseId);
        Task SignUpForCourseAsync(Guid courseId);
        Task<CourseFullDetailDTO> EditCourseStatusAsync(Guid courseId, EditCourseStatusDTO dto);
        Task<CourseFullDetailDTO> EditStudentStatusAsync(Guid courseId, Guid studentId, EditCourseStudentStatusDTO status);
        Task <CourseFullDetailDTO> CreateNotificationAsync(Guid courseId, NotificationDTO dto);
        Task<CourseDetailDTO> EditStudentMarkAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto);
        Task<List<GroupCourseDetailDTO>> CreateCourseForGroupAsync(Guid groupId, CreateCampusCourseDTO dto);
        Task<CourseFullDetailDTO> EditRequirementsAndAnnotationsAsync(Guid courseId, EditCampusCourseRequirementsAndAnnotationsDTO dto);
        Task<CourseFullDetailDTO> EditCampusCourseAsync(Guid courseId, EditCampusCourseDTO dto);
        Task DeleteCampusCourseAsync(Guid courseId);
        Task<CourseFullDetailDTO> AddTeacherToCourseAsync(Guid courseId, AddTeacherToCourseDTO dto);
        Task<List<GroupCourseDetailDTO>> GetUserCoursesAsync();
        Task<List<GroupCourseDetailDTO>> GetTeachingCoursesAsync();
    }
}
