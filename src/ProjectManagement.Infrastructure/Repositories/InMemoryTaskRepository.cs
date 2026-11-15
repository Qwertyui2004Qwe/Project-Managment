using ProjectManagement.Application.Abstractions;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories
{
    public class InMemoryTaskRepository: ITaskRepository
    {
        private readonly Dictionary<int, ProjectTask> _tasks = new();

        public Task<ProjectTask?> GetByIdAsync(int id)
        {
            _tasks.TryGetValue(id, out ProjectTask? task);

            return Task.FromResult(task);
        }

        public Task AddAsync(ProjectTask task)
        {
            if(task == null)
            {
               throw new ArgumentNullException(nameof(task));
            }

            _tasks.Add(task.Id, task);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<ProjectTask>> GetByProjectIdAsync(int projectId)
        {     
            IReadOnlyList<ProjectTask> result = _tasks.Values.Where(task => task.ProjectId == projectId).ToList();

            return Task.FromResult(result);
        }
    }
}
