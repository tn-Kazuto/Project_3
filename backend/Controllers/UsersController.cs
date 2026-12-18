using System.Security.Claims;
using backend.DTOs;
using backend.Services;
using JamesThew.Shared.Contracts.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// User profile management controller allowing members and admin to view and edit profile details.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        private int? GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }

        /// <summary>
        /// Retrieves the profile information for the authenticated user.
        /// </summary>
        [HttpGet("profile")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse<UserDto>.Fail("Unauthorized access."));
            }

            var result = await _userService.GetProfileAsync(userId.Value);
            return Ok(result);
        }

        /// <summary>
        /// Updates the profile information (full name, phone) for the authenticated user.
        /// </summary>
        [HttpPut("profile")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<UserDto>.Fail("Validation failed", errors));
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse<UserDto>.Fail("Unauthorized access."));
            }

            var result = await _userService.UpdateProfileAsync(userId.Value, request);
            return Ok(result);
        }

        /// <summary>
        /// Changes the password of the authenticated user after verifying the current password.
        /// </summary>
        [HttpPost("change-password")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse.Fail("Validation failed", errors));
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse.Fail("Unauthorized access."));
            }

            var result = await _userService.ChangePasswordAsync(userId.Value, request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Renews or upgrades the subscription plan for the authenticated member.
        /// Records payment in the database and updates user subscription validity.
        /// </summary>
        [HttpPost("subscription/renew")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RenewSubscription(
            [FromBody] RenewSubscriptionRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<UserDto>.Fail("Validation failed", errors));
            }

            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse<UserDto>.Fail("Unauthorized access."));
            }

            var result = await _userService.RenewSubscriptionAsync(
                userId.Value,
                request,
                string.IsNullOrWhiteSpace(idempotencyKey) ? Guid.NewGuid().ToString("N") : idempotencyKey);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Retrieves registered accounts with pagination, search, and filtering for Admin dashboard.
        /// </summary>
        [HttpGet("admin")]
        [Authorize(Roles = AppConstants.Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<JamesThew.Shared.Contracts.DTOs.Common.PagedResult<UserDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAdminUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? role = null,
            [FromQuery] string? subscriptionStatus = null)
        {
            var result = await _userService.GetAdminUsersPagedAsync(page, pageSize, search, role, subscriptionStatus);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves membership subscription revenue statistics and financial metrics for Admin dashboard.
        /// </summary>
        [HttpGet("admin/revenue")]
        [Authorize(Roles = AppConstants.Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<RevenueStatsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAdminRevenueStats()
        {
            var result = await _userService.GetRevenueStatsAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves subscriber counts, gross subscription income, and the 90% Chef payout ledger for the Chef Studio.
        /// </summary>
        [HttpGet("chef/revenue")]
        [Authorize(Roles = AppConstants.RoleGroups.EditorialChefs)]
        [ProducesResponseType(typeof(ApiResponse<ChefRevenueStatsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetChefRevenueStats()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse<ChefRevenueStatsDto>.Fail("Unauthorized access."));
            }

            var result = await _userService.GetChefRevenueStatsAsync(userId.Value);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Updates an existing account role between MEMBER and CHEF. Restricted to Admin.
        /// </summary>
        [HttpPut("admin/{id:int}/role")]
        [Authorize(Roles = AppConstants.Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<UserDto>.Fail("Validation failed", errors));
            }

            var actingAdminId = GetCurrentUserId();
            if (actingAdminId == null)
            {
                return Unauthorized(ApiResponse<UserDto>.Fail("Unauthorized access."));
            }

            var result = await _userService.UpdateUserRoleAsync(id, actingAdminId.Value, request);
            if (!result.Success)
            {
                if (result.Message.Contains("FORBIDDEN", StringComparison.OrdinalIgnoreCase))
                {
                    return StatusCode(StatusCodes.Status403Forbidden, result);
                }
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Provisions a new contributing Chef account without requiring subscription payment. Restricted to Admin.
        /// </summary>
        [HttpPost("admin/chefs")]
        [Authorize(Roles = AppConstants.Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateChef([FromBody] CreateChefRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<UserDto>.Fail("Validation failed", errors));
            }

            var result = await _userService.CreateChefAsync(request);
            if (!result.Success)
            {
                if (result.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase) ||
                    result.Message.Contains("already taken", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(result);
                }
                return BadRequest(result);
            }

            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}

