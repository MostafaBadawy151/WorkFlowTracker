using WorkflowTracker.Models;

namespace WorkflowTracker.Repositories.Interfaces
{
    public interface IValidationLogRepository : IGenericRepository<ValidationLog>
    {
        Task<IEnumerable<ValidationLog>> GetByProcessIdAsync(Guid processId);
        Task SaveChangesAsync();

    }
}
