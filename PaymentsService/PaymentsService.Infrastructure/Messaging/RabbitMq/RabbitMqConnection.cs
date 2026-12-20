using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace PaymentsService.Infrastructure.Messaging.RabbitMq;

public sealed class RabbitMqConnection : IAsyncDisposable
{
    private readonly ConnectionFactory _connectionFactory;
    private IConnection? _connection;

    public RabbitMqConnection(IOptions<RabbitMqOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var settings = options.Value;

        _connectionFactory = new ConnectionFactory
        {
            HostName = settings.HostName,
            Port = settings.Port,
            UserName = settings.UserName,
            Password = settings.Password,
            VirtualHost = settings.VirtualHost
        };
    }

    public async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken = default)
    {
        if (_connection is { IsOpen: true })
            return _connection;

        _connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);

        return _connection;
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
