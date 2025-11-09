using WorkflowTracker.DTOs;
using WorkflowTracker.Models;

namespace WorkflowTracker.Services
{
    public interface IWorkflowService
    {
        Task<Workflow?> CreateWorkflowAsync(WorkflowCreateDto dto);
        Task<Workflow?> GetWorkflowByIdAsync(Guid id);
        Task<IEnumerable<Workflow>> GetAllWorkflowsAsync();
        Task<bool> UpdateWorkflowAsync(Guid id, WorkflowUpdateDto dto);

        Task<Process?> StartProcessAsync(Guid workflowId, string initiator);
        Task<ProcessStep?> ExecuteStepAsync(ExecuteStepDto dto);
        Task<IEnumerable<Process>> GetProcessesAsync(Guid? workflowId, string? status, string? assignedTo);
    }
}
