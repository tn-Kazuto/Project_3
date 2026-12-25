using System.Net;
using System.Net.Sockets;
using System.Threading.RateLimiting;
using JamesThew.Gateway.Middlewares;
using Microsoft.AspNetCore.RateLimiting;

var safeLoopbackPortCursor = 37000;
var builder = WebApplication.CreateBuilder(args);
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();
if (allowedOrigins.Length == 0 || allowedOrigins.Any(string.IsNullOrWhiteSpace))
{
    throw new InvalidOperationException("Cors:AllowedOrigins must contain at least one frontend origin.");
}

// 1. Thêm cấu hình YARP Reverse Proxy từ appsettings.json (kèm retry cổng ephemeral Windows Hyper-V 10013)
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .ConfigureHttpClient((_, handler) =>
    {
        handler.ConnectCallback = async (context, cancellationToken) =>
        {
            var isLoopback = context.DnsEndPoint.Host is "localhost" or "127.0.0.1";
            for (var attempt = 0; ; attempt++)
            {
                var socket = isLoopback
                    ? new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true }
                    : new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                try
                {
                    if (attempt > 0 && isLoopback)
                    {
                        var localPort = 37000 + (Interlocked.Increment(ref safeLoopbackPortCursor) % 6000);
                        socket.Bind(new IPEndPoint(IPAddress.Loopback, localPort));
                    }

                    var targetHost = isLoopback ? IPAddress.Loopback.ToString() : context.DnsEndPoint.Host;
                    await socket.ConnectAsync(targetHost, context.DnsEndPoint.Port, cancellationToken);
                    return new NetworkStream(socket, ownsSocket: true);
                }
                catch (SocketException ex) when (
                    (ex.SocketErrorCode == SocketError.AccessDenied || ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
                    && attempt < 64)
                {
                    socket.Dispose();
                }
                catch
                {
                    socket.Dispose();
                    throw;
                }
            }
        };
    });

// 2. Cấu hình CORS cho phép React SPA kết nối
builder.Services.AddCors(options =>
{
    options.AddPolicy("GatewayCorsPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// 3. Health Checks & Rate Limiting
builder.Services.AddHealthChecks();

var rateLimitEnabled = builder.Configuration.GetValue("RateLimiting:Enabled", !builder.Environment.IsEnvironment("Testing"));
var authPermitLimit = Math.Max(1, builder.Configuration.GetValue("RateLimiting:AuthPermitLimit", 20));
var globalPermitLimit = Math.Max(1, builder.Configuration.GetValue("RateLimiting:GlobalPermitLimit", 300));
if (rateLimitEnabled)
{
    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        {
            if (httpContext.Request.Path.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase))
            {
                return RateLimitPartition.GetNoLimiter("health");
            }

            var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var isAuthSensitive =
                httpContext.Request.Path.StartsWithSegments("/api/auth/login", StringComparison.OrdinalIgnoreCase) ||
                httpContext.Request.Path.StartsWithSegments("/api/auth/register", StringComparison.OrdinalIgnoreCase);

            var partitionKey = isAuthSensitive ? $"auth:{clientIp}" : $"global:{clientIp}";
            var permitLimit = isAuthSensitive ? authPermitLimit : globalPermitLimit;

            return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromSeconds(60),
                QueueLimit = 0,
                AutoReplenishment = true
            });
        });
    });
}

var app = builder.Build();

// 4. Pipeline Middleware
app.UseCors("GatewayCorsPolicy");

if (rateLimitEnabled)
{
    app.UseRateLimiter();
}

// Health check endpoint cho Docker / Kubernetes
app.MapHealthChecks("/health");

// Gateway Identity Propagation Middleware (Forward Claims sang Microservices)
app.UseMiddleware<GatewayTokenPropagationMiddleware>();

// Reverse Proxy Endpoints
app.MapReverseProxy();

app.Run();

