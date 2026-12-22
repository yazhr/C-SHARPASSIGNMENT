# Accept / Revise / Reject Checklist

| Output | Decision | Reason | Required check |
|---|---|---|---|
| Candidate-screening rule set | Revise | It may create adverse impact or automate high-impact decisions without sufficient evidence | Bias and adverse-impact review, protected-group testing, human review, appeal process |
| Generated code snippet | Revise | Licensing, provenance and security status are not established | Dependency scan, license/IP review, test suite, security review, source verification |
| Technical summary | Revise | Invented references or unsupported numbers could mislead readers | Source verification, number reconciliation, citation review, primary-evidence check |

### Accept criteria

Accept only if every factual claim is verified, no prohibited or sensitive data is present, license terms are confirmed, tests pass, and a qualified reviewer approves the result.

### Revise criteria

Revise when a useful output contains bias, unsupported claims, unclear provenance, weak citations, missing policy details or test failures that can be corrected.

### Reject criteria

Reject if the output contains unsafe or discriminatory rules, cannot be licensed or used safely, exposes secrets or private data, is unsupported by verifiable evidence, or would make an unauthorized high-impact decision.
