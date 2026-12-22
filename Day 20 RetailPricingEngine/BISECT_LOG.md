# Git Bisect Evidence

## Price calculation bug

The bug commit added combined coupon and loyalty percentages instead of applying the loyalty discount after the coupon discount.

- Known-good commit: `652ac5c Initial retail pricing engine`
- Bug commit: `20a45ba Add linear regression: combined discounts are added twice`
- Fix commit: `94b09c8 Fix linear regression: apply discounts sequentially`

The regression should produce an expected final price of `$85.50` for a $100 purchase with a 10% coupon and a 5% loyalty discount. The correct calculation applies the loyalty discount after the coupon discount.

## Verified price checks

| Commit | Result | Verification |
|---|---:|---|
| `652ac5c` | `$85.50` | Known-good |
| `20a45ba` | `$85.00` | Bug: coupon and loyalty percentages are added together |
| `94b09c8` | `$85.50` | Fixed: loyalty discount is applied after the coupon |

The bug commit is `20a45ba`, and the fix commit is `94b09c8`.

## Bisect commands

```text
git bisect start
git bisect good 652ac5c
git bisect bad 94b09c8

# For each commit checked out by Git, run the price-calculation check.
# If the final price is $85.50, mark the commit good.
# If the result is incorrect, mark the commit bad.
git bisect good
# or
git bisect bad

git bisect reset
```

Git will report the first bad commit. It should identify `20a45ba` as the commit that introduced the incorrect combined-discount calculation. After identifying the bug, switch back to the fix commit or main branch and record the bisect log.
