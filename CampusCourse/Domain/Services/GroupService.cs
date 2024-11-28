using CampusCourse.Data.DTOs;
using CampusCourse.Data.Repositories.Interfaces;
using CampusCourse.Domain.Models.BaseModel;
using CampusCourse.Domain.Services.Interfaces;
using CampusCourse.Middleware.Exception;
using CampusCourse.Security;

namespace CampusCourse.Domain.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly UserContextHelper _userContextHelper;

        public GroupService(IGroupRepository groupRepository, UserContextHelper userContextHelper)
        {
            _groupRepository = groupRepository;
            _userContextHelper = userContextHelper;
        }

        public async Task<GroupDTO> CreateGroupAsync(CreateCampusGroupDTO dto)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var newGroup = new Group
            {
                Id = Guid.NewGuid(),
                Name = dto.Name
            };

            await _groupRepository.AddAsync(newGroup);
            await _groupRepository.SaveChangesAsync();

            return new GroupDTO
            {
                Id = newGroup.Id,
                Name = newGroup.Name
            };
        }

        public async Task DeleteGroupAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _groupRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Group not found.");

            await _groupRepository.DeleteGroupWithDependenciesAsync(group);
            await _groupRepository.SaveChangesAsync();
        }

        public async Task<GroupDTO> EditGroupAsync(Guid id, EditCampusGroupDTO dto)
        {
            _userContextHelper.GetCurrentUserId();
            _userContextHelper.EnsureAdmin();

            var group = await _groupRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Group not found.");

            group.Name = dto.Name;

            await _groupRepository.SaveChangesAsync();

            return new GroupDTO
            {
                Id = group.Id,
                Name = group.Name
            };
        }

        public async Task<List<GroupDTO>> GetAllGroupsAsync()
        {
            _userContextHelper.GetCurrentUserId();
            var groups = await _groupRepository.GetAllAsync();

            return groups.Select(group => new GroupDTO
            {
                Id = group.Id,
                Name = group.Name
            }).ToList();
        }

        public async Task<List<GroupCourseDetailDTO>> GetGroupCoursesAsync(Guid id)
        {
            _userContextHelper.GetCurrentUserId();
            return await _groupRepository.GetGroupCoursesAsync(id);
        }
    }
}
