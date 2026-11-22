using Moq;
using ProjectManagement.Application.Abstractions;
using ProjectManagement.Application.Services;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Tests
{
    public class TaskServiceMoqTests
    {
        [Fact]
        public async Task CreateTaskAsync_WhenTaskExists_ThrowsException()
        {
            Mock<ITaskRepository> repositoryMock = new();
            repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new ProjectTask(1, 10, "Existing task"));

            TaskService taskService = new TaskService(repositoryMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(async () => await taskService.CreateTaskAsync(1, 10, "New task"));
            repositoryMock.Verify(r => r.AddAsync(It.IsAny<ProjectTask>()), Times.Never);
        }
        [Fact]
        public async Task CreateTaskAsync_WhenTaskDoesNotExist_CreatesTask()
        {
            Mock<ITaskRepository> repositoryMock = new();
            repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((ProjectTask?)null);

            TaskService taskService = new TaskService(repositoryMock.Object);

            ProjectTask createdTask = await taskService.CreateTaskAsync(1, 10, "New task");

            Assert.Equal(1, createdTask.Id);
            Assert.Equal("New task", createdTask.Title);

            repositoryMock.Verify(r => r.AddAsync(It.Is<ProjectTask>(task => task.Id == 1 && task.ProjectId == 10)), Times.Once);
        }
        [Fact]
        public async Task CreateTaskAsync_WhenTitleIsEmpty_ThrowsArgumentException()
        {
            Mock<ITaskRepository> repositoryMock = new();
            repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((ProjectTask?)null);

            TaskService taskService = new TaskService(repositoryMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(async () => await taskService.CreateTaskAsync(2, 10, ""));
            repositoryMock.Verify(r => r.AddAsync(It.IsAny<ProjectTask>()),Times.Never);


        }
    }
}
