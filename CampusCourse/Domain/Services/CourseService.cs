using CampusCourse.Data.DTOs;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Services.Interfaces;

namespace CampusCourse.Domain.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<CourseDetailDTO> GetCourseDetailsAsync(Guid courseId)
        {
            var course = await _courseRepository.GetCourseDetailsAsync(courseId);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {courseId} not found.");

            return course;
        }

        public async Task SignUpForCourseAsync(Guid courseId)
        {
            await _courseRepository.SignUpForCourseAsync(courseId);
        }

        public async Task EditCourseStatusAsync(Guid courseId, EditCourseStatusDTO dto)
        {
            await _courseRepository.EditCourseStatusAsync(courseId, dto);
        }

        public async Task EditStudentStatusAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto)
        {
            await _courseRepository.EditStudentStatusAsync(courseId, studentId, dto);
        }

        public async Task CreateNotificationAsync(Guid courseId, NotificationDTO dto)
        {
            await _courseRepository.CreateNotificationAsync(courseId, dto);
        }

        public async Task<CourseDetailDTO> EditStudentMarkAsync(Guid courseId, Guid studentId, EditCourseStudentMarkDTO dto)
        {
            return await _courseRepository.EditStudentMarkAsync(courseId, studentId, dto);
        }

        public async Task<GroupCoursesDTO> CreateCourseForGroupAsync(Guid groupId, CreateCampusCourseDTO dto)
        {
            return await _courseRepository.CreateCourseForGroupAsync(groupId, dto);
        }

        public async Task<CourseFullDetailDTO> EditRequirementsAndAnnotationsAsync(Guid courseId, EditCampusCourseRequirementsAndAnnotationsDTO dto)
        {
            return await _courseRepository.EditRequirementsAndAnnotationsAsync(courseId, dto);
        }

        public async Task<CourseFullDetailDTO> EditCampusCourseAsync(Guid courseId, EditCampusCourseDTO dto)
        {
            return await _courseRepository.EditCampusCourseAsync(courseId, dto);
        }

        public async Task DeleteCampusCourseAsync(Guid courseId)
        {
            await _courseRepository.DeleteCampusCourseAsync(courseId);
        }

        public async Task<CourseFullDetailDTO> AddTeacherToCourseAsync(Guid courseId, AddTeacherToCourseDTO dto)
        {
            return await _courseRepository.AddTeacherToCourseAsync(courseId, dto);
        }

        public async Task<GroupCoursesDTO> GetUserCoursesAsync()
        {
            return await _courseRepository.GetUserCoursesAsync();
        }

        public async Task<GroupCoursesDTO> GetTeachingCoursesAsync()
        {
            return await _courseRepository.GetTeachingCoursesAsync();
        }
    }
}
