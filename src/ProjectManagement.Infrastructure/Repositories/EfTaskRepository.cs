using ProjectManagement.Application.Abstractions;
using ProjectManagement.Infrastructure.Persistence;
using ProjectManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagement.Infrastructure.Repositories
{
    public class EfTaskRepository: ITaskRepository
    {
        private readonly AppDbContext _dbContext;
        public EfTaskRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProjectTask?> GetByIdAsync(int id)
        {
            return await _dbContext.Tasks
        .FirstOrDefaultAsync(task => task.Id == id);
        }

        public async Task<IReadOnlyList<ProjectTask>> GetByProjectIdAsync(int projectId)
        {
             IReadOnlyList<ProjectTask> result = await _dbContext.Tasks
                .Where(task => task.ProjectId == projectId)
                .ToListAsync();
            return result;
        }
        public async Task AddAsync(ProjectTask task)
        {
            await _dbContext.Tasks.AddAsync(task);
            await _dbContext.SaveChangesAsync();
        }
    }
}
