using System.Text;
using JamesThew.BillingService.Data;
using JamesThew.BillingService.Messaging;
using JamesThew.BillingService.Services;
using JamesThew.Shared.Contracts.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var billingConnection = builder.Configuration.GetConnectionString("BillingConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:BillingConnection is required.");
var legacyConnection = builder.Configuration.GetConnectionString("LegacyConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:LegacyConnection is required for initial billing data import.");
var jwtKey = JwtKeyValidator.GetRequiredKey(builder.Configuration["Jwt:Key"]);
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "JamesThewApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "JamesThewClient";

builder.Services.AddDbContext<BillingDbContext>(options => options.UseSqlServer(billingConnection));
builder.Services.AddDbContext<LegacyBillingDbContext>(options => options.UseSqlServer(legacyConnection));
builder.Services.AddHttpClient<PaymentGatewayClient>()
    .ConfigurePrimaryHttpMessageHandler(JamesThew.Shared.Contracts.Helpers.LoopbackSafeSocketsHttpHandler.Create);
builder.Services.AddScoped<BillingApplicationService>();
builder.Services.AddScoped<SubscriptionExpirationService>();
builder.Services.AddHostedService<BillingOutboxPublisher>();
builder.Services.AddHostedService<SubscriptionExpirationWorker>();
builder.Services.AddControllers();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    });
builder.Services.AddAuthorization();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var billingDb = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
    await billingDb.Database.EnsureCreatedAsync();
    if (billingDb.Database.IsRelational())
    {
        await billingDb.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'dbo.BillingExpirationMarkers', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.BillingExpirationMarkers (
                    SubscriptionId uniqueidentifier NOT NULL PRIMARY KEY,
                    UserId int NOT NULL,
                    ExpiredAtUtc datetime2 NOT NULL,
                    ProcessedAtUtc datetime2 NOT NULL
                );
                CREATE INDEX IX_BillingExpirationMarkers_UserId ON dbo.BillingExpirationMarkers (UserId);
            END;
            IF OBJECT_ID(N'dbo.BillingSubscriberContacts', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.BillingSubscriberContacts (
                    UserId int NOT NULL PRIMARY KEY,
                    Email nvarchar(150) NOT NULL,
                    UpdatedAtUtc datetime2 NOT NULL
                );
            END;
            IF COL_LENGTH(N'dbo.Payments', N'AdminShareAmount') IS NULL
                ALTER TABLE dbo.Payments ADD AdminShareAmount decimal(10,2) NULL;
            IF COL_LENGTH(N'dbo.Payments', N'ChefShareAmount') IS NULL
                ALTER TABLE dbo.Payments ADD ChefShareAmount decimal(10,2) NULL;
            EXEC(N'
                UPDATE dbo.Payments
                SET AdminShareAmount = ROUND(Amount * 0.10, 2),
                    ChefShareAmount = Amount - ROUND(Amount * 0.10, 2)
                WHERE AdminShareAmount IS NULL OR ChefShareAmount IS NULL;
            ');
            """);
    }
    var legacyDb = scope.ServiceProvider.GetRequiredService<LegacyBillingDbContext>();
    await scope.ServiceProvider.GetRequiredService<BillingApplicationService>()
        .ImportLegacyDataAsync(legacyDb, CancellationToken.None);
}

app.MapGet("/health", async (BillingDbContext dbContext, CancellationToken cancellationToken) =>
    await dbContext.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "healthy" })
        : Results.Problem("Billing database is unavailable.", statusCode: StatusCodes.Status503ServiceUnavailable));
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
