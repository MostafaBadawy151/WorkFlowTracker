using WorkflowTracker.DTOs;
using WorkflowTracker.Models;

namespace WorkflowTracker.Services
{
    public record ValidationResult(bool Success, string? Message);

    public interface IValidationService
    {
        Task<ValidationResultDto> ValidateStepAsync(string stepName, ExecuteStepDto dto);

    }
}
