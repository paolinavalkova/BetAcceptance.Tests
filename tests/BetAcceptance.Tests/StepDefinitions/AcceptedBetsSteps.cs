using System.Globalization;
using BetAcceptance.Tests.Helpers;
using BetAcceptance.Tests.Models;
using BetAcceptance.Tests.Support;
using NUnit.Framework;
using Reqnroll;
using Shouldly;

namespace BetAcceptance.Tests.StepDefinitions;

[Binding]
public sealed class AcceptedBetsSteps
{
    private readonly BetTestContext _context;
    private readonly KafkaProducer _producer;
    private readonly KafkaConsumer _consumer;
    private readonly DatabaseHelper _database;

    public AcceptedBetsSteps(
        BetTestContext context,
        KafkaProducer producer,
        KafkaConsumer consumer,
        DatabaseHelper database)
    {
        _context = context;
        _producer = producer;
        _consumer = consumer;
        _database = database;
    }

    [Given(@"^a non-blocked user$")]
    public void GivenANonBlockedUser()
    {
        _context.UserId = $"user-{Guid.NewGuid():N}";
    }

    [Given(@"^a bet with the following details:$")]
    public void GivenABetWithTheFollowingDetails(Table table)
    {
        table.Rows.Count.ShouldBe(
            1,
            "Exactly one bet should be provided.");

        var row = table.Rows.Single();

        _context.PlacedBet = new PlacedBet
        {
            BetId = Guid.NewGuid(),
            UserId = _context.UserId,
            Stake = decimal.Parse(
                row["Stake"],
                CultureInfo.InvariantCulture),
            Odds = decimal.Parse(
                row["Odds"],
                CultureInfo.InvariantCulture),
            PlacedAt = DateTimeOffset.UtcNow
        };

        TestContext.Progress.WriteLine(
            $"Created bet: {_context.PlacedBet.BetId}");
    }

    [When(@"^the user places the bet$")]
    public async Task WhenTheUserPlacesTheBet()
    {
        var bet = _context.PlacedBet;

        await _producer.PublishAsync(
            TestConfiguration.PlacedTopic,
            bet.BetId.ToString(),
            bet,
            _context.CorrelationId);

        await ObserveProcessingAsync();
    }

    [Then(@"^the bet should be accepted$")]
    public void ThenTheBetShouldBeAccepted()
    {
        var acceptedBet = _context.GetSingleOutputMessage<AcceptedBet>(
            TestConfiguration.AcceptedTopic);

        _context.AcceptedBet = acceptedBet;

        var placedBet = _context.PlacedBet;

        acceptedBet.BetId.ShouldBe(
            placedBet.BetId,
            "The original bet ID should be preserved.");

        acceptedBet.UserId.ShouldBe(
            placedBet.UserId,
            "The original user ID should be preserved.");

        acceptedBet.Stake.ShouldBe(
            placedBet.Stake,
            "The original stake should be preserved.");

        acceptedBet.Odds.ShouldBe(
            placedBet.Odds,
            "The original odds should be preserved.");

        acceptedBet.AcceptedAt.ShouldNotBe(
            default(DateTimeOffset),
            "The acceptance timestamp should be populated.");
    }

    [Then(@"^the accepted bet should have a potential payout of (\d+\.\d+)$")]
    public void ThenTheAcceptedBetShouldHaveAPotentialPayoutOf(
        decimal expectedPayout)
    {
        _context.AcceptedBet.PotentialPayout.ShouldBe(
            expectedPayout,
            $"Incorrect potential payout for bet {_context.PlacedBet.BetId}.");
    }

    [Then(@"^the original correlation ID should be preserved$")]
    public void ThenTheOriginalCorrelationIdShouldBePreserved()
    {
        var message = _context.OutputMessages.Single().Message;

        var actualCorrelationId =
            KafkaConsumer.GetCorrelationId(message);

        actualCorrelationId.ShouldNotBeNull(
            "The correlation-id header is missing.");

        actualCorrelationId.ShouldBe(
            _context.CorrelationId,
            "The original correlation ID should be preserved.");
    }

    [Then(@"^the accepted bet should be stored in the database$")]
    [Then(@"^the rejected bet should be stored in the database$")]
    public async Task ThenTheBetShouldBeStoredInTheDatabase()
    {
        var betId = _context.PlacedBet.BetId;

        _context.DatabaseDeadlineExceeded.ShouldBeFalse(
            $"Bet {betId} was not visible in PostgreSQL " +
            $"within {TestConfiguration.ProcessingTimeout.TotalSeconds} seconds.");

        _context.DatabaseRecordCount.ShouldBe(
            1L,
            $"Expected exactly one database record for bet {betId}.");

        using var timeout = new CancellationTokenSource(
            TestConfiguration.ProcessingTimeout);

        var finalCount = await _database.GetBetCountAsync(
            betId,
            timeout.Token);

        finalCount.ShouldBe(
            1L,
            $"Unexpected number of database records for bet {betId}.");

        TestContext.Progress.WriteLine(
            $"Bet {betId} successfully verified in PostgreSQL.");
    }

    private async Task ObserveProcessingAsync()
    {
        using var deadline = new CancellationTokenSource(
            TestConfiguration.ProcessingTimeout);

        var betId = _context.PlacedBet.BetId;

        var databaseTask = _database.WaitForBetAsync(
            betId,
            deadline.Token);

        _context.OutputMessages = _consumer.CollectBetMessages(
            betId,
            _context.CorrelationId,
            deadline.Token);

        try
        {
            _context.DatabaseRecordCount = await databaseTask;
        }
        catch (OperationCanceledException)
            when (deadline.IsCancellationRequested)
        {
            _context.DatabaseDeadlineExceeded = true;
        }
    }
}