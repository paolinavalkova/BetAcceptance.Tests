using BetAcceptance.Tests.Support;
using Npgsql;

namespace BetAcceptance.Tests.Helpers;

public sealed class DatabaseHelper
{
    public async Task<long> WaitForBetAsync(
        Guid betId,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            TestConfiguration.PostgresConnectionString);

        await connection.OpenAsync(cancellationToken);

        while (true)
        {
            var count = await GetBetCountAsync(
                connection,
                betId,
                cancellationToken);

            if (count > 0)
            {
                return count;
            }

            await Task.Delay(
                TestConfiguration.PollingInterval,
                cancellationToken);
        }
    }

    public async Task<long> GetBetCountAsync(
        Guid betId,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(
            TestConfiguration.PostgresConnectionString);

        await connection.OpenAsync(cancellationToken);

        return await GetBetCountAsync(
            connection,
            betId,
            cancellationToken);
    }

    private static async Task<long> GetBetCountAsync(
        NpgsqlConnection connection,
        Guid betId,
        CancellationToken cancellationToken)
    {
        const string query = """
        SELECT COUNT(*)
        FROM bets AS b
        WHERE COALESCE(
            to_jsonb(b)->>'bet_id',
            to_jsonb(b)->>'betId',
            to_jsonb(b)->>'BetId',
            to_jsonb(b)->>'betid'
        ) = @betId
        """;

        await using var command = new NpgsqlCommand(
            query,
            connection);

        command.Parameters.AddWithValue(
            "betId",
            betId.ToString());

        var result = await command.ExecuteScalarAsync(
            cancellationToken);

        return (long)result!;
    }
}