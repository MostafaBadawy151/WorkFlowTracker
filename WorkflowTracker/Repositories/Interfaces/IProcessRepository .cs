using WorkflowTracker.Models;

namespace WorkflowTracker.Repositories.Interfaces
{
    public interface IProcessRepository : IGenericRepository<Process>
    {
        Task<Process?> GetProcessWithStepsAsync(Guid id);
        Task<IEnumerable<Process>> QueryProcessesAsync(Guid? workflowId, string? status, string? assignedTo);
    }

}
