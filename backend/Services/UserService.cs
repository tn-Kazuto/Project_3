using backend.DTOs;
using backend.Entities;
using backend.Repositories;
using backend.Services.EventBus;
using JamesThew.Shared.Contracts.Constants;
using JamesThew.Shared.Contracts.DTOs.Billing;
using JamesThew.Shared.Contracts.Events;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    /// <summary>
    /// User profile management service implementing inline/modal profile updates and security checks.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly INotificationService? _notificationService;
        private readonly IEmailService? _emailService;
        private readonly IEventBus? _eventBus;
        private readonly ILogger<UserService>? _logger;
        private readonly IBillingServiceClient _billingServiceClient;

        public UserService(
            IUnitOfWork uow,
            INotificationService? notificationService = null,
            IEmailService? emailService = null,
            IEventBus? eventBus = null,
            ILogger<UserService>? logger = null,
            IBillingServiceClient? billingServiceClient = null)
        {
            _uow = uow;
            _notificationService = notificationService;
            _emailService = emailService;
            _eventBus = eventBus;
            _logger = logger;
            _billingServiceClient = billingServiceClient ?? throw new InvalidOperationException("Billing service client is required.");
        }

        public async Task<ApiResponse<UserDto>> GetProfileAsync(int userId)
        {
            var user = await _uow.Repository<User>().GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserDto>.Fail("User account not found.");
            }

            return ApiResponse<UserDto>.Ok(MapToDto(user));
        }

        public async Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileRequest request)
        {
            var userRepo = _uow.Repository<User>();
            var user = await userRepo.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserDto>.Fail("User account not found.");
            }

            user.FullName = request.FullName.Trim();
            user.Phone = request.Phone?.Trim();

            userRepo.Update(user);
            await _uow.SaveChangesAsync();

            return ApiResponse<UserDto>.Ok(MapToDto(user), "Profile updated successfully.");
        }

        public async Task<ApiResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request)
        {
            var userRepo = _uow.Repository<User>();
            var user = await userRepo.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse.Fail("User account not found.");
            }

            bool passwordCorrect = BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash);
            if (!passwordCorrect)
            {
                return ApiResponse.Fail("Current password is incorrect.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            userRepo.Update(user);
            await _uow.SaveChangesAsync();

            return ApiResponse.Ok("Password changed successfully.");
        }

        public async Task<ApiResponse<UserDto>> RenewSubscriptionAsync(
            int userId,
            RenewSubscriptionRequest request,
            string idempotencyKey)
        {
            return _billingServiceClient.IsEnabled
                ? await RenewWithBillingAsync(userId, request, idempotencyKey)
                : await RenewLegacyAsync(userId, request);
        }

        private async Task<ApiResponse<UserDto>> RenewWithBillingAsync(
            int userId,
            RenewSubscriptionRequest request,
            string idempotencyKey)
        {
            var userRepo = _uow.Repository<User>();
            var user = await userRepo.GetByIdAsync(userId);
            if (user is null) return ApiResponse<UserDto>.Fail("User account not found.");

            try
            {
                var subscription = await _billingServiceClient.RenewSubscriptionAsync(user, request, idempotencyKey);
                ApplySubscription(user, subscription);
                userRepo.Update(user);
                await _uow.SaveChangesAsync();
                return ApiResponse<UserDto>.Ok(MapToDto(user), "Subscription pass successfully renewed!");
            }
            catch (BillingServiceException exception)
            {
                _logger?.LogWarning(exception, "Billing checkout could not be confirmed for user {UserId}.", userId);
                return ApiResponse<UserDto>.Fail(exception.Message);
            }
        }

        private async Task<ApiResponse<UserDto>> RenewLegacyAsync(int userId, RenewSubscriptionRequest request)
        {
            var planUpper = request.PlanType.Trim().ToUpperInvariant();
            if (planUpper != "MONTHLY" && planUpper != "YEARLY" && planUpper != "ANNUAL")
            {
                return ApiResponse<UserDto>.Fail("Invalid plan type. Must be MONTHLY ($10) or YEARLY ($100).");
            }

            var cleanCard = request.CardNumber.Replace(" ", "").Replace("-", "");
            if (cleanCard.Length < 12 || cleanCard.Length > 19 || !cleanCard.All(char.IsDigit))
            {
                return ApiResponse<UserDto>.Fail("Invalid mock card number. Must be between 12 and 19 digits.");
            }

            var userRepo = _uow.Repository<User>();
            var paymentRepo = _uow.Repository<Payment>();
            var user = await userRepo.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserDto>.Fail("User account not found.");
            }

            decimal amount = (planUpper == "MONTHLY") ? 10.00m : 100.00m;
            var now = DateTime.UtcNow;

            DateTime baseDate = (user.SubscriptionEnd.HasValue && user.SubscriptionEnd.Value > now)
                ? user.SubscriptionEnd.Value
                : now;

            DateTime newSubscriptionEnd = (planUpper == "MONTHLY")
                ? baseDate.AddDays(30)
                : baseDate.AddYears(1);

            user.SubscriptionPlan = (planUpper == "ANNUAL") ? "YEARLY" : planUpper;
            user.SubscriptionAmount = amount;
            if (!user.SubscriptionStart.HasValue)
            {
                user.SubscriptionStart = now;
            }
            user.SubscriptionEnd = newSubscriptionEnd;

            userRepo.Update(user);

            var (adminShare, chefShare) = AppConstants.RevenueSplit.CalculateSplit(amount);
            var payment = new Payment
            {
                UserId = user.UserId,
                PlanType = user.SubscriptionPlan,
                Amount = amount,
                AdminShareAmount = adminShare,
                ChefShareAmount = chefShare,
                PaymentDate = now,
                Status = "COMPLETED"
            };

            await paymentRepo.AddAsync(payment);
            await _uow.SaveChangesAsync();

            // Trigger in-app notification & renewal receipt email (Phase U5)
            try
            {
                if (_notificationService != null)
                {
                    await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
                    {
                        UserId = user.UserId,
                        Title = "VIP Pass Renewal Confirmed",
                        Message = $"Your {user.SubscriptionPlan} pass has been extended until {newSubscriptionEnd:d}.",
                        TargetUrl = "/profile"
                    });
                }

                if (_emailService != null)
                {
                    _ = _emailService.SendWelcomeMembershipEmailAsync(user.Email, user.FullName, user.SubscriptionPlan ?? "VIP", amount);
                }

                if (_eventBus != null)
                {
                    await _eventBus.PublishAsync(
                        "jamesthew.events",
                        "subscription.activated",
                        new SubscriptionActivatedEvent(
                            user.UserId,
                            user.Email,
                            user.SubscriptionPlan ?? planUpper,
                            amount,
                            now,
                            newSubscriptionEnd,
                            now));
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Non-blocking notification/email dispatch failed while renewing subscription for user {UserId}", user.UserId);
            }

            return ApiResponse<UserDto>.Ok(MapToDto(user), "Subscription pass successfully renewed!");
        }

        public async Task<ApiResponse<JamesThew.Shared.Contracts.DTOs.Common.PagedResult<UserDto>>> GetAdminUsersPagedAsync(
            int page,
            int pageSize,
            string? search,
            string? role,
            string? subscriptionStatus)
        {
            var query = _uow.Repository<User>().QueryReadOnly().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term) ||
                    u.Username.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(role) && role.Trim().ToUpperInvariant() != "ALL")
            {
                var roleTerm = role.Trim().ToUpperInvariant();
                query = query.Where(u => u.Role == roleTerm);
            }

            if (!string.IsNullOrWhiteSpace(subscriptionStatus) && subscriptionStatus.Trim().ToUpperInvariant() != "ALL")
            {
                var statusTerm = subscriptionStatus.Trim().ToUpperInvariant();
                var now = DateTime.UtcNow;
                if (statusTerm == "ACTIVE")
                {
                    query = query.Where(u =>
                        u.Role == AppConstants.Roles.Admin ||
                        u.Role == AppConstants.Roles.Chef ||
                        (u.SubscriptionEnd.HasValue && u.SubscriptionEnd.Value > now));
                }
                else if (statusTerm == "EXPIRED")
                {
                    query = query.Where(u => u.Role == AppConstants.Roles.Member && (!u.SubscriptionEnd.HasValue || u.SubscriptionEnd.Value <= now));
                }
            }

            var totalCount = await query.CountAsync();
            var pageIndex = Math.Max(1, page);
            var safePageSize = Math.Clamp(pageSize, 1, 50);

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((pageIndex - 1) * safePageSize)
                .Take(safePageSize)
                .ToListAsync();

            var items = users.Select(MapToDto).ToList();

            var pagedResult = new JamesThew.Shared.Contracts.DTOs.Common.PagedResult<UserDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = safePageSize
            };

            return ApiResponse<JamesThew.Shared.Contracts.DTOs.Common.PagedResult<UserDto>>.Ok(pagedResult);
        }

        public async Task<ApiResponse<UserDto>> UpdateUserRoleAsync(
            int targetUserId,
            int actingAdminId,
            UpdateUserRoleRequest request)
        {
            var normalizedRole = request.Role.Trim().ToUpperInvariant();
            if (normalizedRole != AppConstants.Roles.Chef && normalizedRole != AppConstants.Roles.Member)
            {
                return ApiResponse<UserDto>.Fail("Invalid target role. Only CHEF or MEMBER roles may be assigned.");
            }

            if (targetUserId == actingAdminId)
            {
                return ApiResponse<UserDto>.Fail("FORBIDDEN: Administrators cannot modify their own role.");
            }

            var userRepo = _uow.Repository<User>();
            var user = await userRepo.GetByIdAsync(targetUserId);
            if (user == null)
            {
                return ApiResponse<UserDto>.Fail("User account not found.");
            }

            if (string.Equals(user.Role, AppConstants.Roles.Admin, StringComparison.OrdinalIgnoreCase))
            {
                return ApiResponse<UserDto>.Fail("FORBIDDEN: Administrator accounts cannot be reassigned.");
            }

            user.Role = normalizedRole;
            userRepo.Update(user);
            await _uow.SaveChangesAsync();

            return ApiResponse<UserDto>.Ok(MapToDto(user), $"User role updated to {normalizedRole}.");
        }

        public async Task<ApiResponse<UserDto>> CreateChefAsync(CreateChefRequest request)
        {
            var userRepo = _uow.Repository<User>();
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();
            var normalizedUsername = request.Username.Trim();

            if (await userRepo.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
            {
                return ApiResponse<UserDto>.Fail("An account with this email address already exists.");
            }

            if (await userRepo.AnyAsync(u => u.Username.ToLower() == normalizedUsername.ToLower()))
            {
                return ApiResponse<UserDto>.Fail("Username is already taken. Please choose another.");
            }

            var chef = new User
            {
                Username = normalizedUsername,
                Email = normalizedEmail,
                FullName = request.FullName.Trim(),
                Phone = request.Phone?.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = AppConstants.Roles.Chef,
                IsEmailVerified = true,
                CreatedAt = DateTime.UtcNow
            };

            await userRepo.AddAsync(chef);
            await _uow.SaveChangesAsync();

            return ApiResponse<UserDto>.Ok(MapToDto(chef), "Chef account provisioned successfully.");
        }

        public async Task<ApiResponse<RevenueStatsDto>> GetRevenueStatsAsync()
        {
            var snapshot = await LoadCompletedLedgerSnapshotAsync();
            return ApiResponse<RevenueStatsDto>.Ok(BuildRevenueStatsDto(snapshot));
        }

        public async Task<ApiResponse<ChefRevenueStatsDto>> GetChefRevenueStatsAsync(int currentUserId)
        {
            var userRepo = _uow.Repository<User>();
            var actor = await userRepo.GetByIdAsync(currentUserId);
            if (actor == null)
            {
                return ApiResponse<ChefRevenueStatsDto>.Fail("User account not found.");
            }

            var snapshot = await LoadCompletedLedgerSnapshotAsync();
            var chefDisplayName = string.Equals(actor.Role, AppConstants.Roles.Chef, StringComparison.OrdinalIgnoreCase)
                ? actor.FullName
                : snapshot.ChefAccountName;

            var monthlyPayments = snapshot.CompletedTransactions.Where(p => p.PlanType == "MONTHLY").ToList();
            var yearlyPayments = snapshot.CompletedTransactions.Where(p => p.PlanType == "YEARLY").ToList();

            var dto = new ChefRevenueStatsDto
            {
                ChefAccountName = chefDisplayName,
                ChefSharePercentage = AppConstants.RevenueSplit.ChefSharePercentage,
                AdminCommissionPercentage = AppConstants.RevenueSplit.AdminCommissionPercentage,
                TotalSubscribersCount = snapshot.TotalMembers,
                ActiveSubscribersCount = snapshot.ActiveSubscribers,
                ExpiredSubscribersCount = snapshot.ExpiredSubscribers,
                MonthlySubscribersCount = snapshot.MonthlyActiveSubscribers,
                YearlySubscribersCount = snapshot.YearlyActiveSubscribers,
                TotalTransactions = snapshot.CompletedTransactions.Count,
                MonthlyTransactionsCount = monthlyPayments.Count,
                YearlyTransactionsCount = yearlyPayments.Count,
                TotalGrossRevenue = snapshot.CompletedTransactions.Sum(p => p.Amount),
                MonthlyGrossRevenue = monthlyPayments.Sum(p => p.Amount),
                YearlyGrossRevenue = yearlyPayments.Sum(p => p.Amount),
                ChefNetEarnings = snapshot.CompletedTransactions.Sum(p => p.ChefShareAmount),
                ChefMonthlyEarnings = monthlyPayments.Sum(p => p.ChefShareAmount),
                ChefYearlyEarnings = yearlyPayments.Sum(p => p.ChefShareAmount),
                AdminPlatformFeeTotal = snapshot.CompletedTransactions.Sum(p => p.AdminShareAmount),
                PaymentGatewayMode = snapshot.GatewayMode,
                RecentTransactions = snapshot.CompletedTransactions
                    .Take(20)
                    .Select(tx => new ChefSubscriptionTransactionDto
                    {
                        PaymentId = tx.PaymentId,
                        SubscriberName = tx.FullName,
                        PlanType = tx.PlanType,
                        GrossAmount = tx.Amount,
                        ChefEarnedAmount = tx.ChefShareAmount,
                        AdminFeeAmount = tx.AdminShareAmount,
                        PaymentDate = tx.PaymentDate,
                        Status = tx.Status
                    })
                    .ToList()
            };

            return ApiResponse<ChefRevenueStatsDto>.Ok(dto);
        }

        private sealed record LedgerSnapshot(
            List<PaymentTransactionDto> CompletedTransactions,
            int ActiveSubscribers,
            int MonthlyActiveSubscribers,
            int YearlyActiveSubscribers,
            int ExpiredSubscribers,
            int TotalMembers,
            string ChefAccountName,
            string GatewayMode);

        private async Task<LedgerSnapshot> LoadCompletedLedgerSnapshotAsync()
        {
            var userRepo = _uow.Repository<User>();
            var allUsers = await userRepo.QueryReadOnly().ToListAsync();
            var members = allUsers.Where(u => u.Role == AppConstants.Roles.Member).ToList();
            var primaryChef = allUsers
                .Where(u => u.Role == AppConstants.Roles.Chef)
                .OrderBy(u => u.CreatedAt)
                .FirstOrDefault();
            var chefAccountName = primaryChef?.FullName ?? "Resident Chef Account";

            var now = DateTime.UtcNow;
            var activeMemberList = members.Where(u => u.SubscriptionEnd.HasValue && u.SubscriptionEnd.Value > now).ToList();
            var activeSubscribers = activeMemberList.Count;
            var monthlyActiveSubscribers = activeMemberList.Count(u => NormalizePlanType(u.SubscriptionPlan) == "MONTHLY");
            var yearlyActiveSubscribers = activeMemberList.Count(u => NormalizePlanType(u.SubscriptionPlan) == "YEARLY");
            var expiredSubscribers = members.Count - activeSubscribers;
            var totalMembers = members.Count;

            List<PaymentTransactionDto> completedTransactions;
            var gatewayMode = "SIMULATED_SANDBOX";

            if (_billingServiceClient.IsEnabled)
            {
                try
                {
                    var remotePayments = await _billingServiceClient.GetAllPaymentsAsync();
                    var usersById = allUsers.ToDictionary(u => u.UserId);

                    gatewayMode = "MICROSERVICES_SIMULATED_SANDBOX";
                    var completedRemote = remotePayments
                        .Where(p => string.Equals(p.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase) ||
                                    string.Equals(p.Status, "SUCCESS", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(p => p.PaymentDateUtc)
                        .ToList();

                    var usedIds = new HashSet<int>();
                    completedTransactions = completedRemote.Select((p, idx) =>
                    {
                        usersById.TryGetValue(p.UserId, out var owner);
                        var displayId = p.LegacySourcePaymentId ?? (10000 + idx + 1);
                        while (!usedIds.Add(displayId))
                        {
                            displayId++;
                        }

                        var (adminShare, chefShare) = AppConstants.RevenueSplit.ResolveSplit(
                            p.Amount, p.AdminShareAmount, p.ChefShareAmount);

                        return new PaymentTransactionDto
                        {
                            PaymentId = displayId,
                            UserId = p.UserId,
                            UserName = owner?.Username ?? $"Member #{p.UserId}",
                            FullName = owner?.FullName ?? $"Member #{p.UserId}",
                            Email = owner?.Email ?? string.Empty,
                            PlanType = NormalizePlanType(p.PlanType),
                            Amount = p.Amount,
                            AdminShareAmount = adminShare,
                            ChefShareAmount = chefShare,
                            PaymentDate = p.PaymentDateUtc,
                            Status = p.Status
                        };
                    }).ToList();

                    return new LedgerSnapshot(
                        completedTransactions,
                        activeSubscribers,
                        monthlyActiveSubscribers,
                        yearlyActiveSubscribers,
                        expiredSubscribers,
                        totalMembers,
                        chefAccountName,
                        gatewayMode);
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Falling back to local Payments ledger while aggregating revenue stats.");
                }
            }

            var paymentRepo = _uow.Repository<Payment>();
            var payments = await paymentRepo.QueryReadOnly()
                .Include(p => p.User)
                .Where(p => p.Status == "COMPLETED" || p.Status == "SUCCESS")
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            completedTransactions = payments.Select(p =>
            {
                var (adminShare, chefShare) = AppConstants.RevenueSplit.ResolveSplit(
                    p.Amount, p.AdminShareAmount, p.ChefShareAmount);

                return new PaymentTransactionDto
                {
                    PaymentId = p.PaymentId,
                    UserId = p.UserId,
                    UserName = p.User != null ? p.User.Username : $"Member #{p.UserId}",
                    FullName = p.User != null ? p.User.FullName : $"Member #{p.UserId}",
                    Email = p.User != null ? p.User.Email : string.Empty,
                    PlanType = NormalizePlanType(p.PlanType),
                    Amount = p.Amount,
                    AdminShareAmount = adminShare,
                    ChefShareAmount = chefShare,
                    PaymentDate = p.PaymentDate,
                    Status = p.Status
                };
            }).ToList();

            return new LedgerSnapshot(
                completedTransactions,
                activeSubscribers,
                monthlyActiveSubscribers,
                yearlyActiveSubscribers,
                expiredSubscribers,
                totalMembers,
                chefAccountName,
                gatewayMode);
        }

        private static RevenueStatsDto BuildRevenueStatsDto(LedgerSnapshot snapshot)
        {
            var monthlyPayments = snapshot.CompletedTransactions.Where(p => p.PlanType == "MONTHLY").ToList();
            var yearlyPayments = snapshot.CompletedTransactions.Where(p => p.PlanType == "YEARLY").ToList();

            return new RevenueStatsDto
            {
                TotalRevenue = snapshot.CompletedTransactions.Sum(p => p.Amount),
                MonthlyRevenue = monthlyPayments.Sum(p => p.Amount),
                YearlyRevenue = yearlyPayments.Sum(p => p.Amount),
                AdminCommissionPercentage = AppConstants.RevenueSplit.AdminCommissionPercentage,
                ChefSharePercentage = AppConstants.RevenueSplit.ChefSharePercentage,
                AdminEarnings = snapshot.CompletedTransactions.Sum(p => p.AdminShareAmount),
                AdminMonthlyEarnings = monthlyPayments.Sum(p => p.AdminShareAmount),
                AdminYearlyEarnings = yearlyPayments.Sum(p => p.AdminShareAmount),
                ChefPayoutTotal = snapshot.CompletedTransactions.Sum(p => p.ChefShareAmount),
                ChefMonthlyPayout = monthlyPayments.Sum(p => p.ChefShareAmount),
                ChefYearlyPayout = yearlyPayments.Sum(p => p.ChefShareAmount),
                ChefAccountName = snapshot.ChefAccountName,
                TotalTransactions = snapshot.CompletedTransactions.Count,
                MonthlyTransactionsCount = monthlyPayments.Count,
                YearlyTransactionsCount = yearlyPayments.Count,
                ActiveSubscribersCount = snapshot.ActiveSubscribers,
                MonthlySubscribersCount = snapshot.MonthlyActiveSubscribers,
                YearlySubscribersCount = snapshot.YearlyActiveSubscribers,
                ExpiredSubscribersCount = snapshot.ExpiredSubscribers,
                TotalMembersCount = snapshot.TotalMembers,
                PaymentGatewayMode = snapshot.GatewayMode,
                RecentTransactions = snapshot.CompletedTransactions.Take(20).ToList()
            };
        }

        private static string NormalizePlanType(string? planType)
        {
            if (string.IsNullOrWhiteSpace(planType)) return "MONTHLY";
            var upper = planType.Trim().ToUpperInvariant();
            if (upper == "ANNUAL" || upper == "YEARLY") return "YEARLY";
            return "MONTHLY";
        }

        private static UserDto MapToDto(User user)
        {
            bool isActiveSubscription = user.Role == AppConstants.Roles.Admin ||
                user.Role == AppConstants.Roles.Chef ||
                (user.SubscriptionEnd.HasValue && user.SubscriptionEnd.Value > DateTime.UtcNow);

            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                Role = user.Role,
                SubscriptionPlan = user.SubscriptionPlan,
                SubscriptionAmount = user.SubscriptionAmount,
                SubscriptionStart = user.SubscriptionStart,
                SubscriptionEnd = user.SubscriptionEnd,
                IsSubscriptionActive = isActiveSubscription,
                CreatedAt = user.CreatedAt
            };
        }

        private static void ApplySubscription(User user, BillingSubscriptionDto subscription)
        {
            user.SubscriptionPlan = subscription.PlanType;
            user.SubscriptionAmount = subscription.Amount;
            user.SubscriptionStart = subscription.StartDate;
            user.SubscriptionEnd = subscription.EndDate;
        }
    }
}

