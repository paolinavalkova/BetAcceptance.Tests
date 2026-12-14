using BetAcceptance.Tests.Support;
using Confluent.Kafka;
using NUnit.Framework;
using System.Text;
using System.Text.Json;

namespace BetAcceptance.Tests.Helpers;

public sealed class KafkaConsumer : IDisposable
{
    private readonly IConsumer<string, string> _consumer;

    public KafkaConsumer()
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = TestConfiguration.BootstrapServers,
            GroupId = $"bet-acceptance-tests-{Guid.NewGuid():N}",
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            AllowAutoCreateTopics = false,
            FetchWaitMaxMs = 50
        };

        _consumer = new ConsumerBuilder<string, string>(config)
            .Build();
    }

    public void Initialize(params string[] topics)
    {
        var offsets = new List<TopicPartitionOffset>();

        foreach (var topic in topics)
        {
            for (var partition = 0;
                 partition < TestConfiguration.PartitionCount;
                 partition++)
            {
                var topicPartition = new TopicPartition(
                    topic,
                    new Partition(partition));

                var watermark = _consumer.QueryWatermarkOffsets(
                    topicPartition,
                    TimeSpan.FromSeconds(10));

                offsets.Add(new TopicPartitionOffset(
                    topicPartition,
                    watermark.High));
            }
        }

        _consumer.Assign(offsets);
    }

    public IReadOnlyList<ConsumeResult<string, string>>
        CollectBetMessages(
            Guid betId,
            string correlationId,
            CancellationToken cancellationToken)
    {
        if (_consumer.Assignment.Count == 0)
        {
            throw new InvalidOperationException(
                "Kafka consumer is not initialized. " +
                "Verify that the BeforeScenario hook initialized the consumer.");
        }

        var messages = new List<ConsumeResult<string, string>>();

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var result = _consumer.Consume(cancellationToken);

                if (result?.Message is null)
                {
                    continue;
                }

                if (!BelongsToBet(result.Message, betId, correlationId))
                {
                    continue;
                }

                TestContext.Progress.WriteLine(
                    $"Consumed message from {result.TopicPartitionOffset}");

                TestContext.Progress.WriteLine(
                    $"Payload: {result.Message.Value}");

                messages.Add(result);
            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
        }

        return messages;
    }

    public static string? GetCorrelationId(
        Message<string, string> message)
    {
        var header = message.Headers?
            .LastOrDefault(header =>
                header.Key == TestConfiguration.CorrelationIdHeader);

        var value = header?.GetValueBytes();

        return value is null
            ? null
            : Encoding.UTF8.GetString(value);
    }

    private static bool BelongsToBet(
        Message<string, string> message,
        Guid betId,
        string correlationId)
    {
        if (Guid.TryParse(message.Key, out var key) && key == betId)
        {
            return true;
        }

        if (GetCorrelationId(message) == correlationId)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(message.Value))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(message.Value);

            var root = document.RootElement;

            return root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("betId", out var property)
                && property.ValueKind == JsonValueKind.String
                && property.TryGetGuid(out var messageBetId)
                && messageBetId == betId;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public void Dispose()
    {
        _consumer.Dispose();
    }
}