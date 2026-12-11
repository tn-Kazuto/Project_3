using backend.DTOs;
using backend.Entities;
using backend.Repositories;
using backend.Services.EventBus;
using JamesThew.Shared.Contracts.Events;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    /// <summary>
    /// Announcement business logic implementation.
    /// Per SRS:
    /// - Admin publishes contest winner announcements.
    /// - All users (including non-members) can view announcements to see contest winners.
    /// </summary>
    public class AnnouncementService : IAnnouncementService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEventBus? _eventBus;
        private readonly ILogger<AnnouncementService>? _logger;

        public AnnouncementService(IUnitOfWork uow, IEventBus? eventBus = null, ILogger<AnnouncementService>? logger = null)
        {
            _uow = uow;
            _eventBus = eventBus;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<AnnouncementDto>>> GetAllAsync()
        {
            var announcements = await _uow.Repository<Announcement>().QueryReadOnly()
                .Include(a => a.Contest)
                .Include(a => a.WinnerEntry)
                    .ThenInclude(w => w!.User)
                .OrderByDescending(a => a.PublishedAt)
                .Select(a => MapToDto(a))
                .ToListAsync();

            return ApiResponse<IEnumerable<AnnouncementDto>>.Ok(announcements);
        }

        public async Task<ApiResponse<JamesThew.Shared.Contracts.DTOs.Common.PagedResult<AnnouncementDto>>> GetPagedAsync(int page, int pageSize)
        {
            var query = _uow.Repository<Announcement>().QueryReadOnly();
            var totalCount = await query.CountAsync();
            var pageIndex = Math.Max(1, page);
            var safePageSize = Math.Clamp(pageSize, 1, 50);
            var announcements = await query
                .Include(announcement => announcement.Contest)
                .Include(announcement => announcement.WinnerEntry)
                    .ThenInclude(entry => entry!.User)
                .OrderByDescending(announcement => announcement.PublishedAt)
                .ThenByDescending(announcement => announcement.AnnouncementId)
                .Skip((pageIndex - 1) * safePageSize)
                .Take(safePageSize)
                .Select(announcement => MapToDto(announcement))
                .ToListAsync();

            return ApiResponse<JamesThew.Shared.Contracts.DTOs.Common.PagedResult<AnnouncementDto>>.Ok(new JamesThew.Shared.Contracts.DTOs.Common.PagedResult<AnnouncementDto>
            {
                Items = announcements,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = safePageSize
            });
        }

        public async Task<ApiResponse<AnnouncementDto>> GetByIdAsync(int id)
        {
            var announcement = await _uow.Repository<Announcement>().QueryReadOnly()
                .Include(a => a.Contest)
                .Include(a => a.WinnerEntry)
                    .ThenInclude(w => w!.User)
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return ApiResponse<AnnouncementDto>.Fail("Announcement not found.");
            }

            return ApiResponse<AnnouncementDto>.Ok(MapToDto(announcement));
        }

        public async Task<ApiResponse<AnnouncementDto>> CreateAsync(CreateAnnouncementRequest request)
        {
            Contest? associatedContest = null;
            if (request.ContestId.HasValue)
            {
                associatedContest = await _uow.Repository<Contest>()
                    .GetByIdAsync(request.ContestId.Value);
                if (associatedContest == null)
                {
                    return ApiResponse<AnnouncementDto>.Fail("Associated contest not found.");
                }
            }

            if (request.WinnerEntryId.HasValue)
            {
                var winnerEntry = await _uow.Repository<ContestEntry>()
                    .GetByIdAsync(request.WinnerEntryId.Value);
                if (winnerEntry == null)
                {
                    return ApiResponse<AnnouncementDto>.Fail("Associated winner entry not found.");
                }
                if (associatedContest == null)
                {
                    associatedContest = await _uow.Repository<Contest>().GetByIdAsync(winnerEntry.ContestId);
                }
            }

            if (associatedContest != null && associatedContest.IsActive)
            {
                associatedContest.IsActive = false;
                _uow.Repository<Contest>().Update(associatedContest);
            }

            var announcement = new Announcement
            {
                ContestId = request.ContestId,
                WinnerEntryId = request.WinnerEntryId,
                Title = request.Title.Trim(),
                Content = request.Content.Trim(),
                PublishedAt = DateTime.UtcNow
            };

            await _uow.Repository<Announcement>().AddAsync(announcement);
            await _uow.SaveChangesAsync();

            // Publish ContestWinnerAnnouncedEvent to RabbitMQ
            if (_eventBus != null && request.WinnerEntryId.HasValue)
            {
                try
                {
                    var entry = await _uow.Repository<ContestEntry>().Query()
                        .Include(e => e.User)
                        .Include(e => e.Contest)
                        .FirstOrDefaultAsync(e => e.EntryId == request.WinnerEntryId.Value);

                    if (entry != null)
                    {
                        var winnerName = entry.UserId != null
                            ? (entry.User?.FullName ?? entry.User?.Username ?? "Member")
                            : (entry.GuestName ?? "Guest");
                        var winnerEmail = entry.UserId != null
                            ? (entry.User?.Email ?? "")
                            : (entry.GuestEmail ?? "");

                        await _eventBus.PublishAsync(
                            "jamesthew.events",
                            "contest.announced",
                            new ContestWinnerAnnouncedEvent(
                                entry.ContestId,
                                entry.Contest?.Title ?? announcement.Title,
                                entry.EntryId,
                                winnerName,
                                winnerEmail,
                                "Official Grand Champion Prize",
                                announcement.Content,
                                announcement.PublishedAt,
                                entry.UserId
                            ));
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Non-blocking event publish failed for announcement {AnnouncementId}", announcement.AnnouncementId);
                }
            }

            return await GetByIdAsync(announcement.AnnouncementId);
        }

        public async Task<ApiResponse> DeleteAsync(int id)
        {
            var announcement = await _uow.Repository<Announcement>().GetByIdAsync(id);
            if (announcement == null)
            {
                return ApiResponse.Fail("Announcement not found.");
            }

            _uow.Repository<Announcement>().Remove(announcement);
            await _uow.SaveChangesAsync();

            return ApiResponse.Ok("Announcement deleted successfully.");
        }

        private static AnnouncementDto MapToDto(Announcement a)
        {
            string? winnerName = null;
            if (a.WinnerEntry != null)
            {
                winnerName = a.WinnerEntry.UserId != null
                    ? (a.WinnerEntry.User?.FullName ?? a.WinnerEntry.User?.Username)
                    : a.WinnerEntry.GuestName;
            }

            return new AnnouncementDto
            {
                AnnouncementId = a.AnnouncementId,
                ContestId = a.ContestId,
                ContestTitle = a.Contest?.Title,
                WinnerEntryId = a.WinnerEntryId,
                WinnerTitle = a.WinnerEntry?.Title,
                WinnerName = winnerName,
                Title = a.Title,
                Content = a.Content,
                PublishedAt = a.PublishedAt,
                IsEmailSent = a.IsEmailSent
            };
        }
    }
}

