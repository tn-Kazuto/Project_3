using System.Security.Claims;
using JamesThew.NotificationService.DTOs;
using JamesThew.NotificationService.Services;
using JamesThew.Shared.Contracts.DTOs.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamesThew.NotificationService.Controllers;

/// <summary>Notification center endpoints for the authenticated account.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class NotificationsController(
    NotificationApplicationService notifications,
    IFirebasePushDispatcher? pushDispatcher = null) : ControllerBase
{
    /// <summary>Returns notifications belonging to the authenticated account.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<NotificationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(ApiResponse<IEnumerable<NotificationDto>>.Fail("Unauthorized."));
        }

        return Ok(await notifications.GetAllAsync(userId, cancellationToken));
    }

    /// <summary>Returns the unread count and the ten newest notifications for the navigation bar.</summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponse<NotificationSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(ApiResponse<NotificationSummaryDto>.Fail("Unauthorized."));
        }

        return Ok(await notifications.GetSummaryAsync(userId, cancellationToken));
    }

    /// <summary>Returns the unread notification count for the authenticated account.</summary>
    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(ApiResponse<int>.Fail("Unauthorized."));
        }

        return Ok(await notifications.GetUnreadCountAsync(userId, cancellationToken));
    }

    /// <summary>Marks one notification as read when it belongs to the authenticated account.</summary>
    [HttpPut("{id:int}/read")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(ApiResponse<bool>.Fail("Unauthorized."));
        }

        var result = await notifications.MarkAsReadAsync(id, userId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Marks all notifications belonging to the authenticated account as read.</summary>
    [HttpPut("read-all")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(ApiResponse<int>.Fail("Unauthorized."));
        }

        return Ok(await notifications.MarkAllAsReadAsync(userId, cancellationToken));
    }

    /// <summary>Returns public Firebase Web SDK configuration when web push is enabled.</summary>
    [HttpGet("push-config")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<FirebaseWebPushConfigDto>), StatusCodes.Status200OK)]
    public IActionResult GetPushConfig()
    {
        var config = pushDispatcher?.GetPublicWebConfig() ?? new FirebaseWebPushConfigDto { Enabled = false };
        return Ok(ApiResponse<FirebaseWebPushConfigDto>.Ok(config));
    }

    /// <summary>Binds an FCM device token to the authenticated account.</summary>
    [HttpPost("device-tokens")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterDeviceToken(
        [FromBody] RegisterDeviceTokenRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(ApiResponse<bool>.Fail("Unauthorized."));
        }

        var result = await notifications.RegisterDeviceTokenAsync(userId, request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Unbinds an FCM device token from the authenticated account (typically on logout).</summary>
    [HttpDelete("device-tokens")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UnregisterDeviceToken(
        [FromQuery] string? token,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(ApiResponse<bool>.Fail("Unauthorized."));
        }

        var targetToken = token;
        if (string.IsNullOrWhiteSpace(targetToken) && Request.HasJsonContentType())
        {
            try
            {
                var body = await Request.ReadFromJsonAsync<UnregisterDeviceTokenRequest>(cancellationToken);
                targetToken = body?.Token;
            }
            catch (System.Text.Json.JsonException)
            {
                return BadRequest(ApiResponse<bool>.Fail("Invalid device token request payload."));
            }
        }

        var result = await notifications.UnregisterDeviceTokenAsync(userId, targetToken, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Returns Firebase push connectivity and device counts for the Admin console.</summary>
    [HttpGet("admin/push-status")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<AdminPushStatusDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminPushStatus(CancellationToken cancellationToken)
        => Ok(await notifications.GetAdminPushStatusAsync(cancellationToken));

    /// <summary>Broadcasts an Admin notification to in-app Notifications, SignalR, and Firebase FCM.</summary>
    [HttpPost("admin/broadcast")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<AdminBroadcastNotificationResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> BroadcastFromAdmin(
        [FromBody] AdminBroadcastNotificationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await notifications.BroadcastFromAdminAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Lists all Admin-configured recurring daily or monthly notification schedules.</summary>
    [HttpGet("admin/schedules")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<NotificationScheduleDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminSchedules(CancellationToken cancellationToken)
        => Ok(await notifications.GetRecurringSchedulesAsync(cancellationToken));

    /// <summary>Creates a recurring daily or monthly Admin notification schedule.</summary>
    [HttpPost("admin/schedules")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<NotificationScheduleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateAdminSchedule(
        [FromBody] CreateNotificationScheduleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await notifications.CreateRecurringScheduleAsync(request, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Toggles an Admin recurring schedule between active and paused.</summary>
    [HttpPatch("admin/schedules/{scheduleId:int}/toggle")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<NotificationScheduleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ToggleAdminSchedule(int scheduleId, CancellationToken cancellationToken)
    {
        var result = await notifications.ToggleRecurringScheduleAsync(scheduleId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Manually triggers an Admin recurring schedule immediately.</summary>
    [HttpPost("admin/schedules/{scheduleId:int}/run-now")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<AdminBroadcastNotificationResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RunAdminScheduleNow(int scheduleId, CancellationToken cancellationToken)
    {
        var periodKey = $"manual.{Guid.NewGuid():N}";
        var result = await notifications.DispatchScheduleAsync(scheduleId, periodKey, DateTime.UtcNow, cancellationToken);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Deletes an Admin recurring notification schedule.</summary>
    [HttpDelete("admin/schedules/{scheduleId:int}")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteAdminSchedule(int scheduleId, CancellationToken cancellationToken)
    {
        var result = await notifications.DeleteRecurringScheduleAsync(scheduleId, cancellationToken);
        return result.Success ? Ok(result) : NotFound(result);
    }

    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        return int.TryParse(value, out userId);
    }
}
