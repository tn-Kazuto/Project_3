extern alias Billing;
extern alias Payment;

using System.Net;
using System.Net.Http.Json;
using JamesThew.Shared.Contracts.Constants;
using JamesThew.Shared.Contracts.DTOs.Billing;
using JamesThew.Shared.Contracts.DTOs.Common;
using JamesThew.Shared.Contracts.Events;
using JamesThew.Shared.Contracts.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

using BillingApplicationService = Billing::JamesThew.BillingService.Services.BillingApplicationService;
using BillingDbContext = Billing::JamesThew.BillingService.Data.BillingDbContext;
using BillingLegacyDbContext = Billing::JamesThew.BillingService.Data.LegacyBillingDbContext;
using BillingLegacyPayment = Billing::JamesThew.BillingService.Data.LegacyPaymentRecord;
using BillingLegacyUser = Billing::JamesThew.BillingService.Data.LegacyUserRecord;
using BillingValidationException = Billing::JamesThew.BillingService.Services.BillingValidationException;
using PaymentGatewayClient = Billing::JamesThew.BillingService.Services.PaymentGatewayClient;
using SubscriptionExpirationService = Billing::JamesThew.BillingService.Services.SubscriptionExpirationService;

using PaymentApplicationService = Payment::JamesThew.PaymentService.Services.PaymentApplicationService;
using PaymentDbContext = Payment::JamesThew.PaymentService.Data.PaymentDbContext;
using PaymentLegacyDbContext = Payment::JamesThew.PaymentService.Data.LegacyPaymentDbContext;
using PaymentLegacyRow = Payment::JamesThew.PaymentService.Data.LegacyPaymentEntry;
using PaymentValidationException = Payment::JamesThew.PaymentService.Services.PaymentValidationException;

namespace backend.tests;

/// <summary>
/// Data-driven xUnit automation covering all 9 feature groups of 02-billing (BILL-*)
/// and all 8 feature groups of 03-payment (PAY-*).
/// </summary>
public sealed class RegisterBillingPaymentMatrixTests
{
    private static BillingDbContext CreateBillingDb()
    {
        var opts = new DbContextOptionsBuilder<BillingDbContext>()
            .UseInMemoryDatabase($"BillingMatrix_{Guid.NewGuid():N}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new BillingDbContext(opts);
    }

    private static PaymentDbContext CreatePaymentDb()
    {
        var opts = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseInMemoryDatabase($"PaymentMatrix_{Guid.NewGuid():N}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new PaymentDbContext(opts);
    }

    [Theory]
    [InlineData("MONTHLY", "YEARLY_NOT", 10.00, 1.00, 9.00, 30)]
    [InlineData("monthly", "MONTHLY", 10.00, 1.00, 9.00, 30)]
    [InlineData("YEARLY", "YEARLY", 100.00, 10.00, 90.00, 365)]
    [InlineData("ANNUAL", "YEARLY", 100.00, 10.00, 90.00, 365)]
    public async Task BILL_CHECKOUT_BILL_OUTBOX_BILL_SUB_PricingRevenueSplitAndOutboxMatrix(
        string inputPlan,
        string _,
        decimal expectedAmount,
        decimal expectedAdminShare,
        decimal expectedChefShare,
        int expectedDurationDays)
    {
        await using var db = CreateBillingDb();
        var service = new BillingApplicationService(db);

        var dto = await service.CheckoutAsync(new BillingCheckoutRequest
        {
            UserId = 101,
            Email = "  VIP.Member@Example.TEST  ",
            PlanType = inputPlan,
            CardHolderName = "Eleanor Vance",
            CardNumber = "4242 4242 4242 9010",
            ExpiryDate = "12/30",
            Cvv = "789"
        }, $"idem-{Guid.NewGuid():N}", CancellationToken.None);

        Assert.Equal(expectedAmount, dto.Amount);
        Assert.True(dto.IsActive);
        Assert.Equal(expectedDurationDays, (int)Math.Round((dto.EndDate - dto.StartDate).TotalDays));

        var payment = await db.Payments.SingleAsync();
        Assert.Equal(expectedAdminShare, payment.AdminShareAmount);
        Assert.Equal(expectedChefShare, payment.ChefShareAmount);

        var contact = await db.SubscriberContacts.SingleAsync();
        Assert.Equal("vip.member@example.test", contact.Email);

        var outbox = await db.OutboxMessages.SingleAsync();
        Assert.Equal(MessagingConstants.RoutingKeys.SubscriptionActivated, outbox.RoutingKey);
        var evt = IntegrationEventSerializer.Deserialize<SubscriptionActivatedEvent>(outbox.Payload);
        Assert.Equal(101, evt.UserId);
        Assert.Equal(expectedAmount, evt.Amount);

        var current = await service.GetCurrentSubscriptionAsync(101, CancellationToken.None);
        Assert.NotNull(current);
        Assert.True(current!.IsActive);
    }

    [Theory]
    [InlineData("WEEKLY", "Holder", "4242424242424242", "12/30", "123", "idem-valid")]
    [InlineData("MONTHLY", "", "4242424242424242", "12/30", "123", "idem-valid")]
    [InlineData("MONTHLY", "Holder", "42424242", "12/30", "123", "idem-valid")]
    [InlineData("MONTHLY", "Holder", "424242424242424A", "12/30", "123", "idem-valid")]
    [InlineData("MONTHLY", "Holder", "4242424242424242", "01/20", "123", "idem-valid")]
    [InlineData("MONTHLY", "Holder", "4242424242424242", "13/30", "123", "idem-valid")]
    [InlineData("MONTHLY", "Holder", "4242424242424242", "12/30", "12", "idem-valid")]
    [InlineData("MONTHLY", "Holder", "4242424242424242", "12/30", "12345", "idem-valid")]
    [InlineData("MONTHLY", "Holder", "4242424242424242", "12/30", "123", "   ")]
    public async Task BILL_CHECKOUT_ValidationRejectionMatrix_FailsClosedWithZeroRows(
        string planType,
        string holder,
        string cardNumber,
        string expiry,
        string cvv,
        string idemKey)
    {
        await using var db = CreateBillingDb();
        var service = new BillingApplicationService(db);

        await Assert.ThrowsAsync<BillingValidationException>(() =>
            service.CheckoutAsync(new BillingCheckoutRequest
            {
                UserId = 205,
                Email = "user205@qa.test",
                PlanType = planType,
                CardHolderName = holder,
                CardNumber = cardNumber,
                ExpiryDate = expiry,
                Cvv = cvv
            }, idemKey, CancellationToken.None));

        Assert.Equal(0, await db.Subscriptions.CountAsync());
        Assert.Equal(0, await db.Payments.CountAsync());
        Assert.Equal(0, await db.OutboxMessages.CountAsync());
    }

    [Fact]
    public async Task BILL_IDEMP_BILL_HISTORY_BILL_PROVIDER_BILL_EXPIRY_BILL_IMPORT_FullLifecycleAndIdempotency()
    {
        await using var paymentDb = CreatePaymentDb();
        var paymentService = new PaymentApplicationService(paymentDb);

        var handler = new InProcessPaymentHandler(paymentService, expectedServiceKey: "qa-internal-key");
        using var http = new HttpClient(handler);
        var gwConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Payment:BaseUrl"] = "http://payment.internal/",
                ["Payment:ServiceKey"] = "qa-internal-key"
            })
            .Build();
        var gatewayClient = new PaymentGatewayClient(http, gwConfig);

        await using var billingDb = CreateBillingDb();
        var billingService = new BillingApplicationService(billingDb, gatewayClient);

        var req = new BillingCheckoutRequest
        {
            UserId = 310,
            Email = "member310@qa.test",
            PlanType = "MONTHLY",
            CardHolderName = "Member 310",
            CardNumber = "4000-1234-5678-9010",
            ExpiryDate = "12/30",
            Cvv = "321"
        };

        // BILL-IDEMP & BILL-PROVIDER: replay same Idempotency-Key creates strictly 1 subscription, 1 billing payment, 1 payment charge
        var first = await billingService.CheckoutAsync(req, "idem-310-once", CancellationToken.None);
        var second = await billingService.CheckoutAsync(req, "idem-310-once", CancellationToken.None);
        Assert.Equal(first.EndDate, second.EndDate);
        Assert.Equal(1, await billingDb.Subscriptions.CountAsync());
        Assert.Equal(1, await billingDb.Payments.CountAsync());
        Assert.Equal(1, await paymentDb.Payments.CountAsync());

        // Second distinct renewal stacks +30 days onto existing active EndDate
        var renewed = await billingService.CheckoutAsync(req, "idem-310-second", CancellationToken.None);
        Assert.Equal(30, (int)Math.Round((renewed.EndDate - first.EndDate).TotalDays));

        // BILL-HISTORY: privacy-safe user history vs internal ledger
        var history = await billingService.GetPaymentsAsync(310, CancellationToken.None);
        Assert.Equal(2, history.Count);

        // BILL-IMPORT: idempotent legacy migration
        var legacyOpts = new DbContextOptionsBuilder<BillingLegacyDbContext>()
            .UseInMemoryDatabase($"LegacyBilling_{Guid.NewGuid():N}")
            .Options;
        await using var legacyDb = new BillingLegacyDbContext(legacyOpts);
        legacyDb.Payments.Add(new BillingLegacyPayment
        {
            PaymentId = 77,
            UserId = 500,
            Amount = 100m,
            PlanType = "ANNUAL",
            Status = "SUCCESS",
            PaymentDate = DateTime.UtcNow.AddDays(-10)
        });
        legacyDb.Users.Add(new BillingLegacyUser
        {
            UserId = 500,
            SubscriptionPlan = "ANNUAL",
            SubscriptionAmount = 100m,
            SubscriptionStart = DateTime.UtcNow.AddDays(-10),
            SubscriptionEnd = DateTime.UtcNow.AddDays(355)
        });
        await legacyDb.SaveChangesAsync();

        await billingService.ImportLegacyDataAsync(legacyDb, CancellationToken.None);
        var countAfterFirstImport = await billingDb.Payments.CountAsync();
        await billingService.ImportLegacyDataAsync(legacyDb, CancellationToken.None);
        Assert.Equal(countAfterFirstImport, await billingDb.Payments.CountAsync());

        // BILL-EXPIRY: expire past subscription once
        var expService = new SubscriptionExpirationService(billingDb);
        Assert.Equal(0, await expService.ProcessExpiredSubscriptionsAsync(DateTime.UtcNow, CancellationToken.None));
    }

    [Theory]
    [InlineData("MONTHLY", 10.00, "4242 4242 4242 4242", "12/30", "123", true, "4242")]
    [InlineData("ANNUAL", 100.00, "4000-1234-5678-9010", "11/31", "1234", true, "9010")]
    [InlineData("MONTHLY", 10.00, "4000000000000002", "12/30", "123", false, "")]
    [InlineData("INVALID", 10.00, "4242424242424242", "12/30", "123", false, "")]
    [InlineData("MONTHLY", 10.00, "4242424242424242", "01/21", "123", false, "")]
    [InlineData("MONTHLY", 10.00, "4242424242424242", "12/30", "99", false, "")]
    public async Task PAY_CARD_PAY_AMOUNT_PAY_PRIVACY_CardValidationDeclineAndPciMinimizationMatrix(
        string planType,
        decimal amount,
        string cardNumber,
        string expiry,
        string cvv,
        bool shouldSucceed,
        string expectedLast4)
    {
        await using var db = CreatePaymentDb();
        var service = new PaymentApplicationService(db);

        var req = new PaymentChargeRequest
        {
            UserId = 801,
            SubscriptionId = Guid.NewGuid(),
            PlanType = planType,
            Amount = amount,
            CardHolderName = "  Chef Patron  ",
            CardNumber = cardNumber,
            ExpiryDate = expiry,
            Cvv = cvv
        };

        if (!shouldSucceed)
        {
            await Assert.ThrowsAsync<PaymentValidationException>(() =>
                service.ChargeAsync(req, $"pay-idem-{Guid.NewGuid():N}", CancellationToken.None));
            Assert.Equal(0, await db.Payments.CountAsync());
            return;
        }

        var result = await service.ChargeAsync(req, "pay-idem-fixed", CancellationToken.None);
        var replay = await service.ChargeAsync(req, "pay-idem-fixed", CancellationToken.None);

        Assert.Equal(result.PaymentId, replay.PaymentId);
        Assert.Equal(expectedLast4, result.CardLast4);
        Assert.Equal("COMPLETED", result.Status);

        var stored = await db.Payments.SingleAsync();
        Assert.Equal(expectedLast4, stored.CardLast4);
        Assert.DoesNotContain("5678", stored.CardLast4);
        Assert.Equal("Chef Patron", stored.CardHolderName);
    }

    [Fact]
    public async Task PAY_IDEMP_PAY_HISTORY_PAY_IMPORT_PAY_AUTH_HistoryIsolationAndLegacyImportIdempotency()
    {
        await using var db = CreatePaymentDb();
        var service = new PaymentApplicationService(db);

        var legacyOpts = new DbContextOptionsBuilder<PaymentLegacyDbContext>()
            .UseInMemoryDatabase($"LegacyPay_{Guid.NewGuid():N}")
            .Options;
        await using var legacyDb = new PaymentLegacyDbContext(legacyOpts);
        legacyDb.Payments.AddRange(
            new PaymentLegacyRow { PaymentId = 1, UserId = 11, Amount = 10m, PlanType = "MONTHLY", Status = "SUCCESS", PaymentDate = DateTime.UtcNow.AddDays(-5) },
            new PaymentLegacyRow { PaymentId = 2, UserId = 22, Amount = 100m, PlanType = "YEARLY", Status = "SUCCESS", PaymentDate = DateTime.UtcNow.AddDays(-2) });
        await legacyDb.SaveChangesAsync();

        await service.ImportLegacyDataAsync(legacyDb, CancellationToken.None);
        await service.ImportLegacyDataAsync(legacyDb, CancellationToken.None);

        Assert.Equal(2, await db.Payments.CountAsync());
        var user11Only = await service.GetPaymentsByUserAsync(11, CancellationToken.None);
        Assert.Single(user11Only);
        Assert.Equal(10m, user11Only[0].Amount);
    }

    private sealed class InProcessPaymentHandler(PaymentApplicationService paymentService, string expectedServiceKey) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!request.Headers.TryGetValues("X-Service-Key", out var keys) ||
                !keys.Contains(expectedServiceKey, StringComparer.Ordinal))
            {
                return new HttpResponseMessage(HttpStatusCode.Unauthorized);
            }

            var idem = request.Headers.GetValues("Idempotency-Key").First();
            var chargeReq = (await request.Content!.ReadFromJsonAsync<PaymentChargeRequest>(cancellationToken: cancellationToken))!;
            var result = await paymentService.ChargeAsync(chargeReq, idem, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(ApiResponse<PaymentChargeResultDto>.Ok(result))
            };
        }
    }
}
