using Microsoft.Extensions.Configuration;

namespace BetAcceptance.Tests.Support;

public static class TestConfiguration
{
    private static readonly IConfiguration Configuration =
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

    public static string BootstrapServers =>
        GetRequiredValue("Kafka:BootstrapServers");

    public static string PlacedTopic =>
        GetRequiredValue("Kafka:Topics:Placed");

    public static string AcceptedTopic =>
        GetRequiredValue("Kafka:Topics:Accepted");

    public static string RejectedTopic =>
        GetRequiredValue("Kafka:Topics:Rejected");

    public static string DlqTopic =>
        GetRequiredValue("Kafka:Topics:Dlq");

    public static string PostgresConnectionString =>
        GetRequiredValue("ConnectionStrings:Postgres");

    public static TimeSpan ProcessingTimeout =>
        TimeSpan.FromSeconds(5);

    public static TimeSpan PollingInterval =>
        TimeSpan.FromMilliseconds(100);

    public const string CorrelationIdHeader = "correlation-id";

    public const int PartitionCount = 3;

    private static string GetRequiredValue(string key)
    {
        var value = Configuration[key];

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Missing configuration value: {key}");
        }

        return value;
    }
}