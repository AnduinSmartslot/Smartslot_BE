using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Projects;
using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface IProjectService
    {
        Task<PagedResponse<ProjectResponse>> GetListAsync(
            ProjectStatus? status,
            ProjectPriority? priority,
            int page,
            int size,
            CancellationToken cancellationToken = default);

        Task<ProjectResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<ProjectResponse> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);

        Task<ProjectResponse> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
