using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Features.Tasks.Commands.BulkUpdateTaskStatus;
using ProjectManagement.Application.Features.Tasks.Commands.CreateTask;
using ProjectManagement.Application.Features.Tasks.Commands.UpdateTask;
using ProjectManagement.Application.Features.Tasks.Queries.GetTasks;
using ProjectManagement.Application.Features.Tasks.Queries.GetTaskById;
using ProjectManagement.Application.Features.Tasks.Queries.GetTasksByProject;
using Microsoft.AspNetCore.Authorization;
using ProjectManagement.API.Services;

namespace ProjectManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        public TasksController(IMediator mediator, ICurrentUserService currentUserService)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskDto>>> GetTasks()
        {
            var result = await _mediator.Send(new GetTasksQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateTask([FromBody] CreateTaskCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("bulk-status")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<ActionResult<BulkUpdateResult>> BulkUpdateStatus([FromBody] BulkUpdateTaskStatusCommand command)
        {
            command.UpdatedBy = _currentUserService.Username;

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID mismatch");

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<List<TaskDto>>> GetTasksByProject(int projectId)
        {
            var result = await _mediator.Send(new GetTasksByProjectQuery { ProjectId = projectId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTaskById(int id)
        {
            var result = await _mediator.Send(new GetTaskByIdQuery { Id = id });
            return Ok(result);
        }
    }
}