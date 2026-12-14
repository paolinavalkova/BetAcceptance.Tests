using System.Text.Json.Serialization;

namespace BetAcceptance.Tests.Models;

public sealed record AcceptedBet
{
    [JsonPropertyName("betId")]
    public required Guid BetId { get; init; }

    [JsonPropertyName("userId")]
    public required string UserId { get; init; }

    [JsonPropertyName("stake")]
    public required decimal Stake { get; init; }

    [JsonPropertyName("odds")]
    public required decimal Odds { get; init; }

    [JsonPropertyName("potentialPayout")]
    public required decimal PotentialPayout { get; init; }

    [JsonPropertyName("acceptedAt")]
    public required DateTimeOffset AcceptedAt { get; init; }
}