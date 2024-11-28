using CampusCourse.Data.DTOs;
using CampusCourse.Domain.Models.BaseModel;

namespace CampusCourse.Data.Repositories.Interfaces
{
    public interface IGroupRepository
    {
        Task<Group> GetByIdAsync(Guid id);
        Task<List<Group>> GetAllAsync();
        Task<List<Guid>> GetCourseIdsAsync(Guid groupId);
        Task<List<GroupCourseDetailDTO>> GetGroupCoursesAsync(Guid groupId);
        Task AddAsync(Group group);
        Task DeleteGroupWithDependenciesAsync(Group group);
        Task SaveChangesAsync();
    }
}
