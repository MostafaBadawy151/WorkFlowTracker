namespace WorkflowTracker.DTOs
{
    public class ValidationResultDto
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }

}
