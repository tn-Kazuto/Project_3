using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace JamesThew.NotificationService.Hubs;

/// <summary>Public SignalR hub broadcasting live contest vote updates to active viewers.</summary>
[AllowAnonymous]
public sealed class ContestLiveHub : Hub
{
    public Task JoinContestChannel(int contestId) =>
        contestId > 0
            ? Groups.AddToGroupAsync(Context.ConnectionId, GroupName(contestId))
            : Task.CompletedTask;

    public Task LeaveContestChannel(int contestId) =>
        contestId > 0
            ? Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(contestId))
            : Task.CompletedTask;

    public static string GroupName(int contestId) => $"contest:{contestId}";
}
