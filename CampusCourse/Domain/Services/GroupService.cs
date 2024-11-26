using CampusCourse.Data;
using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Services.Interfaces;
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

        public Task DeleteGroupAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<GroupDTO> EditGroupAsync(Guid id, EditCampusGroupDTO dto)
        {
            throw new NotImplementedException();
        }

        public Task<List<GroupDTO>> GetAllGroupsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<GroupCourseDetailDTO>> GetGroupCoursesAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}