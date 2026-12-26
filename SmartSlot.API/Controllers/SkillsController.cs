using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Skills;
using SmartSlot.BusinessTier.Services.Interface;

namespace SmartSlot.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Manager,Admin")]
    [Route("api/skills")]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] string? category,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _skillService.GetListAsync(category, page, size, cancellationToken);
            return Ok(ApiResponse<PagedResponse<SkillResponse>>.Ok(result, "Get skills successfully"));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _skillService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<SkillResponse>.Ok(result, "Get skill successfully"));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSkillRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _skillService.CreateAsync(request, cancellationToken);
            return Ok(ApiResponse<SkillResponse>.Ok(result, "Create skill successfully"));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSkillRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _skillService.UpdateAsync(id, request, cancellationToken);
            return Ok(ApiResponse<SkillResponse>.Ok(result, "Update skill successfully"));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _skillService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResponse.Ok("Delete skill successfully"));
        }
    }
}
