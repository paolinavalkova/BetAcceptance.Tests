Feature: AcceptedBets

  As a betting platform
  I want bets that match the rules to be accepted

  @TC-002
  Scenario Outline: Successfully accept a bet with valid stake and odds boundaries
    Given a non-blocked user
    And a bet with the following details:
      | Stake   | Odds   |
      | <Stake> | <Odds> |
    When the user places the bet
    Then the bet should be accepted
    And the accepted bet should have a potential payout of <ExpectedPayout>
    And the original correlation ID should be preserved
    And the accepted bet should be stored in the database

    Examples: Minimum valid stake
      | Stake | Odds | ExpectedPayout |
      | 1.00  | 2.10 | 2.10           |

    Examples: Maximum valid stake
      | Stake   | Odds | ExpectedPayout |
      | 1000.00 | 2.10 | 2100.00        |

    Examples: Valid odds immediately above the threshold at two decimal places
      | Stake | Odds | ExpectedPayout |
      | 10.00 | 1.01 | 10.10          |