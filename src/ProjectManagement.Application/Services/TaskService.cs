using ProjectManagement.Application.Abstractions;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository ?? throw new ArgumentNullException(nameof(taskRepository));
    }

    public async Task<ProjectTask> CreateTaskAsync(int id, int projectId, string title)
    {
        if(await _taskRepository.GetByIdAsync(id) != null)
        {
            throw new InvalidOperationException("Task with this ID already exists");
        }

        ProjectTask task = new ProjectTask(id, projectId, title);

        await _taskRepository.AddAsync(task);

        return task;
    }

    public Task<ProjectTask?> GetByIdAsync(int id)
    {
        return _taskRepository.GetByIdAsync(id);
    }
} 