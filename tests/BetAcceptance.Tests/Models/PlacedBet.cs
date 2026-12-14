using System.Text.Json.Serialization;

namespace BetAcceptance.Tests.Models;

public sealed record PlacedBet
{
    [JsonPropertyName("betId")]
    public required Guid BetId { get; init; }

    [JsonPropertyName("userId")]
    public required string UserId { get; init; }

    [JsonPropertyName("stake")]
    public required decimal Stake { get; init; }

    [JsonPropertyName("odds")]
    public required decimal Odds { get; init; }

    [JsonPropertyName("placedAt")]
    public required DateTimeOffset PlacedAt { get; init; }
}