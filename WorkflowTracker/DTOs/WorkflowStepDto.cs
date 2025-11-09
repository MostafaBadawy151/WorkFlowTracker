namespace WorkflowTracker.DTOs
{
    public class WorkflowStepDto
    {
        public string StepName { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public string ActionType { get; set; } = null!;
        public string? NextStep { get; set; }
        public bool RequiresValidation { get; set; } = false;
        public int Order { get; set; } = 0;
    }
}
