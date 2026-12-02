using System.Text;
using JamesThew.MediaService.Data;
using JamesThew.MediaService.Messaging;
using JamesThew.MediaService.Services;
using JamesThew.Shared.Contracts.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MediaConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:MediaConnection is required.");
var jwtKey = JwtKeyValidator.GetRequiredKey(builder.Configuration["Jwt:Key"]);
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "JamesThewApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "JamesThewClient";

builder.Services.AddDbContext<MediaDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddSingleton<CloudinaryUploadProvider>();
builder.Services.AddHostedService<MediaOutboxPublisher>();
builder.Services.AddControllers();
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
    });
builder.Services.AddAuthorization();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MediaDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'dbo.MediaOutboxMessages', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.MediaOutboxMessages (
                    OutboxMessageId uniqueidentifier NOT NULL PRIMARY KEY,
                    RoutingKey nvarchar(150) NOT NULL,
                    Payload nvarchar(max) NOT NULL,
                    CreatedAtUtc datetime2 NOT NULL,
                    PublishedAtUtc datetime2 NULL,
                    AttemptCount int NOT NULL DEFAULT 0,
                    LastError nvarchar(1000) NULL
                );
                CREATE INDEX IX_MediaOutboxMessages_PublishedAtUtc_CreatedAtUtc
                    ON dbo.MediaOutboxMessages (PublishedAtUtc, CreatedAtUtc);
            END;
            """);
    }
}

app.MapGet("/health", async (MediaDbContext dbContext, CancellationToken cancellationToken) =>
    await dbContext.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "healthy" })
        : Results.Problem("Media database is unavailable.", statusCode: StatusCodes.Status503ServiceUnavailable));
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
