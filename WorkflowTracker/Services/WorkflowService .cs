
using WorkflowTracker.DTOs;
using WorkflowTracker.Models;
using WorkflowTracker.Repositories.Interfaces;

namespace WorkflowTracker.Services
{
    public class WorkflowService : IWorkflowService
    {
        private readonly IWorkflowRepository _workflowRepo;
        private readonly IProcessRepository _processRepo;
        private readonly IValidationService _validation;
        private readonly ILogger<WorkflowService> _logger;

        public WorkflowService(
            IWorkflowRepository workflowRepo,
            IProcessRepository processRepo,
            IValidationService validation,
            ILogger<WorkflowService> logger)
        {
            _workflowRepo = workflowRepo;
            _processRepo = processRepo;
            _validation = validation;
            _logger = logger;
        }

        public async Task<Workflow?> CreateWorkflowAsync(WorkflowCreateDto dto)
        {
            try
            {
                _logger.LogInformation("Creating workflow: {Name}", dto.Name);

                var wf = new Workflow { Name = dto.Name, Description = dto.Description };
                int order = 0;

                foreach (var s in dto.Steps.OrderBy(x => x.Order))
                {
                    wf.Steps.Add(new WorkflowStep
                    {
                        StepName = s.StepName,
                        AssignedTo = s.AssignedTo,
                        ActionType = s.ActionType,
                        NextStep = s.NextStep,
                        RequiresValidation = s.RequiresValidation,
                        Order = s.Order > 0 ? s.Order : order++
                    });
                }

                await _workflowRepo.AddAsync(wf);
                await _workflowRepo.SaveAsync();

                _logger.LogInformation("Workflow created successfully: {WorkflowId}", wf.Id);
                return wf;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating workflow: {Name}", dto.Name);
                return null;
            }
        }

        public async Task<Process?> StartProcessAsync(Guid workflowId, string initiator)
        {
            try
            {
                _logger.LogInformation("Starting process for workflow {WorkflowId} by {Initiator}", workflowId, initiator);

                var wf = await _workflowRepo.GetWorkflowWithStepsAsync(workflowId);
                if (wf == null)
                {
                    _logger.LogWarning("Workflow not found: {WorkflowId}", workflowId);
                    return null;
                }

                var process = new Process
                {
                    WorkflowId = wf.Id,
                    Initiator = initiator,
                    Status = ProcessStatus.Active,
                    StartedAt = DateTime.UtcNow,
                    Steps = wf.Steps.Select(s => new ProcessStep
                    {
                        StepName = s.StepName,
                        AssignedTo = s.AssignedTo,
                        ActionType = s.ActionType
                    }).ToList()
                };

                await _processRepo.AddAsync(process);
                await _processRepo.SaveAsync();

                _logger.LogInformation("Process started successfully: {ProcessId}", process.Id);
                return process;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting process for workflow {WorkflowId}", workflowId);
                return null;
            }
        }

        public async Task<ProcessStep?> ExecuteStepAsync(ExecuteStepDto dto)
        {
            try
            {
                _logger.LogInformation("Executing step {StepName} for process {ProcessId}", dto.StepName, dto.ProcessId);

                var process = await _processRepo.GetProcessWithStepsAsync(dto.ProcessId);
                if (process == null)
                {
                    _logger.LogWarning("Process not found: {ProcessId}", dto.ProcessId);
                    return null;
                }

                var step = process.Steps.FirstOrDefault(s => s.StepName == dto.StepName && !s.IsCompleted);
                if (step == null)
                {
                    _logger.LogWarning("Step not found or already completed: {StepName}", dto.StepName);
                    return null;
                }

                var wfStep = (await _workflowRepo.GetWorkflowWithStepsAsync(process.WorkflowId))?
                             .Steps.FirstOrDefault(x => x.StepName == dto.StepName);

                if (wfStep?.RequiresValidation == true)
                {
                    var validation = await _validation.ValidateStepAsync(wfStep.StepName, dto);
                    if (!validation.IsValid)
                    {
                        _logger.LogWarning("Validation failed for step {StepName}: {Message}", wfStep.StepName, validation.Message);
                        step.IsRejected = true;
                        process.Status = ProcessStatus.Rejected;
                        process.CompletedAt = DateTime.UtcNow;

                        _processRepo.Update(process);
                        await _processRepo.SaveAsync();
                        return step;
                    }
                }

                step.PerformedBy = dto.PerformedBy;
                step.Action = dto.Action;
                step.PerformedAt = DateTime.UtcNow;
                step.IsCompleted = true;

                if (dto.Action.Equals("reject", StringComparison.OrdinalIgnoreCase))
                {
                    step.IsRejected = true;
                    process.Status = ProcessStatus.Rejected;
                    process.CompletedAt = DateTime.UtcNow;
                }
                else if (string.IsNullOrEmpty(wfStep?.NextStep) || wfStep.NextStep == "Completed")
                {
                    process.Status = ProcessStatus.Completed;
                    process.CompletedAt = DateTime.UtcNow;
                }

                _processRepo.Update(process);
                await _processRepo.SaveAsync();

                _logger.LogInformation("Step executed successfully: {StepName} for process {ProcessId}", dto.StepName, dto.ProcessId);
                return step;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing step {StepName} for process {ProcessId}", dto.StepName, dto.ProcessId);
                return null;
            }
        }

        public async Task<IEnumerable<Process>> GetProcessesAsync(Guid? workflowId, string? status, string? assignedTo)
        {
            try
            {
                return await _processRepo.QueryProcessesAsync(workflowId, status, assignedTo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving processes");
                return Enumerable.Empty<Process>();
            }
        }

        public async Task<Workflow?> GetWorkflowByIdAsync(Guid id)
        {
            try
            {
                return await _workflowRepo.GetWorkflowWithStepsAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving workflow by id {WorkflowId}", id);
                return null;
            }
        }

        public async Task<IEnumerable<Workflow>> GetAllWorkflowsAsync()
        {
            try
            {
                return await _workflowRepo.GetAllWithStepsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all workflows");
                return Enumerable.Empty<Workflow>();
            }
        }

        public async Task<bool> UpdateWorkflowAsync(Guid id, WorkflowUpdateDto dto)
        {
            try
            {
                _logger.LogInformation("Updating workflow {WorkflowId}", id);

                var existing = await _workflowRepo.GetByIdAsync(id);
                if (existing == null)
                {
                    _logger.LogWarning("Workflow not found: {WorkflowId}", id);
                    return false;
                }

                existing.Name = dto.Name;
                existing.Description = dto.Description;

                _workflowRepo.Update(existing);
                await _workflowRepo.SaveAsync();

                _logger.LogInformation("Workflow updated successfully: {WorkflowId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating workflow {WorkflowId}", id);
                return false;
            }
        }
    }
}
