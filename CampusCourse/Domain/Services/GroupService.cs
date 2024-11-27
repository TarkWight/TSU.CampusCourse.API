using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;
using Microsoft.EntityFrameworkCore;

namespace CampusCourse.Domain.Services
{
    public class GroupService : IGroupService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserContextHelper _userContextHelper;
        public GroupService(ApplicationDbContext dbContext, UserContextHelper userContextHelper)
        {
            _dbContext = dbContext;
            _userContextHelper = userContextHelper;
        }

        public async Task<GroupDTO> CreateGroupAsync(CreateCampusGroupDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var newGroup = new Group
            {
                Id = Guid.NewGuid(),
                Name = dto.Name
            };

            await _dbContext.Groups.AddAsync(newGroup);
            await _dbContext.SaveChangesAsync();

            return new GroupDTO
            {
                Id = newGroup.Id,
                Name = newGroup.Name
            };
        }

        public async Task DeleteGroupAsync(Guid id)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var group = await _dbContext.Groups.FindAsync(id);
            if (group == null)
            {
                throw new NotFoundException("Group not found");
            }

            var groupCourses = await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == id)
                .ToListAsync();

            var courseIds = groupCourses.Select(gc => gc.CampusCourseId).ToList();

            // TODO: Рассмотреть возможность замены на OnModelCreating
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

            _dbContext.GroupCourses.RemoveRange(groupCourses);

            _dbContext.Groups.Remove(group);

            await _dbContext.SaveChangesAsync();
        }


        public async Task<GroupDTO> EditGroupAsync(Guid id, EditCampusGroupDTO dto)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var group = await _dbContext.Groups.FindAsync(id);

            if (group == null)
                throw new NotFoundException($"Group not found.");

            group.Name = dto.Name;

            await _dbContext.SaveChangesAsync();

            return new GroupDTO
            {
                Id = group.Id,
                Name = group.Name
            };
        }

        public async Task<List<GroupDTO>> GetAllGroupsAsync()
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var groups = await _dbContext.Groups.ToListAsync();

            var groupDTOs = groups.Select(group => new GroupDTO
            {
                Id = group.Id,
                Name = group.Name
            }).ToList();

            return groupDTOs;
        }

        public async Task<List<GroupCourseDetailDTO>> GetGroupCoursesAsync(Guid id)
        {
            var currentUserId = _userContextHelper.GetCurrentUserId();

            var groupCourses = await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == id)
                .Include(gc => gc.CampusCourse)
                .ToListAsync();

            var courseDTOs = groupCourses.Select(gc => new GroupCourseDetailDTO
            {
                Id = gc.CampusCourse.Id,
                Name = gc.CampusCourse.Name,
                StartYear = gc.CampusCourse.StartYear,
                MaximumStudentsCount = gc.CampusCourse.MaximumStudentsCount,
                RemainingSlotsCount = gc.CampusCourse.MaximumStudentsCount - gc.CampusCourse.StudentsEnrolledCount,
                CourseStatus = gc.CampusCourse.Status,
                Semester = gc.CampusCourse.Semester
            }).ToList();

            return courseDTOs;
        }

    }
}