using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkflowTracker.DTOs;
using WorkflowTracker.Services;

namespace WorkflowTracker.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/workflows")]
    public class WorkflowsController : ControllerBase
    {
        private readonly IWorkflowService _workflowService;

        public WorkflowsController(IWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkflowCreateDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid workflow data.");

            var workflow = await _workflowService.CreateWorkflowAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = workflow.Id }, workflow);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var workflow = await _workflowService.GetWorkflowByIdAsync(id);
            if (workflow == null)
                return NotFound(new { Message = $"Workflow with ID {id} not found." });

            return Ok(workflow);
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var workflows = await _workflowService.GetAllWorkflowsAsync();
            return Ok(workflows);
        }

       
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] WorkflowUpdateDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid workflow data.");

            var updated = await _workflowService.UpdateWorkflowAsync(id, dto);
            if (!updated)
                return NotFound(new { Message = $"Workflow with ID {id} not found." });

            return NoContent();
        }
    }
}
