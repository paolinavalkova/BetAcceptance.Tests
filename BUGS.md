# Defect Reports

## BUG-001 — The service rejects bets at the maximum allowed stake of 1000.00

**Severity** — Major

**Specification** — Section 2, Rule 1 (Stake range) and Section 3 (Output)

The allowed stake range is `1.00` to `1000.00`, inclusive. The service must accept a stake of exactly `1000.00` when the odds are valid and the user is not blocked.

### Steps to reproduce

1. Verify that the Bet Acceptance Service, Kafka, and PostgreSQL are running.
2. Publish a bet placement to the `bets.placed` Kafka topic using the values below.

   | Location | Field | Value |
   | --- | --- | --- |
   | Payload | `betId` | A newly generated UUID |
   | Payload | `userId` | The ID of a user who is not blocked |
   | Payload | `stake` | `1000.00` |
   | Payload | `odds` | `2.10` |
   | Payload | `placedAt` | Current UTC timestamp |
   | Kafka header | `correlation-id` | A newly generated UUID |

3. Consume messages from `bets.accepted` and `bets.rejected`. Use the original `betId` to identify the result.

### Expected result

The service accepts the bet and publishes a message to `bets.accepted`.

### Actual result

The service rejects the bet with reason `STAKE_OUT_OF_RANGE` and publishes a message to `bets.rejected`.

### Evidence

Automated test `TC-002` — Maximum valid stake

**Rejection payload**

```json
{
  "betId": "c604e2e0-3893-47ac-8b03-c76f61e4e28c",
  "userId": "user-7ab193a0449b4ee0aa31ea9e0a9bb7ee",
  "reason": "STAKE_OUT_OF_RANGE",
  "rejectedAt": "2026-12-14T08:48:29.1943165+00:00"
}
```

---

## BUG-002 — Rejected bet messages lack the `correlation-id` Kafka header

**Severity** — Major

**Specification** — Section 3 (Output)

For both accepted and rejected bets, the service must copy the `correlation-id` header from the input message to the output message without changing its value.

### Steps to reproduce

1. Verify that the Bet Acceptance Service, Kafka, and PostgreSQL are running.
2. Publish a separate bet placement to `bets.placed` for each of the following rejection scenarios. Include a valid `correlation-id` Kafka header in each message.

   - Invalid stake
   - Invalid odds
   - Blocked user

3. For each bet, use the original `betId` to locate the corresponding message on `bets.rejected`.
4. Inspect the Kafka headers of each rejected message and compare its `correlation-id` with the original input value.

### Expected result

Every rejected message includes the original `correlation-id` header with its value unchanged, regardless of the rejection reason.

### Actual result

Messages published to `bets.rejected` lack the `correlation-id` header. Reading the header returns `null`.

### Evidence

The header assertion fails in all three automated test cases in `RejectedBets.feature` — `TC-003`, `TC-004`, and `TC-005`.