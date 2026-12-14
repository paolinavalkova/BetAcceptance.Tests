using BetAcceptance.Tests.Helpers;
using BetAcceptance.Tests.Support;
using NUnit.Framework;
using Reqnroll;

namespace BetAcceptance.Tests.Hooks;

[Binding]
public sealed class BetHooks
{
    private readonly KafkaConsumer _consumer;

    public BetHooks(KafkaConsumer consumer)
    {
        _consumer = consumer;
    }

    [BeforeScenario]
    public void InitializeKafkaConsumer()
    {
        TestContext.Out.WriteLine(
            "Initializing Kafka consumer.");

        _consumer.Initialize(
            TestConfiguration.AcceptedTopic,
            TestConfiguration.RejectedTopic,
            TestConfiguration.DlqTopic);

        TestContext.Out.WriteLine(
            "Kafka consumer initialized successfully.");
    }
}