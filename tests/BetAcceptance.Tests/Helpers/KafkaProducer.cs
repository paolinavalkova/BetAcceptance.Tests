using BetAcceptance.Tests.Support;
using Confluent.Kafka;
using NUnit.Framework;
using System.Text;
using System.Text.Json;

namespace BetAcceptance.Tests.Helpers;

public sealed class KafkaProducer : IDisposable
{
    private readonly IProducer<string, string> _producer;

    public KafkaProducer()
    {
        var config = new ProducerConfig
        {
            BootstrapServers = TestConfiguration.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageTimeoutMs = 10000
        };

        _producer = new ProducerBuilder<string, string>(config)
            .Build();
    }

    public async Task PublishAsync<T>(
        string topic,
        string key,
        T payload,
        string correlationId)
    {
        var message = new Message<string, string>
        {
            Key = key,
            Value = JsonSerializer.Serialize(payload),
            Headers = new Headers
        {
            {
                TestConfiguration.CorrelationIdHeader,
                Encoding.UTF8.GetBytes(correlationId)
            }
        }
        };

        var result = await _producer.ProduceAsync(topic, message);

        if (result.Status != PersistenceStatus.Persisted)
        {
            throw new InvalidOperationException(
                $"Kafka message was not confirmed as persisted. " +
                $"Topic: {topic}, Key: {key}, Status: {result.Status}");
        }

        TestContext.Progress.WriteLine(
            $"Published message to {result.TopicPartitionOffset}");

        TestContext.Progress.WriteLine(
            $"Correlation ID: {correlationId}");

        TestContext.Progress.WriteLine(
            $"Payload: {message.Value}");
    }

    public void Dispose()
    {
        _producer.Dispose();
    }
}