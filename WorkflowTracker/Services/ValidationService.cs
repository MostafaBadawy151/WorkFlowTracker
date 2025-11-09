using System.Net.Http;
using System.Text;
using System.Text.Json;
using WorkflowTracker.DTOs;
using WorkflowTracker.Models;
using WorkflowTracker.Repositories.Interfaces;

namespace WorkflowTracker.Services
{
    public class ValidationService : IValidationService
    {
        private readonly IValidationLogRepository _logRepo;
        private readonly ILogger<ValidationService> _logger;
        private readonly HttpClient _httpClient;

        public ValidationService(
            IValidationLogRepository logRepo,
            ILogger<ValidationService> logger,
            HttpClient httpClient)
        {
            _logRepo = logRepo;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<ValidationResultDto> ValidateStepAsync(string stepName, ExecuteStepDto dto)
        {
            _logger.LogInformation("Starting validation for step {StepName} by {User}", stepName, dto.PerformedBy);

            bool approved = await SimulateExternalValidationAsync(stepName, dto);

            string message = approved
                ? $"{stepName} was approved by {dto.PerformedBy}."
                : $"{stepName} was rejected by {dto.PerformedBy}.";

            var log = new ValidationLog
            {
                ProcessId = dto.ProcessId,
                StepName = stepName,
                PerformedBy = dto.PerformedBy,
                Success = approved,
                Message = message,
                Timestamp = DateTime.UtcNow
            };

            await _logRepo.AddAsync(log);
            await _logRepo.SaveChangesAsync();

            _logger.LogInformation($"Validation result logged for step {stepName}: {approved}");

            // Check rejected attempts count for tracking
            if (!approved)
                await TrackRejectedAttemptsAsync(dto.ProcessId);

            return new ValidationResultDto
            {
                IsValid = approved,
                Message = message
            };
        }

       
        private async Task<bool> SimulateExternalValidationAsync(string stepName, ExecuteStepDto dto)
        {
            try
            {
                // Simulated external validation delay
                await Task.Delay(700);

                // Simulated payload
                var payload = new
                {
                    StepName = stepName,
                    PerformedBy = dto.PerformedBy,
                    ProcessId = dto.ProcessId,
                    Timestamp = DateTime.UtcNow
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");

                // Simulate an API call (fake endpoint)
                var response = await _httpClient.PostAsync("https://jsonplaceholder.typicode.com/posts", content);

                // Simulated logic:
                // - If PerformedBy contains "reject" → always reject
                // - Otherwise, approve if API returned OK
                if (dto.PerformedBy.Contains("reject", StringComparison.OrdinalIgnoreCase))
                    return false;

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "External validation failed for step {StepName}", stepName);
                return false; // Fail-safe: treat exceptions as failed validations
            }
        }

       
        private async Task TrackRejectedAttemptsAsync(Guid processId)
        {
            var rejectedLogs = await _logRepo.GetByProcessIdAsync(processId);
            int rejectCount = rejectedLogs.Count(x => x.Success == false);

            if (rejectCount > 0)
                _logger.LogWarning("Process {ProcessId} has been rejected {Count} time(s)", processId, rejectCount);

            // Optional: if more than 3 rejections, trigger escalation
            if (rejectCount >= 3)
            {
                _logger.LogError("Process {ProcessId} exceeded maximum rejection limit", processId);
                // Here you could call a notification service or mark the process as failed in DB
            }
        }
    }
}
