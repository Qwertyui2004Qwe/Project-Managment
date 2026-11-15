using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Abstractions
{
    public interface ITaskRepository
    {
        Task<ProjectTask?> GetByIdAsync(int id);
        Task AddAsync(ProjectTask task);
        Task<IReadOnlyList<ProjectTask>> GetByProjectIdAsync(int projectId);
    }
}
