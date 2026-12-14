using System.Text.Json;
using BetAcceptance.Tests.Support;
using Shouldly;

namespace BetAcceptance.Tests.Helpers;

public static class KafkaMessageAssertions
{
    public static T GetSingleOutputMessage<T>(
        this BetTestContext context,
        string expectedTopic)
        where T : class
    {
        var messages = context.OutputMessages;
        var betId = context.PlacedBet.BetId;

        messages.Count.ShouldBe(
            1,
            $"Expected exactly one output message for bet {betId}. " +
            $"Received topics: {string.Join(", ", messages.Select(m => m.Topic))}");

        var result = messages.Single();

        result.Topic.ShouldBe(
            expectedTopic,
            $"Unexpected output topic for bet {betId}.");

        var payload = JsonSerializer.Deserialize<T>(
            result.Message.Value);

        payload.ShouldNotBeNull(
            $"Unable to deserialize message from {expectedTopic} " +
            $"for bet {betId}.");

        return payload;
    }
}