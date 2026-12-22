# Coupon Test Cases Prompt

## Before

```text
Give me test cases.
```

## After

```text
Create test cases for a coupon-validation function.

Rules:
- Coupon must contain exactly 8 characters.
- Coupon must use uppercase letters A-Z or digits 0-9.
- Coupon is valid only if it has not expired.
- Coupon is one-time use and is invalid if already used.
- An uppercase coupon must match an uppercase coupon in the database.
- Return VALID or INVALID.

Produce the result as a Markdown table with these columns:
| Case | Coupon | Expired | Already used | Database coupon | Expected | Reason |

Include positive, negative, boundary, and invalid-format cases. Do not invent additional coupon rules.
```
