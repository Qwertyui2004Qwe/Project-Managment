

using ProjectManagement.Application.Abstractions;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Tests.Fakes
{
    public class FakeTaskRepository: ITaskRepository
    {
        public ProjectTask? TaskToReturn { get; set; }
        public bool AddWasCalled { get; private set; }
        public ProjectTask? AddedTask { get; private set; }

        public Task<ProjectTask?> GetByIdAsync(int id)
        {
            return Task.FromResult(TaskToReturn);
        }

        public Task AddAsync(ProjectTask task)
        {
            AddWasCalled = true;
            AddedTask = task;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<ProjectTask>> GetByProjectIdAsync(int projectID)
        {
            IReadOnlyList<ProjectTask> resultList = new List<ProjectTask>();

            return Task.FromResult(resultList);
        }
    }
}
