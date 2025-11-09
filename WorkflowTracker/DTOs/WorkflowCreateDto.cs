namespace WorkflowTracker.DTOs
{
    public class WorkflowCreateDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public List<WorkflowStepDto> Steps { get; set; } = new();
    }
}
