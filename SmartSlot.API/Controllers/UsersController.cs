using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSlot.BusinessTier.Payload.Common;
using SmartSlot.BusinessTier.Payload.Users;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.DataTier.Enums;
using System.Security.Claims;

namespace SmartSlot.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] UserRole? role,
            [FromQuery] RecordStatus? status,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _userService.GetListAsync(role, status, page, size, cancellationToken);
            return Ok(ApiResponse<PagedResponse<UserResponse>>.Ok(result, "Get users successfully"));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _userService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<UserResponse>.Ok(result, "Get user successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateUserRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _userService.CreateAsync(request, cancellationToken);
            return Ok(ApiResponse<UserResponse>.Ok(result, "Create user successfully"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateUserRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _userService.UpdateAsync(id, GetCurrentUserId(), request, cancellationToken);
            return Ok(ApiResponse<UserResponse>.Ok(result, "Update user successfully"));
        }

        [HttpPost("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(
            int id,
            [FromBody] AdminResetPasswordRequest request,
            CancellationToken cancellationToken)
        {
            await _userService.ResetPasswordAsync(id, request, cancellationToken);
            return Ok(ApiResponse.Ok("Reset user password successfully"));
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
