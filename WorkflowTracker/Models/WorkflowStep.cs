namespace WorkflowTracker.Models
{
    public class WorkflowStep
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WorkflowId { get; set; }
        public string StepName { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public string ActionType { get; set; } = null!; // input, approve_reject
        public string? NextStep { get; set; }
        public bool RequiresValidation { get; set; } = false;
        public int Order { get; set; } = 0;
    }
}
