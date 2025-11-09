namespace WorkflowTracker.Models
{
    public class ProcessStep
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProcessId { get; set; }
        public string StepName { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public string ActionType { get; set; } = null!;
        public bool IsCompleted { get; set; } = false;
        public bool IsRejected { get; set; } = false;
        public string? PerformedBy { get; set; }
        public DateTime? PerformedAt { get; set; }
        public StepStatus Status { get; set; } = StepStatus.NotStarted;

        public string? Action { get; set; } // approve, reject, input
    }
    public enum StepStatus
    {
        NotStarted,
        Pending,
        Completed,
        Rejected
    }
}
