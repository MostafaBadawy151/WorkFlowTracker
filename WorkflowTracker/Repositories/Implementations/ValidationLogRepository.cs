using Microsoft.EntityFrameworkCore;
using WorkflowTracker.Data;
using WorkflowTracker.Models;
using WorkflowTracker.Repositories.Interfaces;

namespace WorkflowTracker.Repositories.Implementations
{
    public class ValidationLogRepository : GenericRepository<ValidationLog>, IValidationLogRepository
    {
        public ValidationLogRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<ValidationLog>> GetByProcessIdAsync(Guid processId)
        {
            return await _dbSet.Where(v => v.ProcessId == processId)
                               .OrderByDescending(v => v.Timestamp)
                               .ToListAsync();
        }
        public async Task SaveChangesAsync()
        {
          await  _context.SaveChangesAsync();
        }
    }
}
