using BetAcceptance.Tests.Helpers;
using BetAcceptance.Tests.Models;
using BetAcceptance.Tests.Support;
using Reqnroll;
using Shouldly;

namespace BetAcceptance.Tests.StepDefinitions;

[Binding]
public sealed class RejectedBetsSteps
{
    private readonly BetTestContext _context;

    public RejectedBetsSteps(BetTestContext context)
    {
        _context = context;
    }

    [Given(@"^a blocked user with ID ""([^""]+)""$")]
    public void GivenABlockedUserWithId(string userId)
    {
        _context.UserId = userId;
    }

    [Then(@"^the bet should be rejected with reason ""([^""]*)""$")]
    public void ThenTheBetShouldBeRejectedWithReason(
        string expectedReason)
    {
        var rejectedBet = _context.GetSingleOutputMessage<RejectedBet>(
            TestConfiguration.RejectedTopic);

        _context.RejectedBet = rejectedBet;

        var placedBet = _context.PlacedBet;

        rejectedBet.BetId.ShouldBe(
            placedBet.BetId,
            "The original bet ID should be preserved.");

        rejectedBet.UserId.ShouldBe(
            placedBet.UserId,
            "The original user ID should be preserved.");

        rejectedBet.Reason.ShouldBe(
            expectedReason,
            $"Incorrect rejection reason for bet {placedBet.BetId}.");

        rejectedBet.RejectedAt.ShouldNotBe(
            default(DateTimeOffset),
            "The rejection timestamp should be populated.");
    }
}