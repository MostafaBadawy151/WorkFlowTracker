using WorkflowTracker.DTOs;
using WorkflowTracker.Models;

namespace WorkflowTracker.Services
{
    public interface IProcessService
    {
        Task<Process?> StartProcessAsync(Guid workflowId, string initiator);
        Task<ProcessStep?> ExecuteStepAsync(ExecuteStepDto dto);
        Task<IEnumerable<Process>> QueryProcessesAsync(Guid? workflowId, string? status, string? assignedTo);
    }
}
