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
        public async Task<List<GroupDTO>> GetAllGroupsAsync()
        {
            _userContextHelper.GetCurrentUserId();

            var groups = await _dbContext.Groups.ToListAsync();
            return groups.Select(group => new GroupDTO { Id = group.Id, Name = group.Name }).ToList();
        }
       
        public async Task<GroupDTO> CreateGroupAsync(CreateCampusGroupDTO dto)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = new Group { Id = Guid.NewGuid(), Name = dto.Name };
            await _dbContext.Groups.AddAsync(group);
            await _dbContext.SaveChangesAsync();

            return new GroupDTO { Id = group.Id, Name = group.Name };
        }

      
        public async Task<GroupDTO> EditGroupAsync(Guid id, EditCampusGroupDTO dto)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _dbContext.Groups.FindAsync(id) ?? throw new NotFoundException("Group not found.");

            group.Name = dto.Name;
            await _dbContext.SaveChangesAsync();
            return new GroupDTO { Id = group.Id, Name = group.Name };
        }

        public async Task DeleteGroupAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _dbContext.Groups.FindAsync(id) ?? throw new NotFoundException("Group not found.");

            var courseIds = await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == group.Id)
                .Select(gc => gc.CampusCourseId)
                .ToListAsync();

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
            await _dbContext.SaveChangesAsync();
        }


        public async Task<List<GroupCourseDetailDTO>> GetGroupCoursesAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();

            return await _dbContext.GroupCourses
                .Where(gc => gc.GroupId == id)
                .Include(gc => gc.CampusCourse)
                .Select(gc => new GroupCourseDetailDTO
                {
                    Id = gc.CampusCourse.Id,
                    Name = gc.CampusCourse.Name,
                    StartYear = gc.CampusCourse.StartYear,
                    MaximumStudentsCount = gc.CampusCourse.MaximumStudentsCount,
                    RemainingSlotsCount = gc.CampusCourse.MaximumStudentsCount - gc.CampusCourse.StudentsEnrolledCount,
                    CourseStatus = gc.CampusCourse.Status,
                    Semester = gc.CampusCourse.Semester
                })
                .ToListAsync();
        }
    }
}
