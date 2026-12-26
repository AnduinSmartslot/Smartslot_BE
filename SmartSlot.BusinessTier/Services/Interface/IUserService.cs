using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Users;
using SmartSlot.DataTier.Enums;

namespace SmartSlot.BusinessTier.Services.Interface
{
    public interface IUserService
    {
        Task<PagedResponse<UserResponse>> GetListAsync(
            UserRole? role,
            RecordStatus? status,
            int page,
            int size,
            CancellationToken cancellationToken = default);

        Task<UserResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

        Task<UserResponse> UpdateAsync(
            int id,
            int currentUserId,
            UpdateUserRequest request,
            CancellationToken cancellationToken = default);

        Task ResetPasswordAsync(
            int id,
            AdminResetPasswordRequest request,
            CancellationToken cancellationToken = default);
    }
}
