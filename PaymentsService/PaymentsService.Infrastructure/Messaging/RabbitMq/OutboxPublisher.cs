using Microsoft.EntityFrameworkCore;
using PaymentsService.Infrastructure.Persistence;
using PaymentsService.Models;
using RabbitMQ.Client;

namespace PaymentsService.Infrastructure.Messaging.RabbitMq;

public sealed class OutboxPublisher
{
    private const int BatchSize = 50;

    private readonly PaymentsDbContext _dbContext;
    private readonly RabbitMqOptions _options;

    public OutboxPublisher(PaymentsDbContext dbContext, Microsoft.Extensions.Options.IOptions<RabbitMqOptions> options)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(options);

        _dbContext = dbContext;
        _options = options.Value;
    }

    public async Task PublishPendingAsync(IChannel channel, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(channel);

        var messages = await _dbContext.OutboxMessages
            .Where(message => message.PublishedAt == null)
            .OrderBy(message => message.CreatedAt)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            if (message.Type != nameof(PaymentProcessedEvent))
                throw new InvalidOperationException($"Unsupported outbox message type: {message.Type}");

            var body = System.Text.Encoding.UTF8.GetBytes(message.Payload);

            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json",
                MessageId = message.Id.ToString()
            };

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: _options.PaymentProcessedQueue,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken
            );

            message.MarkAsPublished();
        }

        if (messages.Count > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
