using System.Security.Claims;
using System.Text;
using JamesThew.NotificationService.Data;
using JamesThew.NotificationService.Hubs;
using JamesThew.NotificationService.Messaging;
using JamesThew.NotificationService.Services;
using JamesThew.Shared.Contracts.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("NotificationConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:NotificationConnection is required.");
var jwtKey = JwtKeyValidator.GetRequiredKey(builder.Configuration["Jwt:Key"]);
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "JamesThewApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "JamesThewClient";

builder.Services.AddDbContext<NotificationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<LegacyNotificationImporter>();
builder.Services.AddScoped<NotificationApplicationService>();
builder.Services.AddScoped<NotificationEventProcessor>();
builder.Services.AddSingleton<IEmailDispatcher, EmailDispatcher>();
builder.Services.AddSingleton<IFirebaseMessagingTransport, FirebaseAdminMessagingTransport>();
builder.Services.AddSingleton<IFirebasePushDispatcher, FirebasePushDispatcher>();
builder.Services.AddSingleton<NotificationWorkerStatus>();
builder.Services.AddHostedService<RabbitMqNotificationWorker>();
builder.Services.AddHostedService<SubscriptionReminderWorker>();
builder.Services.AddHostedService<RecurringNotificationWorker>();
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments("/hub/notifications"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH(N'dbo.NotificationRecipients', N'Role') IS NULL
            BEGIN
                ALTER TABLE dbo.NotificationRecipients
                ADD Role nvarchar(20) NOT NULL CONSTRAINT DF_NotificationRecipients_Role DEFAULT N'MEMBER';
            END;
            IF OBJECT_ID(N'dbo.NotificationDeviceTokens', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.NotificationDeviceTokens (
                    DeviceTokenId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_NotificationDeviceTokens PRIMARY KEY,
                    UserId int NOT NULL,
                    Token nvarchar(512) NOT NULL,
                    Platform nvarchar(20) NOT NULL,
                    CreatedAtUtc datetime2 NOT NULL,
                    UpdatedAtUtc datetime2 NOT NULL
                );
                CREATE UNIQUE INDEX IX_NotificationDeviceTokens_Token ON dbo.NotificationDeviceTokens (Token);
                CREATE INDEX IX_NotificationDeviceTokens_UserId_Platform ON dbo.NotificationDeviceTokens (UserId, Platform);
            END;
            IF OBJECT_ID(N'dbo.NotificationSchedules', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.NotificationSchedules (
                    ScheduleId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_NotificationSchedules PRIMARY KEY,
                    Title nvarchar(150) NOT NULL,
                    Message nvarchar(1000) NOT NULL,
                    TargetUrl nvarchar(500) NULL,
                    Audience nvarchar(20) NOT NULL,
                    Frequency nvarchar(20) NOT NULL,
                    DayOfMonth int NULL,
                    HourLocal int NOT NULL,
                    MinuteLocal int NOT NULL,
                    TimeZoneOffsetMinutes int NOT NULL,
                    SendEmail bit NOT NULL,
                    IsEnabled bit NOT NULL,
                    LastTriggeredUtc datetime2 NULL,
                    CreatedAtUtc datetime2 NOT NULL,
                    UpdatedAtUtc datetime2 NOT NULL
                );
                CREATE INDEX IX_NotificationSchedules_IsEnabled_Frequency ON dbo.NotificationSchedules (IsEnabled, Frequency);
            END;
            """);
    }
    var importer = scope.ServiceProvider.GetRequiredService<LegacyNotificationImporter>();
    await importer.ImportAsync(CancellationToken.None);
    scope.ServiceProvider.GetRequiredService<NotificationWorkerStatus>().LegacyImportReady = true;
}

app.MapGet("/health", async (
    NotificationDbContext dbContext,
    NotificationWorkerStatus workerStatus,
    CancellationToken cancellationToken) =>
    workerStatus.IsReady && workerStatus.LegacyImportReady && await dbContext.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "healthy" })
        : Results.Problem("Notification service dependencies are unavailable.", statusCode: StatusCodes.Status503ServiceUnavailable)).AllowAnonymous();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificationsHub>("/hub/notifications");
app.MapHub<ContestLiveHub>("/hub/contests");

app.Run();
