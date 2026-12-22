# Set 3 - Defect Reproduction and TDD

## Completion status

The project was partially complete: it had a single test expecting an additive 15% discount, which passed but did not reproduce the reported combined-discount defect. It had no discount cap, edge-case tests, or written deliverables. The implementation and tests below complete the exercise.

## Business rules implemented

- Apply the coupon first, then calculate the loyalty discount on the reduced price. For a $1,000 price, a 20% coupon followed by a 10% loyalty reward produces $720, not $700.
- Cap the total reduction at 30% of the original price. The final price therefore cannot fall below 70% of the original price. The prompt did not specify a cap value; 30% is the rule chosen for this exercise.
- Reject negative original prices and coupon or loyalty percentages outside 0-100 with `ArgumentOutOfRangeException`.

## TDD evidence

All commands were run against `DiscountApp.Tests..csproj` with `dotnet test --no-restore --verbosity minimal`.

### Before changing the behavior

The existing, inadequate single test was green:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

### Red - reproduce combined-discount defect

Changed the test to use $1,000, a 20% coupon, and a 10% loyalty reward, with a precise expected result of $720. Against the original implementation:

```text
Failed CalculateFinalPrice_AppliesLoyaltyAfterCoupon
Expected: 720m
But was:  700m
Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1
```

This confirms the failure is the incorrect price: the original implementation calculated both discounts from the original $1,000, counting the shared portion twice.

### Green - sequential application

Changed the calculation to apply loyalty to the post-coupon price. The defect test then passed:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

### Red - discount cap rule

Added a case where 25% followed by 20% would reduce $1,000 to $600 without a cap; the rule requires a minimum price of $700:

```text
Failed CalculateFinalPrice_CapsCombinedDiscountAtThirtyPercent
Expected: 700m
But was:  600m
Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1
```

### Green - full suite after cap and edge coverage

Implemented the 30% maximum combined discount and input validation, then ran the complete NUnit suite:

```text
Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12
```

The test project build also succeeded. Coverage of the final suite includes sequential discounting, a cap exceeded, the exact cap boundary, no discount, coupon-only, loyalty-only, zero and maximum decimal prices, 100% coupon subject to the cap, and invalid input bounds/parameter names.

## Assistant-proposed edge cases and review

| Proposed case | Decision | Reason / coverage |
|---|---|---|
| Coupon and loyalty together; verify order and amount | Accept | Directly reproduces the reported issue: $1,000, 20%, then 10% must be $720. |
| Combined discounts exceed the cap | Accept | Ensures $1,000 with 25% then 20% returns $700, not $600. |
| Discount reaches exactly the cap | Accept | $1,000 with 20% then 12.5% returns exactly $700. |
| No discount, either discount alone, zero original price, and 100% coupon | Accept | Exercises boundaries and single-discount behavior; the cap still applies to a 100% coupon. |
| Negative price or a percentage below 0 / above 100 | Accept | Rejecting these values prevents invalid inputs from producing misleading prices; tests check the offending parameter. |
| Maximum decimal price with no discount | Accept | Guards against overflowing an intermediate multiplication despite a valid final price. |
| Currency rounding at fractional cents | Defer | No currency precision or rounding mode is specified. Choosing one here would create an unstated business rule; define it before adding a rounding assertion. |

## Weak-test review

A weak assistant-suggested cap assertion would be `Assert.That(result, Is.LessThanOrEqualTo(700m));`. It would also pass for incorrect values such as $0 and does not prove the required capped price. It was rejected in favor of the exact assertion in `CalculateFinalPrice_CapsCombinedDiscountAtThirtyPercent`:

```csharp
Assert.That(result, Is.EqualTo(700m));
```

The combined-discount regression also uses an exact expected price, rather than only checking that the result is positive or lower than the original.

## Testing strategy note

Automated unit tests are repeatable and fast, so they are appropriate for the pricing rules, boundaries, and regressions in this deterministic service. Manual testing is useful for exploratory user journeys and usability—for example, trying coupon and loyalty combinations through the support or checkout interface—but is slower to repeat and should not be the only safeguard for known calculations.

Integration tests fit at the boundaries between pricing and its callers, such as validating that checkout loads the correct coupon and loyalty values and presents the calculated total. Performance tests fit when pricing is part of a measured high-volume path; they should use representative workloads and a stated latency/throughput target rather than substitute for correctness tests. The service currently has no external dependencies, so mocks are not needed for its unit tests.
