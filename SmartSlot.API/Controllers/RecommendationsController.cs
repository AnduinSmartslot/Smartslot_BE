using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSlot.BusinessTier.Payload.AI;
using SmartSlot.BusinessTier.Payload.Assignments;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Recommendations;
using SmartSlot.BusinessTier.Services.Interface;
using System.Security.Claims;

namespace SmartSlot.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Manager,Admin")]
    [Route("api")]
    public class RecommendationsController : ControllerBase
    {
        private readonly ITeamRecommendationService _recommendationService;
        private readonly IAssignmentService _assignmentService;
        private readonly IAIAssignmentExplanationService _explanationService;

        public RecommendationsController(
            ITeamRecommendationService recommendationService,
            IAssignmentService assignmentService,
            IAIAssignmentExplanationService explanationService)
        {
            _recommendationService = recommendationService;
            _assignmentService = assignmentService;
            _explanationService = explanationService;
        }

        [HttpPost("projects/{projectId:int}/generate-ai-explanation")]
        public async Task<IActionResult> GenerateAiExplanation(
            int projectId,
            [FromBody] GenerateAiExplanationRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _explanationService.GenerateAsync(projectId, request, cancellationToken);
            return Ok(ApiResponse<AiExplanationResponse>.Ok(result, "Generate AI explanation successfully"));
        }

        [HttpPost("projects/{projectId:int}/recommendations/generate")]
        public async Task<IActionResult> Generate(int projectId, CancellationToken cancellationToken)
        {
            var result = await _recommendationService.GenerateAsync(projectId, cancellationToken);
            return Ok(ApiResponse<RecommendationRunResponse>.Ok(result, "Generate recommendations successfully"));
        }

        [HttpGet("projects/{projectId:int}/recommendations")]
        public async Task<IActionResult> GetByProject(int projectId, CancellationToken cancellationToken)
        {
            var result = await _recommendationService.GetByProjectAsync(projectId, cancellationToken);
            return Ok(ApiResponse<IList<RecommendationRunResponse>>.Ok(result, "Get recommendations successfully"));
        }

        [HttpGet("recommendations/{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _recommendationService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<TeamRecommendationResponse>.Ok(result, "Get recommendation successfully"));
        }

        [HttpPost("recommendations/{id:int}/simulate")]
        public async Task<IActionResult> Simulate(
            int id,
            [FromBody] SimulateRecommendationRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _recommendationService.SimulateAsync(id, request, cancellationToken);
            return Ok(ApiResponse<SimulatedTeamResponse>.Ok(result, "Simulate recommendation successfully"));
        }

        [HttpPost("recommendations/{id:int}/approve")]
        public async Task<IActionResult> Approve(
            int id,
            [FromBody] RecommendationDecisionRequest? request,
            CancellationToken cancellationToken)
        {
            var result = await _assignmentService.ApproveAsync(
                id,
                GetCurrentUserId(),
                request ?? new RecommendationDecisionRequest(),
                cancellationToken);
            return Ok(ApiResponse<TeamRecommendationResponse>.Ok(result, "Approve recommendation successfully"));
        }

        [HttpPost("recommendations/{id:int}/reject")]
        public async Task<IActionResult> Reject(
            int id,
            [FromBody] RecommendationDecisionRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _assignmentService.RejectAsync(id, GetCurrentUserId(), request, cancellationToken);
            return Ok(ApiResponse<TeamRecommendationResponse>.Ok(result, "Reject recommendation successfully"));
        }

        [HttpPost("recommendations/{id:int}/adjust")]
        public async Task<IActionResult> Adjust(
            int id,
            [FromBody] AdjustRecommendationRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _assignmentService.AdjustAsync(id, GetCurrentUserId(), request, cancellationToken);
            return Ok(ApiResponse<TeamRecommendationResponse>.Ok(result, "Adjust recommendation successfully"));
        }

        [HttpGet("projects/{projectId:int}/assignments")]
        public async Task<IActionResult> GetAssignments(int projectId, CancellationToken cancellationToken)
        {
            var result = await _assignmentService.GetByProjectAsync(projectId, cancellationToken);
            return Ok(ApiResponse<IList<ProjectAssignmentResponse>>.Ok(result, "Get assignments successfully"));
        }

        [HttpPost("projects/{projectId:int}/assignments/simulate")]
        public async Task<IActionResult> SimulateManual(
            int projectId,
            [FromBody] ManualAssignmentRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _assignmentService.SimulateManualAsync(projectId, request, cancellationToken);
            return Ok(ApiResponse<SimulatedTeamResponse>.Ok(result, "Simulate manual assignment successfully"));
        }

        [HttpPost("projects/{projectId:int}/assignments/manual")]
        public async Task<IActionResult> AssignManual(
            int projectId,
            [FromBody] ManualAssignmentRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _assignmentService.AssignManualAsync(
                projectId,
                GetCurrentUserId(),
                request,
                cancellationToken);
            return Ok(ApiResponse<IList<ProjectAssignmentResponse>>.Ok(result, "Manual assignment successfully"));
        }

        private int GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(value, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid access token.");
            }

            return userId;
        }
    }
}
