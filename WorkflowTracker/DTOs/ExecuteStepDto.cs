namespace WorkflowTracker.DTOs
{
    public class ExecuteStepDto 
    {
        public Guid ProcessId { get; set; } 
        public string StepName { get; set; } = null!;
        public string PerformedBy { get; set; } = null!;
        public string Action { get; set; } = null!; 
        public string? Notes { get; set; } }

}
