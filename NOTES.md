\# Test Coverage and Additional Test Scenarios



Given the time constraints, I implemented a limited number of test cases, although I exceeded the time originally allocated for this task.



Below is a non-exhaustive list of additional test scenarios I would implement if more time were available. Some scenarios require further discussion with the Product Owner to clarify the expected behavior and business requirements.



All identified bugs are documented in the `BUGS` file.



\## Additional Test Scenarios



\### 1. Duplicate Bet Handling and Idempotency



| Test Scenario | Expected Behavior |

|---|---|

| Resubmit an accepted bet with the same `betId` | No additional output messages or database records should be generated. |

| Resubmit a rejected bet with the same `betId` | No additional output messages or database records should be generated. |

| Resubmit a bet with the same `betId` but a different stake | Requires further discussion. |

| Resubmit a bet with the same `betId` but a different `correlationId` | Requires further discussion. |



\### 2. Payout Calculation



| Test Scenario | Expected Behavior |

|---|---|

| Calculate a payout that requires rounding up | Rounding rules and precision should be confirmed with the Product Owner. |

| Calculate a payout that requires rounding down | Rounding rules and precision should be confirmed with the Product Owner. |



\### 3. Multiple Validation Failures



The following scenarios require clarification regarding validation priority and the rejection reason that should be returned when multiple validation rules fail simultaneously.



| Test Scenario | Expected Behavior |

|---|---|

| Invalid stake and invalid odds for a non-blocked user | Rejection reason to be confirmed. |

| Invalid stake for a blocked user | Rejection reason to be confirmed. |

| Invalid odds for a blocked user | Rejection reason to be confirmed. |

| All validation rules fail for a blocked user | Rejection reason to be confirmed. |

| All applicable validation rules fail for a non-blocked user | Rejection reason to be confirmed. |



\### 4. Invalid Kafka Messages



Test how the application handles malformed or incomplete messages published to the `bets.placed` topic.



\- Invalid JSON syntax.

\- Empty JSON objects (`{}`).

\- Missing required fields, such as `betId`, `userId`, etc.



The expected error-handling behavior for these scenarios should be clarified.



\### 5. REST API Tests



| Test Scenario | Expected Behavior |

|---|---|

| Retrieve a bet using a nonexistent `betId` | The API should return HTTP `404 Not Found`. |



\## Additional Tests Outside the Automation Test Project



The following scenarios focus on application recovery, message processing reliability, and data consistency. I would perform these tests separately from the current test automation project.



\### 1. API Restart Without New Incoming Messages



\*\*Preconditions\*\*



\- The API has consumed and successfully processed all available messages from the `bets.placed` topic.



\*\*Test Steps\*\*



1\. Restart the API.

2\. Wait for the API to become fully operational.

3\. Verify the output Kafka topics and database records.



\*\*Expected Behavior\*\*



\- Previously processed messages should not be processed again.

\- No additional messages should be published to the output Kafka topics.

\- No duplicate database records should be created.



\### 2. API Restart With New Incoming Messages



\*\*Preconditions\*\*



\- The API has consumed and successfully processed all available messages from the `bets.placed` topic.



\*\*Test Steps\*\*



1\. Restart the API.

2\. Publish new messages to the `bets.placed` topic while the API is unavailable.

3\. Wait for the API to become fully operational and finish processing the pending messages.

4\. Verify the output Kafka topics and database records.



\*\*Expected Behavior\*\*



\- Only previously unprocessed messages should be processed.

\- Output messages should be published only for newly processed bets.

\- Database records should be created only for newly processed bets.

\- No duplicate messages or database records should be generated.

\- No incoming messages should be lost during the restart.

## Bugs



\*\*Automated test case TC-003 — Stake above the maximum allowed value.\*\*



The expected rejected reason should be "STAKE\_TOO\_HIGH"
The actual rejected reason is "STAKE\_OUT\_OF\_RANGE"

\*\*Automated test case TC-004 — Odds equal to the minimum threshold.\*\*



Expected result the bet should be rejected and message should be published in the "bets.rejected" topic.
Actual result the bet is accepted and message is published in the "bets.accepted" topic.





