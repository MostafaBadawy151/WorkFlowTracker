using WorkflowTracker.DTOs;
using WorkflowTracker.Models;
using WorkflowTracker.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace WorkflowTracker.Services
{
    public class ProcessService : IProcessService
    {
        private readonly IProcessRepository _processRepo;
        private readonly IWorkflowRepository _workflowRepo;
        private readonly IValidationService _validationService;
        private readonly ILogger<ProcessService> _logger;

        public ProcessService(
            IProcessRepository processRepo,
            IWorkflowRepository workflowRepo,
            IValidationService validationService,
            ILogger<ProcessService> logger)
        {
            _processRepo = processRepo;
            _workflowRepo = workflowRepo;
            _validationService = validationService;
            _logger = logger;
        }

        public async Task<Process?> StartProcessAsync(Guid workflowId, string initiator)
        {
            try
            {
                _logger.LogInformation("Starting new process for workflow {WorkflowId} by user {Initiator}", workflowId, initiator);

                var workflow = await _workflowRepo.GetWorkflowWithStepsAsync(workflowId);
                if (workflow == null)
                {
                    _logger.LogWarning("Cannot start process — workflow not found: {WorkflowId}", workflowId);
                    return null;
                }

                var process = new Process
                {
                    WorkflowId = workflow.Id,
                    Initiator = initiator,
                    Status = ProcessStatus.Active,
                    CurrentStep = workflow.Steps.First().StepName,
                    Steps = workflow.Steps.Select(s => new ProcessStep
                    {
                        StepName = s.StepName,
                        AssignedTo = s.AssignedTo,
                        ActionType = s.ActionType
                    }).ToList()
                };

                await _processRepo.AddAsync(process);
                await _processRepo.SaveAsync();

                _logger.LogInformation("Process {ProcessId} successfully started for workflow {WorkflowId}", process.Id, workflowId);
                return process;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start process for workflow {WorkflowId}. Error: {Message}", workflowId, ex.Message);
                return null; 
            }
        }

        public async Task<ProcessStep?> ExecuteStepAsync(ExecuteStepDto dto)
        {
            try
            {
                _logger.LogInformation("Executing step '{StepName}' for process {ProcessId} by user {PerformedBy}", dto.StepName, dto.ProcessId, dto.PerformedBy);

                var process = await _processRepo.GetProcessWithStepsAsync(dto.ProcessId);
                if (process == null)
                {
                    _logger.LogWarning("Process not found: {ProcessId}", dto.ProcessId);
                    return null;
                }

                var currentStep = process.Steps.FirstOrDefault(s => s.StepName == dto.StepName);
                if (currentStep == null)
                {
                    _logger.LogWarning("Invalid step name {StepName} for process {ProcessId}", dto.StepName, dto.ProcessId);
                    return null;
                }

                if (currentStep.AssignedTo != dto.PerformedBy)
                {
                    _logger.LogWarning("Unauthorized attempt by {User} to perform step {StepName} (assigned to {AssignedTo})",
                        dto.PerformedBy, dto.StepName, currentStep.AssignedTo);
                    return null;
                }

                // Validation if required
                bool requiresValidation = currentStep.StepName.Contains("Finance", StringComparison.OrdinalIgnoreCase);
                if (requiresValidation)
                {
                    _logger.LogInformation("Performing validation for step '{StepName}' in process {ProcessId}", dto.StepName, dto.ProcessId);

                    var validationResult = await _validationService.ValidateStepAsync(currentStep.StepName, dto);

                    if (!validationResult.IsValid)
                    {
                        process.Status = ProcessStatus.Rejected;
                        await _processRepo.SaveAsync();

                        _logger.LogWarning("Validation failed for step '{StepName}' in process {ProcessId}. Reason: {Message}",
                            dto.StepName, dto.ProcessId, validationResult.Message);

                        // Mark step as rejected but don't throw
                        currentStep.IsRejected = true;
                        currentStep.PerformedBy = dto.PerformedBy;
                        currentStep.PerformedAt = DateTime.UtcNow;
                        currentStep.Action = "Rejected";

                        _processRepo.Update(process);
                        await _processRepo.SaveAsync();
                        return currentStep;
                    }

                    _logger.LogInformation("Validation passed for step '{StepName}' in process {ProcessId}", dto.StepName, dto.ProcessId);
                }

                // Mark step as completed
                currentStep.Action = dto.Action;
                currentStep.PerformedBy = dto.PerformedBy;
                currentStep.PerformedAt = DateTime.UtcNow;

                // Determine next step
                var workflow = await _workflowRepo.GetWorkflowWithStepsAsync(process.WorkflowId);
                var nextWorkflowStep = workflow?.Steps
                    .FirstOrDefault(s => s.StepName == currentStep.StepName)?.NextStep;

                if (string.IsNullOrEmpty(nextWorkflowStep) || nextWorkflowStep == "Completed")
                {
                    process.CurrentStep = "Completed";
                    process.Status = ProcessStatus.Completed;
                    process.CompletedAt = DateTime.UtcNow;

                    _logger.LogInformation("Process {ProcessId} completed successfully.", process.Id);
                }
                else
                {
                    process.CurrentStep = nextWorkflowStep;
                    _logger.LogInformation("Process {ProcessId} moved to next step: {NextStep}", process.Id, nextWorkflowStep);
                }

                _processRepo.Update(process);
                await _processRepo.SaveAsync();

                return currentStep;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing step {StepName} for process {ProcessId}: {Message}",
                    dto.StepName, dto.ProcessId, ex.Message);
                return null;
            }
        }

        public async Task<IEnumerable<Process>> QueryProcessesAsync(Guid? workflowId, string? status, string? assignedTo)
        {
            try
            {
                _logger.LogInformation("Querying processes with filters - WorkflowId: {WorkflowId}, Status: {Status}, AssignedTo: {AssignedTo}",
                    workflowId, status, assignedTo);

                var result = await _processRepo.QueryProcessesAsync(workflowId, status, assignedTo);

                _logger.LogInformation("Retrieved {Count} processes matching filters.", result.Count());
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error querying processes. Filters - WorkflowId: {WorkflowId}, Status: {Status}, AssignedTo: {AssignedTo}",
                    workflowId, status, assignedTo);
                return Enumerable.Empty<Process>(); 
            }
        }
    }
}
