namespace WorkflowTracker.Models
{
    public enum ProcessStatus { Pending, Active, Completed, Rejected }

    public class Process
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WorkflowId { get; set; }
        public string Initiator { get; set; } = null!;
        public ProcessStatus Status { get; set; } = ProcessStatus.Pending;
        public string CurrentStep { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public ICollection<ProcessStep> Steps { get; set; } = new List<ProcessStep>();
    }
}
