namespace WorkflowTracker.Repositories.Implementations
{
    using Microsoft.EntityFrameworkCore;
    using WorkflowTracker.Data;
    using WorkflowTracker.Models;
    using WorkflowTracker.Repositories.Interfaces;

    public class WorkflowRepository : GenericRepository<Workflow>, IWorkflowRepository
    {
        public WorkflowRepository(AppDbContext context) : base(context) { }

        public async Task<Workflow?> GetWorkflowWithStepsAsync(Guid id)
        {
            return await _context.Workflows.Include(w => w.Steps)
                                           .FirstOrDefaultAsync(w => w.Id == id);
        }
        public async Task<IEnumerable<Workflow>> GetAllWithStepsAsync()
        {
            return await _dbSet.Include(w => w.Steps)
                               .OrderBy(w => w.Name)
                               .ToListAsync();
        }
    }

}
