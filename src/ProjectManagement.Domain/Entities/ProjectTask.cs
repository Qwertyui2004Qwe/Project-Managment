namespace ProjectManagement.Domain.Entities
{
    public class ProjectTask
    {
        public int Id { get; }
        public int ProjectId { get; }
        public string Title { get; private set; }
        public bool IsCompleted { get; private set; }

        public ProjectTask(int id, int projectId, string title)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "ID must be greater than zero.");
            }

            if (projectId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(projectId), "Project ID must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(title) || title.Length > 100)
            {
                throw new ArgumentException("Task title must contain 1–100 characters", nameof(title));
            }

            Id = id;
            ProjectId = projectId;
            Title = title;
        }

        public void Complete()
        {
            IsCompleted = true;
        }
    }
}
