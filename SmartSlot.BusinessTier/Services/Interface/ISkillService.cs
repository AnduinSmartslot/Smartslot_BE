using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Skills;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface ISkillService
    {
        Task<PagedResponse<SkillResponse>> GetListAsync(
            string? category,
            int page,
            int size,
            CancellationToken cancellationToken = default);

        Task<SkillResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<SkillResponse> CreateAsync(CreateSkillRequest request, CancellationToken cancellationToken = default);

        Task<SkillResponse> UpdateAsync(int id, UpdateSkillRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
