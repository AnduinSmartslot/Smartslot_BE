using SmartSlot.BusinessTier.Payload.Recommendations;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface ITeamRecommendationService
    {
        Task<RecommendationRunResponse> GenerateAsync(int projectId, CancellationToken cancellationToken = default);

        Task<IList<RecommendationRunResponse>> GetByProjectAsync(int projectId, CancellationToken cancellationToken = default);

        Task<TeamRecommendationResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<SimulatedTeamResponse> SimulateAsync(
            int id,
            SimulateRecommendationRequest request,
            CancellationToken cancellationToken = default);
    }
}
