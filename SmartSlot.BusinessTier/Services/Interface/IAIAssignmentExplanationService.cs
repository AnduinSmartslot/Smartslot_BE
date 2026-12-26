using SmartSlot.BusinessTier.Payload.AI;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface IAIAssignmentExplanationService
    {
        Task<AiExplanationResponse> GenerateAsync(
            int projectId,
            GenerateAiExplanationRequest request,
            CancellationToken cancellationToken = default);
    }
}
