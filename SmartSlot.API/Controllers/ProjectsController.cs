using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Projects;
using SmartSlot.BusinessTier.Payload.Requirements;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.DataTier.Enums;

namespace SmartSlot.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Manager,Admin")]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IRequirementService _requirementService;

        public ProjectsController(
            IProjectService projectService,
            IRequirementService requirementService)
        {
            _projectService = projectService;
            _requirementService = requirementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] ProjectStatus? status,
            [FromQuery] ProjectPriority? priority,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _projectService.GetListAsync(status, priority, page, size, cancellationToken);
            return Ok(ApiResponse<PagedResponse<ProjectResponse>>.Ok(result, "Get projects successfully"));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _projectService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<ProjectResponse>.Ok(result, "Get project successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateProjectRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _projectService.CreateAsync(request, cancellationToken);
            return Ok(ApiResponse<ProjectResponse>.Ok(result, "Create project successfully"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateProjectRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _projectService.UpdateAsync(id, request, cancellationToken);
            return Ok(ApiResponse<ProjectResponse>.Ok(result, "Update project successfully"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _projectService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResponse.Ok("Delete project successfully"));
        }

        [HttpGet("{id:int}/requirements")]
        public async Task<IActionResult> GetRequirements(int id, CancellationToken cancellationToken)
        {
            var result = await _requirementService.GetByProjectAsync(id, cancellationToken);
            return Ok(ApiResponse<IList<RequirementResponse>>.Ok(result, "Get requirements successfully"));
        }

        [HttpPost("{id:int}/requirements")]
        public async Task<IActionResult> CreateRequirement(
            int id,
            [FromBody] CreateRequirementRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _requirementService.CreateAsync(id, request, cancellationToken);
            return Ok(ApiResponse<RequirementResponse>.Ok(result, "Create requirement successfully"));
        }
    }
}
