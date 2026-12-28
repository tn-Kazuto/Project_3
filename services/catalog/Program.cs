using System.Text;
using JamesThew.CatalogService.Data;
using JamesThew.CatalogService.Messaging;
using JamesThew.CatalogService.Services;
using JamesThew.Shared.Contracts.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var catalogConnection = builder.Configuration.GetConnectionString("CatalogConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:CatalogConnection is required.");
var jwtKey = JwtKeyValidator.GetRequiredKey(builder.Configuration["Jwt:Key"]);
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "JamesThewApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "JamesThewClient";

builder.Services.AddDbContext<CatalogDbContext>(options => options.UseSqlServer(catalogConnection));
builder.Services.AddHttpClient<BillingEntitlementClient>((services, client) =>
{
    var baseUrl = services.GetRequiredService<IConfiguration>()
        .GetValue<string>("Billing:BaseUrl") ?? "http://localhost:5002";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/", UriKind.Absolute);
    client.Timeout = TimeSpan.FromSeconds(3);
}).ConfigurePrimaryHttpMessageHandler(JamesThew.Shared.Contracts.Helpers.LoopbackSafeSocketsHttpHandler.Create);
builder.Services.AddSingleton<RedisCatalogCache>();
builder.Services.AddSingleton<CatalogEventPublisher>();
builder.Services.AddScoped<CatalogEntitlementService>();
builder.Services.AddScoped<CatalogEventProcessor>();
builder.Services.AddScoped<RecipeCatalogService>();
builder.Services.AddScoped<TipCatalogService>();
builder.Services.AddScoped<CatalogLookupService>();
builder.Services.AddScoped<CatalogLegacyImporter>();
builder.Services.AddHostedService<CatalogOutboxPublisher>();
builder.Services.AddHostedService<CatalogSyncConsumerWorker>();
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
    var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'dbo.CatalogOutboxMessages', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CatalogOutboxMessages (
                    OutboxMessageId uniqueidentifier NOT NULL PRIMARY KEY,
                    RoutingKey nvarchar(150) NOT NULL,
                    Payload nvarchar(max) NOT NULL,
                    CreatedAtUtc datetime2 NOT NULL,
                    PublishedAtUtc datetime2 NULL,
                    AttemptCount int NOT NULL DEFAULT 0,
                    LastError nvarchar(1000) NULL
                );
                CREATE INDEX IX_CatalogOutboxMessages_PublishedAtUtc_CreatedAtUtc
                    ON dbo.CatalogOutboxMessages (PublishedAtUtc, CreatedAtUtc);
            END;
            IF OBJECT_ID(N'dbo.CatalogProcessedEvents', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CatalogProcessedEvents (
                    EventId nvarchar(200) NOT NULL PRIMARY KEY,
                    RoutingKey nvarchar(150) NOT NULL,
                    ProcessedAtUtc datetime2 NOT NULL
                );
            END;
            IF OBJECT_ID(N'dbo.UserEntitlementProjections', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.UserEntitlementProjections (
                    UserId int NOT NULL PRIMARY KEY,
                    PlanType nvarchar(20) NOT NULL,
                    IsActive bit NOT NULL,
                    EndDateUtc datetime2 NOT NULL,
                    UpdatedAtUtc datetime2 NOT NULL
                );
            END;
            IF COL_LENGTH(N'dbo.Recipes', N'ViewCount') IS NULL
            BEGIN
                ALTER TABLE dbo.Recipes ADD ViewCount int NOT NULL CONSTRAINT DF_Recipes_ViewCount DEFAULT 0;
            END;
            IF COL_LENGTH(N'dbo.Tips', N'ViewCount') IS NULL
            BEGIN
                ALTER TABLE dbo.Tips ADD ViewCount int NOT NULL CONSTRAINT DF_Tips_ViewCount DEFAULT 0;
            END;
            """);
    }
    await scope.ServiceProvider.GetRequiredService<CatalogLegacyImporter>()
        .ImportAsync(CancellationToken.None);
}

app.MapGet("/health", async (CatalogDbContext dbContext, CancellationToken cancellationToken) =>
    await dbContext.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "healthy" })
        : Results.Problem("Catalog database is unavailable.", statusCode: StatusCodes.Status503ServiceUnavailable)).AllowAnonymous();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
