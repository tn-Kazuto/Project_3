using System.Net;
using System.Net.Sockets;

namespace JamesThew.Shared.Contracts.Helpers;

/// <summary>
/// Provides a resilient SocketsHttpHandler that automatically binds a clean non-excluded
/// loopback ephemeral port if Windows Hyper-V NAT throws SocketError.AccessDenied (WSAEACCES 10013).
/// </summary>
public static class LoopbackSafeSocketsHttpHandler
{
    private static int safePortCursor = 34000;

    public static SocketsHttpHandler Create() => new()
    {
        ConnectCallback = ConnectAsync
    };

    public static async ValueTask<Stream> ConnectAsync(
        SocketsHttpConnectionContext context,
        CancellationToken cancellationToken)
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
                    var localPort = 34000 + (Math.Abs(Interlocked.Increment(ref safePortCursor)) % 8000);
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
    }
}
