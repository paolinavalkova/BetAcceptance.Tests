using BetAcceptance.Tests.Models;
using Confluent.Kafka;

namespace BetAcceptance.Tests.Support;

public sealed class BetTestContext
{
    public string UserId { get; set; } = null!;

    public string CorrelationId { get; } = Guid.NewGuid().ToString();

    public PlacedBet PlacedBet { get; set; } = null!;

    public AcceptedBet AcceptedBet { get; set; } = null!;

    public IReadOnlyList<ConsumeResult<string, string>> OutputMessages { get; set; } = Array.Empty<ConsumeResult<string, string>>();

    public long DatabaseRecordCount { get; set; }

    public bool DatabaseDeadlineExceeded { get; set; }

    public RejectedBet RejectedBet { get; set; } = null!;
}