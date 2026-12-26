using Microsoft.Extensions.Options;
using SmartSlot.BusinessTier.Configuration;
using SmartSlot.BusinessTier.Exceptions;
using SmartSlot.BusinessTier.Payload.Auth;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.BusinessTier.Utils;
using SmartSlot.DataTier.Abstractions;
using SmartSlot.DataTier.Enums;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Interfaces;

namespace SmartSlot.BusinessTier.Services.Implements
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly AuthOptions _authOptions;

        public AuthService(
            IUnitOfWork unitOfWork,
            IClock clock,
            JwtTokenGenerator jwtTokenGenerator,
            IOptions<AuthOptions> authOptions)
        {
            _unitOfWork = unitOfWork;
            _clock = clock;
            _jwtTokenGenerator = jwtTokenGenerator;
            _authOptions = authOptions.Value;
        }

        public async Task<LoginResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default)
        {
            var email = NormalizeEmail(request.Email);
            var user = await FindUserByEmailAsync(email, asNoTracking: false, cancellationToken);

            if (user == null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
            {
                if (user != null)
                {
                    await RegisterFailedLoginAsync(user, cancellationToken);
                }

                throw new UnauthorizedAppException("Invalid email or password.");
            }

            EnsureAccountCanLogin(user);

            user.FailedLoginCount = 0;
            user.LockoutEndAt = null;
            user.LastLoginAt = _clock.UtcNow;

            var response = await IssueTokensAsync(user, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return response;
        }

        public async Task<LoginResponse> RefreshAsync(
            RefreshTokenRequest request,
            CancellationToken cancellationToken = default)
        {
            var tokenHash = TokenHasher.Hash(request.RefreshToken);
            var storedToken = await _unitOfWork
                .GetRepository<RefreshToken>()
                .FirstOrDefaultAsync(
                    predicate: t => t.TokenHash == tokenHash,
                    asNoTracking: false,
                    cancellationToken: cancellationToken);

            if (storedToken == null ||
                storedToken.RevokedAt != null ||
                storedToken.ExpiresAt <= _clock.UtcNow)
            {
                throw new UnauthorizedAppException("Invalid or expired refresh token.");
            }

            var user = await GetActiveUserAsync(storedToken.UserId, asNoTracking: false, cancellationToken);
            EnsureAccountCanLogin(user);

            storedToken.RevokedAt = _clock.UtcNow;
            var response = await IssueTokensAsync(user, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return response;
        }

        public async Task LogoutAsync(
            int userId,
            RefreshTokenRequest request,
            CancellationToken cancellationToken = default)
        {
            var tokenHash = TokenHasher.Hash(request.RefreshToken);
            var storedToken = await _unitOfWork
                .GetRepository<RefreshToken>()
                .FirstOrDefaultAsync(
                    predicate: t => t.TokenHash == tokenHash && t.UserId == userId,
                    asNoTracking: false,
                    cancellationToken: cancellationToken);

            if (storedToken != null && storedToken.RevokedAt == null)
            {
                storedToken.RevokedAt = _clock.UtcNow;
                await _unitOfWork.CommitAsync(cancellationToken);
            }
        }

        public async Task<AuthUserResponse> GetMeAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var user = await GetActiveUserAsync(userId, asNoTracking: true, cancellationToken);
            return MapUser(user);
        }

        public async Task<ForgotPasswordResponse> ForgotPasswordAsync(
            ForgotPasswordRequest request,
            CancellationToken cancellationToken = default)
        {
            const string genericMessage = "If the email exists, a password reset token has been issued.";
            var email = NormalizeEmail(request.Email);
            var user = await FindUserByEmailAsync(email, asNoTracking: true, cancellationToken);

            if (user == null || user.Status != RecordStatus.Active)
            {
                return new ForgotPasswordResponse { Message = genericMessage };
            }

            var utcNow = _clock.UtcNow;
            var rawToken = TokenHasher.GenerateToken();
            var resetToken = new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = TokenHasher.Hash(rawToken),
                CreatedAt = utcNow,
                ExpiresAt = utcNow.AddMinutes(_authOptions.ResetTokenMinutes)
            };

            await _unitOfWork.GetRepository<PasswordResetToken>().InsertAsync(resetToken, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return new ForgotPasswordResponse
            {
                Message = genericMessage,
                ResetToken = _authOptions.ReturnResetTokenInResponse ? rawToken : null,
                ExpiresAt = _authOptions.ReturnResetTokenInResponse ? resetToken.ExpiresAt : null
            };
        }

        public async Task ResetPasswordAsync(
            ResetPasswordRequest request,
            CancellationToken cancellationToken = default)
        {
            ValidateNewPassword(request.NewPassword);

            var email = NormalizeEmail(request.Email);
            var user = await FindUserByEmailAsync(email, asNoTracking: false, cancellationToken);
            if (user == null || user.Status != RecordStatus.Active)
            {
                throw new AppException("Invalid or expired reset token.");
            }

            var tokenHash = TokenHasher.Hash(request.Token);
            var resetToken = await _unitOfWork
                .GetRepository<PasswordResetToken>()
                .FirstOrDefaultAsync(
                    predicate: t => t.UserId == user.Id && t.TokenHash == tokenHash,
                    asNoTracking: false,
                    cancellationToken: cancellationToken);

            if (resetToken == null ||
                resetToken.UsedAt != null ||
                resetToken.ExpiresAt <= _clock.UtcNow)
            {
                throw new AppException("Invalid or expired reset token.");
            }

            user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
            user.FailedLoginCount = 0;
            user.LockoutEndAt = null;
            resetToken.UsedAt = _clock.UtcNow;

            await RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        public async Task ChangePasswordAsync(
            int userId,
            ChangePasswordRequest request,
            CancellationToken cancellationToken = default)
        {
            ValidateNewPassword(request.NewPassword);

            var user = await GetActiveUserAsync(userId, asNoTracking: false, cancellationToken);
            if (!PasswordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            {
                throw new UnauthorizedAppException("Current password is incorrect.");
            }

            if (PasswordHasher.Verify(request.NewPassword, user.PasswordHash))
            {
                throw new AppException("New password must be different from the current password.");
            }

            user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
            await RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private async Task<LoginResponse> IssueTokensAsync(User user, CancellationToken cancellationToken)
        {
            var utcNow = _clock.UtcNow;
            var (accessToken, accessExpiresAt) = _jwtTokenGenerator.GenerateAccessToken(user, utcNow);
            var rawRefreshToken = TokenHasher.GenerateToken();
            var refreshExpiresAt = utcNow.AddDays(_authOptions.RefreshTokenDays);

            await _unitOfWork.GetRepository<RefreshToken>().InsertAsync(
                new RefreshToken
                {
                    UserId = user.Id,
                    TokenHash = TokenHasher.Hash(rawRefreshToken),
                    CreatedAt = utcNow,
                    ExpiresAt = refreshExpiresAt
                },
                cancellationToken);

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = rawRefreshToken,
                AccessTokenExpiresAt = accessExpiresAt,
                RefreshTokenExpiresAt = refreshExpiresAt,
                User = MapUser(user)
            };
        }

        private async Task RegisterFailedLoginAsync(User user, CancellationToken cancellationToken)
        {
            user.FailedLoginCount += 1;
            if (user.FailedLoginCount >= _authOptions.MaxFailedLoginAttempts)
            {
                user.LockoutEndAt = _clock.UtcNow.AddMinutes(_authOptions.LockoutMinutes);
                user.FailedLoginCount = 0;
            }

            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private void EnsureAccountCanLogin(User user)
        {
            if (user.Status != RecordStatus.Active)
            {
                throw new ForbiddenAppException("This account is inactive.");
            }

            if (user.LockoutEndAt.HasValue && user.LockoutEndAt.Value > _clock.UtcNow)
            {
                throw new UnauthorizedAppException("This account is temporarily locked. Please try again later.");
            }
        }

        private async Task<User?> FindUserByEmailAsync(
            string email,
            bool asNoTracking,
            CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .GetRepository<User>()
                .FirstOrDefaultAsync(
                    predicate: u => u.Email == email,
                    asNoTracking: asNoTracking,
                    cancellationToken: cancellationToken);
        }

        private async Task<User> GetActiveUserAsync(
            int userId,
            bool asNoTracking,
            CancellationToken cancellationToken)
        {
            var user = await _unitOfWork
                .GetRepository<User>()
                .FirstOrDefaultAsync(
                    predicate: u => u.Id == userId,
                    asNoTracking: asNoTracking,
                    cancellationToken: cancellationToken);

            if (user == null)
            {
                throw new NotFoundAppException("User not found.");
            }

            if (user.Status != RecordStatus.Active)
            {
                throw new ForbiddenAppException("This account is inactive.");
            }

            return user;
        }

        private async Task RevokeAllRefreshTokensAsync(int userId, CancellationToken cancellationToken)
        {
            var tokens = await _unitOfWork
                .GetRepository<RefreshToken>()
                .GetListAsync(
                    predicate: t => t.UserId == userId && t.RevokedAt == null,
                    asNoTracking: false,
                    cancellationToken: cancellationToken);

            var utcNow = _clock.UtcNow;
            foreach (var token in tokens)
            {
                token.RevokedAt = utcNow;
            }
        }

        private void ValidateNewPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < _authOptions.MinPasswordLength)
            {
                throw new AppException($"Password must be at least {_authOptions.MinPasswordLength} characters.");
            }
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static AuthUserResponse MapUser(User user)
        {
            return new AuthUserResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Status = user.Status
            };
        }
    }
}
