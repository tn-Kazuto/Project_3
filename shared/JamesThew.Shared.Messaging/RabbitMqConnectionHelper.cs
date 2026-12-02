using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace JamesThew.Shared.Messaging;

/// <summary>
/// Shared RabbitMQ connection settings helper.
/// </summary>
public static class RabbitMqConnectionHelper
{
    public static bool IsEnabled(IConfiguration configuration) =>
        configuration.GetValue("RabbitMQ:Enabled", true);

    public static ConnectionFactory CreateFactory(IConfiguration configuration) => new()
    {
        HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
        Port = configuration.GetValue("RabbitMQ:Port", 5672),
        UserName = configuration["RabbitMQ:UserName"] ?? string.Empty,
        Password = configuration["RabbitMQ:Password"] ?? string.Empty
    };
}
