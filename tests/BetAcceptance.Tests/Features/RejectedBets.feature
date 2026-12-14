Feature: Rejected Bets

  As a betting platform
  I want bets that violate validation rules to be rejected
  So that invalid bets are not accepted

  @TC-003 @StakeValidation
  Scenario Outline: Reject a bet with an invalid stake
    Given a non-blocked user
    And a bet with the following details:
      | Stake   | Odds |
      | <Stake> | 2.10 |
    When the user places the bet
    Then the bet should be rejected with reason "STAKE_OUT_OF_RANGE"
    And the original correlation ID should be preserved
    And the rejected bet should be stored in the database

    Examples: Stake below the minimum allowed value
      | Stake |
      | 0.99  |

    Examples: Stake above the maximum allowed value
      | Stake   |
      | 1000.01 |

    Examples: Zero stake
      | Stake |
      | 0.00  |

    Examples: Negative stake
      | Stake |
      | -1.00 |

  @TC-004 @OddsValidation
  Scenario Outline: Reject a bet with invalid odds
    Given a non-blocked user
    And a bet with the following details:
      | Stake | Odds   |
      | 25.50 | <Odds> |
    When the user places the bet
    Then the bet should be rejected with reason "INVALID_ODDS"
    And the original correlation ID should be preserved
    And the rejected bet should be stored in the database

    Examples: Odds equal to the minimum threshold
      | Odds |
      | 1.00 |

    Examples: Odds below the minimum threshold
      | Odds |
      | 0.99 |

    Examples: Zero odds
      | Odds |
      | 0.00 |

    Examples: Negative odds
      | Odds  |
      | -1.00 |

  @TC-005 @BlockedUserValidation
  Scenario Outline: Reject a valid bet placed by a blocked user
    Given a blocked user with ID "<UserId>"
    And a bet with the following details:
      | Stake | Odds |
      | 25.50 | 2.10 |
    When the user places the bet
    Then the bet should be rejected with reason "USER_BLOCKED"
    And the original correlation ID should be preserved
    And the rejected bet should be stored in the database

    Examples: First blocked user
      | UserId         |
      | blocked-user-1 |

    Examples: Second blocked user
      | UserId         |
      | blocked-user-2 |