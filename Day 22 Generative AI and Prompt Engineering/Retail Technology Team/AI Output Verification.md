# AI Output Verification

AI-generated output is an aid, not a source of truth, because language models produce likely text rather than independently verified facts or executed results.

Before relying on output:

- Check facts against current, authoritative sources.
- Run SQL and code in the appropriate development environment.
- Test edge cases and compare with independent calculations.
- Inspect source code, schemas, package manifests, and runtime evidence.
- Remove personal or sensitive data before prompting.
- Require human approval for high-impact decisions.
- Record the prompt, sources, checks, and final decision for auditability.

For SQL, documentation, stack traces, and regex generation, the final answer is valid only after it has been tested. For pricing, customer data, and dependency versions, a model's recommendation must not replace approved rules or authoritative sources.
