namespace PaymentsService.Models;

public sealed class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; }
    public string Payload { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }

    private OutboxMessage(Guid id, string type, string payload, DateTimeOffset createdAt)
    {
        Id = id;
        Type = type;
        Payload = payload;
        CreatedAt = createdAt;
    }

    public static OutboxMessage Create(string type, string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);

        return new OutboxMessage(Guid.NewGuid(), type, payload, DateTimeOffset.UtcNow);
    }

    public void MarkAsPublished()
    {
        if (PublishedAt is not null)
            return;

        PublishedAt = DateTimeOffset.UtcNow;
    }
}
