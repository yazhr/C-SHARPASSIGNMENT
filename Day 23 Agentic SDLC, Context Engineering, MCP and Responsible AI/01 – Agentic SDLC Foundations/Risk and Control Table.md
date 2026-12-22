# API Documentation Agent Risks and Controls

| Risk | Possible effect | Required control |
|---|---|---|
| Incorrect description | The documentation may show the wrong route, parameter, status code or behaviour | Generate from the current API definition, run contract tests, compare against examples, and require human approval |
| Leaked internal details | Drafts may expose private endpoints, secrets, credentials or implementation context | Apply repository and environment allowlists, redact secrets, use least-privilege access, and prohibit private data in published output |
| Outdated references | Links, package versions or endpoints may no longer match the deployed system | Verify references against the current repository and deployed API, add source commit IDs, and block publication when validation finds stale links |
