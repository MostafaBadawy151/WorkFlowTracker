using WorkflowTracker.Models;

namespace WorkflowTracker.Repositories.Interfaces
{
    public interface IWorkflowRepository : IGenericRepository<Workflow>
    {
        Task<Workflow?> GetWorkflowWithStepsAsync(Guid id);
        Task<IEnumerable<Workflow>> GetAllWithStepsAsync();

    }
}
