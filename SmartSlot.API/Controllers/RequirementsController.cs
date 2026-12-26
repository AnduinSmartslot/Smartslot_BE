using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Requirements;
using SmartSlot.BusinessTier.Services.Interface;

namespace SmartSlot.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Manager,Admin")]
    [Route("api/requirements")]
    public class RequirementsController : ControllerBase
    {
        private readonly IRequirementService _requirementService;

        public RequirementsController(IRequirementService requirementService)
        {
            _requirementService = requirementService;
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateRequirementRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _requirementService.UpdateAsync(id, request, cancellationToken);
            return Ok(ApiResponse<RequirementResponse>.Ok(result, "Update requirement successfully"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _requirementService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResponse.Ok("Delete requirement successfully"));
        }
    }
}
