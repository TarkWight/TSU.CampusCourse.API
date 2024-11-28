using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Models.BaseModel;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Domain.Repositories
{
    public class GroupRepository : IGroupRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public GroupRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Group> GetByIdAsync(Guid id)
        {
            return await _dbContext.Groups.FindAsync(id);
        }

        public async Task<List<Group>> GetAllAsync()
        {
            return await _dbContext.Groups.ToListAsync();
        }

        public async Task<List<Guid>> GetCourseIdsAsync(Guid groupId)
        {
            return await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == groupId)
                .Select(gc => gc.CampusCourseId)
                .ToListAsync();
        }

        public async Task<List<GroupCourseDetailDTO>> GetGroupCoursesAsync(Guid groupId)
        {
            var groupCourses = await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == groupId)
                .Include(gc => gc.CampusCourse)
                .ToListAsync();

            return groupCourses.Select(gc => new GroupCourseDetailDTO
            {
                Id = gc.CampusCourse.Id,
                Name = gc.CampusCourse.Name,
                StartYear = gc.CampusCourse.StartYear,
                MaximumStudentsCount = gc.CampusCourse.MaximumStudentsCount,
                RemainingSlotsCount = gc.CampusCourse.MaximumStudentsCount - gc.CampusCourse.StudentsEnrolledCount,
                CourseStatus = gc.CampusCourse.Status,
                Semester = gc.CampusCourse.Semester
            }).ToList();
        }

        public async Task AddAsync(Group group)
        {
            await _dbContext.Groups.AddAsync(group);
        }

        public async Task DeleteGroupWithDependenciesAsync(Group group)
        {
            var courseIds = await GetCourseIdsAsync(group.Id);

            if (courseIds.Any())
            {
                _dbContext.CampusCourseStudents.RemoveRange(
                    _dbContext.CampusCourseStudents.Where(cs => courseIds.Contains(cs.CampusCourseId))
                );

                _dbContext.CampusCourseTeachers.RemoveRange(
                    _dbContext.CampusCourseTeachers.Where(ct => courseIds.Contains(ct.CampusCourseId))
                );

                _dbContext.CampusCourseNotifications.RemoveRange(
                    _dbContext.CampusCourseNotifications.Where(cn => courseIds.Contains(cn.CampusCourseId))
                );

                _dbContext.StudentCourseMarks.RemoveRange(
                    _dbContext.StudentCourseMarks.Where(sm => courseIds.Contains(sm.CampusCourseId))
                );

                _dbContext.CampusCourses.RemoveRange(
                    _dbContext.CampusCourses.Where(c => courseIds.Contains(c.Id))
                );
            }

            _dbContext.GroupCourses.RemoveRange(
                _dbContext.GroupCourses.Where(gc => gc.GroupId == group.Id)
            );

            _dbContext.Groups.Remove(group);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
