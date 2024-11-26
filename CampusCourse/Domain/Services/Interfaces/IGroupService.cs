using CampusCourse.Data.DTOs;

namespace CampusCourse.Domain.Services.Interfaces
{
    public interface IGroupService
    {
        Task<List<GroupDTO>> GetAllGroupsAsync();
        Task<GroupDTO> CreateGroupAsync(CreateCampusGroupDTO dto);
        Task<GroupDTO> EditGroupAsync(Guid id, EditCampusGroupDTO dto);
        Task DeleteGroupAsync(Guid id);
        Task<List<GroupCourseDetailDTO>> GetGroupCoursesAsync(Guid id);
    }
}
