namespace PaymentsService.Models;

public sealed class InboxMessage
{
    public Guid EventId { get; private set; }
    public DateTimeOffset ProcessedAt { get; private set; }

    private InboxMessage(Guid eventId, DateTimeOffset processedAt)
    {
        EventId = eventId;
        ProcessedAt = processedAt;
    }

    public static InboxMessage Create(Guid eventId)
    {
        if (eventId == Guid.Empty)
            throw new ArgumentException("Event ID cannot be empty.", nameof(eventId));

        return new InboxMessage(eventId, DateTimeOffset.UtcNow);
    }
}
