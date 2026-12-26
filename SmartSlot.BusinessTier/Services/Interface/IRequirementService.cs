using SmartSlot.BusinessTier.Payload.Requirements;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface IRequirementService
    {
        Task<IList<RequirementResponse>> GetByProjectAsync(int projectId, CancellationToken cancellationToken = default);

        Task<RequirementResponse> CreateAsync(
            int projectId,
            CreateRequirementRequest request,
            CancellationToken cancellationToken = default);

        Task<RequirementResponse> UpdateAsync(
            int id,
            UpdateRequirementRequest request,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
