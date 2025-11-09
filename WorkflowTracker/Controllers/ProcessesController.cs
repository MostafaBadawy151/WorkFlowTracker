using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkflowTracker.DTOs;
using WorkflowTracker.Services;

namespace WorkflowTracker.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/processes")]
    public class ProcessesController : ControllerBase
    {
        private readonly IProcessService _processService;

        public ProcessesController(IProcessService processService)
        {
            _processService = processService;
        }

        
        [HttpPost("start")]
        public async Task<IActionResult> Start([FromBody] StartProcessDto dto)
        {
            if (dto == null || dto.WorkflowId == Guid.Empty)
                return BadRequest("Invalid workflow or initiator information.");

            var process = await _processService.StartProcessAsync(dto.WorkflowId, dto.Initiator);
            return Ok(process);
        }

       
        [HttpPost("execute")]
        public async Task<IActionResult> Execute([FromBody] ExecuteStepDto dto)
        {
            if (dto == null || dto.ProcessId == Guid.Empty)
                return BadRequest("Invalid step execution request.");

            try
            {
                var result = await _processService.ExecuteStepAsync(dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal error: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Query(
            [FromQuery] Guid? workflow_id,
            [FromQuery] string? status,
            [FromQuery] string? assigned_to)
        {
            var processes = await _processService.QueryProcessesAsync(workflow_id, status, assigned_to);
            return Ok(processes);
        }
    }

}
