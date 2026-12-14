using System.Text.Json.Serialization;

namespace BetAcceptance.Tests.Models;

public sealed record RejectedBet
{
    [JsonPropertyName("betId")]
    public required Guid BetId { get; init; }

    [JsonPropertyName("userId")]
    public required string UserId { get; init; }

    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    [JsonPropertyName("rejectedAt")]
    public required DateTimeOffset RejectedAt { get; init; }
}