using SmartSlot.BusinessTier.Payload.Assignments;
using SmartSlot.BusinessTier.Payload.Recommendations;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface IAssignmentService
    {
        Task<TeamRecommendationResponse> ApproveAsync(
            int recommendationId,
            int managerId,
            RecommendationDecisionRequest request,
            CancellationToken cancellationToken = default);

        Task<TeamRecommendationResponse> RejectAsync(
            int recommendationId,
            int managerId,
            RecommendationDecisionRequest request,
            CancellationToken cancellationToken = default);

        Task<TeamRecommendationResponse> AdjustAsync(
            int recommendationId,
            int managerId,
            AdjustRecommendationRequest request,
            CancellationToken cancellationToken = default);

        Task<IList<ProjectAssignmentResponse>> GetByProjectAsync(
            int projectId,
            CancellationToken cancellationToken = default);

        Task<SimulatedTeamResponse> SimulateManualAsync(
            int projectId,
            ManualAssignmentRequest request,
            CancellationToken cancellationToken = default);

        Task<IList<ProjectAssignmentResponse>> AssignManualAsync(
            int projectId,
            int managerId,
            ManualAssignmentRequest request,
            CancellationToken cancellationToken = default);
    }
}
