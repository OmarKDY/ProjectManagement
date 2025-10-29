using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Features.Projects.Commands.CreateProject;
using ProjectManagement.Application.Features.Projects.Commands.UpdateProject;
using ProjectManagement.Application.Features.Projects.Commands.DeleteProject;
using ProjectManagement.Application.Features.Projects.Queries.GetProjects;
using ProjectManagement.Application.Features.Projects.Queries.GetProjectById;
using ProjectManagement.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using ProjectManagement.API.Services;

namespace ProjectManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICachingService _cachingService;
        private readonly ICurrentUserService _currentUserService;

        public ProjectsController(IMediator mediator, ICachingService cachingService, ICurrentUserService currentUserService)
        {
            _mediator = mediator;
            _cachingService = cachingService;
            _currentUserService = currentUserService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProjectDto>>> GetProjects([FromQuery] GetProjectsQuery query)
        {
            var cacheKey = $"projects_{query.PageNumber}_{query.PageSize}_{query.SearchTerm}_{query.Status}";

            var result = await _cachingService.GetOrCreateAsync(cacheKey,
                async () => await _mediator.Send(query));

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<ActionResult<int>> CreateProject([FromBody] CreateProjectCommand command)
        {
            command.CreatedBy = _currentUserService.Username;

            var result = await _mediator.Send(command);
            _cachingService.Remove("projects_");
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetProjectById(int id)
        {
            var cacheKey = $"project_{id}";

            var result = await _cachingService.GetOrCreateAsync(cacheKey,
                async () => await _mediator.Send(new GetProjectByIdQuery { Id = id }));

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, [FromBody] UpdateProjectCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID mismatch");

            await _mediator.Send(command);

            // Invalidate cache
            _cachingService.Remove($"project_{id}");
            _cachingService.Remove("projects_");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            await _mediator.Send(new DeleteProjectCommand { Id = id });

            // Invalidate cache
            _cachingService.Remove($"project_{id}");
            _cachingService.Remove("projects_");

            return NoContent();
        }
    }
}