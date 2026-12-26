using SmartSlot.BusinessTier.Configuration;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Users;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.BusinessTier.Utils;
using SmartSlot.DataTier.Abstractions;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;
using Microsoft.Extensions.Options;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly AuthOptions _authOptions;

        public UserService(
            IUnitOfWork unitOfWork,
            IClock clock,
            IOptions<AuthOptions> authOptions)
        {
            _unitOfWork = unitOfWork;
            _clock = clock;
            _authOptions = authOptions.Value;
        }

        public async Task<PagedResponse<UserResponse>> GetListAsync(
            UserRole? role,
            RecordStatus? status,
            int page,
            int size,
            CancellationToken cancellationToken = default)
        {
            (page, size) = PagingHelper.Normalize(page, size);

            var paging = await _unitOfWork.GetRepository<User>().GetPagingListAsync(
                predicate: u =>
                    (!role.HasValue || u.Role == role.Value) &&
                    (!status.HasValue || u.Status == status.Value),
                orderBy: q => q.OrderBy(u => u.FullName),
                page: page,
                size: size,
                cancellationToken: cancellationToken);

            return new PagedResponse<UserResponse>
            {
                Page = paging.Page,
                Size = paging.Size,
                Total = paging.Total,
                TotalPages = paging.TotalPages,
                Items = paging.Items.Select(Map).ToList()
            };
        }

        public async Task<UserResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await GetUserAsync(id, asNoTracking: true, cancellationToken);
            return Map(user);
        }

        public async Task<UserResponse> CreateAsync(
            CreateUserRequest request,
            CancellationToken cancellationToken = default)
        {
            ValidatePassword(request.Password);
            ValidateRole(request.Role);

            var email = NormalizeEmail(request.Email);
            await EnsureEmailUniqueAsync(email, excludeId: null, cancellationToken);

            var user = new User
            {
                FullName = NormalizeRequired(request.FullName, "Full name"),
                Email = email,
                PasswordHash = PasswordHasher.Hash(request.Password),
                Role = request.Role,
                Status = RecordStatus.Active,
                FailedLoginCount = 0,
                CreatedAt = _clock.UtcNow
            };

            await _unitOfWork.GetRepository<User>().InsertAsync(user, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Map(user);
        }

        public async Task<UserResponse> UpdateAsync(
            int id,
            int currentUserId,
            UpdateUserRequest request,
            CancellationToken cancellationToken = default)
        {
            ValidateRole(request.Role);
            ValidateStatus(request.Status);

            var user = await GetUserAsync(id, asNoTracking: false, cancellationToken);

            if (id == currentUserId && request.Status == RecordStatus.Inactive)
            {
                throw new AppException("You cannot deactivate your own account.");
            }

            if (id == currentUserId && request.Role != user.Role)
            {
                throw new AppException("You cannot change your own role.");
            }

            if (user.Role == UserRole.Admin &&
                user.Status == RecordStatus.Active &&
                (request.Role != UserRole.Admin || request.Status != RecordStatus.Active))
            {
                await EnsureAnotherActiveAdminExistsAsync(id, cancellationToken);
            }

            user.FullName = NormalizeRequired(request.FullName, "Full name");
            user.Role = request.Role;
            user.Status = request.Status;

            if (request.Status == RecordStatus.Inactive)
            {
                await RevokeRefreshTokensAsync(user.Id, cancellationToken);
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return Map(user);
        }

        public async Task ResetPasswordAsync(
            int id,
            AdminResetPasswordRequest request,
            CancellationToken cancellationToken = default)
        {
            ValidatePassword(request.NewPassword);

            var user = await GetUserAsync(id, asNoTracking: false, cancellationToken);
            user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
            user.FailedLoginCount = 0;
            user.LockoutEndAt = null;

            await RevokeRefreshTokensAsync(user.Id, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private async Task<User> GetUserAsync(int id, bool asNoTracking, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(
                predicate: u => u.Id == id,
                asNoTracking: asNoTracking,
                cancellationToken: cancellationToken);

            if (user == null)
            {
                throw new NotFoundAppException("User not found.");
            }

            return user;
        }

        private async Task EnsureEmailUniqueAsync(string email, int? excludeId, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.GetRepository<User>().AnyAsync(
                u => u.Email == email && (!excludeId.HasValue || u.Id != excludeId.Value),
                cancellationToken);

            if (exists)
            {
                throw new ConflictAppException("User email already exists.");
            }
        }

        private async Task EnsureAnotherActiveAdminExistsAsync(int excludeUserId, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.GetRepository<User>().AnyAsync(
                u => u.Id != excludeUserId &&
                     u.Role == UserRole.Admin &&
                     u.Status == RecordStatus.Active,
                cancellationToken);

            if (!exists)
            {
                throw new AppException("Cannot remove the last active Admin account.");
            }
        }

        private async Task RevokeRefreshTokensAsync(int userId, CancellationToken cancellationToken)
        {
            var tokens = await _unitOfWork.GetRepository<RefreshToken>().GetListAsync(
                predicate: t => t.UserId == userId && t.RevokedAt == null,
                asNoTracking: false,
                cancellationToken: cancellationToken);

            var utcNow = _clock.UtcNow;
            foreach (var token in tokens)
            {
                token.RevokedAt = utcNow;
            }
        }

        private void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < _authOptions.MinPasswordLength)
            {
                throw new AppException($"Password must be at least {_authOptions.MinPasswordLength} characters.");
            }
        }

        private static void ValidateRole(UserRole role)
        {
            if (role != UserRole.Manager && role != UserRole.Admin)
            {
                throw new AppException("Role must be Manager or Admin.");
            }
        }

        private static void ValidateStatus(RecordStatus status)
        {
            if (status != RecordStatus.Active && status != RecordStatus.Inactive)
            {
                throw new AppException("Status must be Active or Inactive.");
            }
        }

        private static UserResponse Map(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Status = user.Status,
                LastLoginAt = user.LastLoginAt,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static string NormalizeRequired(string value, string fieldName)
        {
            var normalized = value.Trim();
            if (string.IsNullOrWhiteSpace(normalized))
            {
                throw new AppException($"{fieldName} is required.");
            }

            return normalized;
        }
    }
}
