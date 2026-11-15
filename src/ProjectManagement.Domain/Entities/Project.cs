namespace ProjectManagement.Domain.Entities
{
    public class Project
    {
        public int Id { get; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public bool IsArchived { get; private set; }

        public Project(int id, string name, string? description = null)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "ID must be greater than zero.");
            }

            ValidateName(name);
            
            if (description?.Length > 500)
            {
                throw new ArgumentOutOfRangeException(nameof(description), "Description cannot exceed 500 characters.");
            }

            Id = id;
            Name = name;
            Description = description;
        }

        public void Rename(string newName)
        {
            ValidateName(newName);

            Name = newName;
        }

        public void Archive()
        {
            IsArchived = true;
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            {
                throw new ArgumentException("Project name must contain 1–100 characters.", nameof(name));
            }
        }
    }
}
