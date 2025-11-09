namespace WorkflowTracker.Repositories.Implementations
{
    using Microsoft.EntityFrameworkCore;
    using WorkflowTracker.Data;
    using WorkflowTracker.Models;
    using WorkflowTracker.Repositories.Interfaces;

    public class ProcessRepository : GenericRepository<Process>, IProcessRepository
    {
        public ProcessRepository(AppDbContext context) : base(context) { }

        public async Task<Process?> GetProcessWithStepsAsync(Guid id)
        {
            return await _context.Processes.Include(p => p.Steps)
                                           .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Process>> QueryProcessesAsync(Guid? workflowId, string? status, string? assignedTo)
        {
            var query = _context.Processes.Include(p => p.Steps).AsQueryable();

            if (workflowId.HasValue)
                query = query.Where(p => p.WorkflowId == workflowId.Value);

            if (!string.IsNullOrEmpty(status) &&
                Enum.TryParse<ProcessStatus>(status, true, out var st))
                query = query.Where(p => p.Status == st);

            if (!string.IsNullOrEmpty(assignedTo))
                query = query.Where(p => p.Steps.Any(s => !s.IsCompleted && s.AssignedTo == assignedTo));

            return await query.ToListAsync();
        }
    }

}
