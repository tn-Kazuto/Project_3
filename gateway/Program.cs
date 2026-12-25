using System.Net;
using System.Net.Sockets;
using System.Threading.RateLimiting;
using JamesThew.Gateway.Middlewares;
using Microsoft.AspNetCore.HttpOverrides;

var safeLoopbackPortCursor = 37000;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 60 * 1024 * 1024;
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();
if (allowedOrigins.Length == 0 || allowedOrigins.Any(string.IsNullOrWhiteSpace))
{
    throw new InvalidOperationException("Cors:AllowedOrigins must contain at least one frontend origin.");
}

// 1. Reverse Proxy (YARP) with Windows Hyper-V ephemeral port retry on loopback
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

// 2. CORS Policy for allowed frontend origins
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

// 3. Built-in Rate Limiting (protects auth endpoints from brute force and API from bursts)
var rateLimitEnabled = builder.Configuration.GetValue("RateLimiting:Enabled", !builder.Environment.IsEnvironment("Testing"));
var authPermitLimit = Math.Max(1, builder.Configuration.GetValue("RateLimiting:AuthPermitLimit", 20));
var globalPermitLimit = Math.Max(1, builder.Configuration.GetValue("RateLimiting:GlobalPermitLimit", 240));
if (rateLimitEnabled)
{
    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.OnRejected = async (context, cancellationToken) =>
        {
            context.HttpContext.Response.ContentType = "application/json";
            await context.HttpContext.Response.WriteAsync(
                "{\"success\":false,\"message\":\"Too many requests. Please slow down and try again shortly.\"}",
                cancellationToken);
        };

        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        {
            var path = httpContext.Request.Path.Value ?? string.Empty;
            if (path.Equals("/health", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/hub/", StringComparison.OrdinalIgnoreCase))
            {
                return RateLimitPartition.GetNoLimiter("bypass");
            }

            var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var isAuthEndpoint =
                path.Equals("/api/auth/login", StringComparison.OrdinalIgnoreCase) ||
                path.Equals("/api/auth/register", StringComparison.OrdinalIgnoreCase);

            if (isAuthEndpoint)
            {
                return RateLimitPartition.GetFixedWindowLimiter(
                    $"auth:{clientIp}",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = authPermitLimit,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            }

            return RateLimitPartition.GetFixedWindowLimiter(
                $"api:{clientIp}",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = globalPermitLimit,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 20,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    AutoReplenishment = true
                });
        });
    });
}

// 4. Forwarded headers so client IP and HTTPS scheme are preserved behind reverse proxies
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// 5. Health Checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// 6. Security Middleware Pipeline
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers.TryAdd("X-Content-Type-Options", "nosniff");
    headers.TryAdd("X-Frame-Options", "SAMEORIGIN");
    headers.TryAdd("Referrer-Policy", "strict-origin-when-cross-origin");
    headers.TryAdd("Permissions-Policy", "camera=(), microphone=(), geolocation=(), payment=()");
    headers.Remove("X-Powered-By");
    await next();
});

app.UseCors("GatewayCorsPolicy");
if (rateLimitEnabled)
{
    app.UseRateLimiter();
}

// Health check endpoint for Docker / Azure probes
app.MapHealthChecks("/health");

// Gateway Identity Propagation Middleware (Forward Claims to Microservices)
app.UseMiddleware<GatewayTokenPropagationMiddleware>();

// Reverse Proxy Endpoints
app.MapReverseProxy();

app.Run();
