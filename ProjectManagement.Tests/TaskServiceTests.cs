using ProjectManagement.Application.Services;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Tests.Fakes;

namespace ProjectManagement.Tests
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task CreateTaskAsync_WhenTaskAlreadyExists_ThrowsException()
        {
            FakeTaskRepository repository = new FakeTaskRepository();
            repository.TaskToReturn = new ProjectTask(1, 10, "New task");
            TaskService taskService = new TaskService(repository);

            await Assert.ThrowsAsync<InvalidOperationException>(async () => await taskService.CreateTaskAsync(1, 10, "New task"));

            Assert.False(repository.AddWasCalled);
        }
        [Fact]
        public async Task CreateTaskAsync_WhenTaskDoesNotExist_ReturnsCreatedTask()
        {
            FakeTaskRepository repository = new FakeTaskRepository();
            repository.TaskToReturn = null;

            TaskService taskService = new TaskService(repository);
            ProjectTask createdTask = await taskService.CreateTaskAsync(1,1,"Title");

            Assert.Equal(1, createdTask.Id);
            Assert.Equal(1, createdTask.ProjectId);
            Assert.Equal("Title", createdTask.Title);
            Assert.True(repository.AddWasCalled);
            Assert.Same(createdTask, repository.AddedTask);
        }

        [Fact]
        public async Task CreateTaskAsync_WhenTitleIsEmpty_ThrowsArgumentException()
        {
            FakeTaskRepository repository = new FakeTaskRepository();
            repository.TaskToReturn = null;

            TaskService taskService = new TaskService(repository);

            await Assert.ThrowsAsync<ArgumentException>(async () => await taskService.CreateTaskAsync(2, 1, ""));
            Assert.False(repository.AddWasCalled);
        }
    }
}
