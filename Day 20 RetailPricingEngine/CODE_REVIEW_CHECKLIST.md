# Peer Pull Request Review Checklist

## Correctness
- [ ] The requested pricing behavior is implemented correctly.
- [ ] Boundary values and invalid inputs are handled.
- [ ] Existing pricing behavior is unchanged unless the requirement allows a change.

## Tests
- [ ] Regression and positive/negative test cases are present.
- [ ] Tests use exact assertions where the result must be specific.
- [ ] Tests are deterministic, readable, and pass in the pull request build.

## Security
- [ ] Numeric inputs are validated before calculation.
- [ ] No secrets, credentials, or customer data are added.
- [ ] Changes do not introduce unsafe defaults or dependencies.

## Readability
- [ ] Names clearly explain the pricing rule and intent.
- [ ] Methods are small, focused, and consistent with the existing style.
- [ ] Public behavior, edge cases, and configuration are documented.

## Recorded review outcome

- PR number: `<pending>`
- PR URL: `<pending>`
- Reviewer: `<name or GitHub username>`
- Findings: `<summarize issues found>`
- Requested changes: `<list changes required>`
- Final approval status: `<pending / approved / changes requested / rejected>`
- Final merge status: `<pending / merged / not merged>`
