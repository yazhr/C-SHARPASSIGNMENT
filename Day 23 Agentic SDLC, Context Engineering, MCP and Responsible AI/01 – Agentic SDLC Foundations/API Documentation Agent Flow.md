# Agentic SDLC Flow for API Documentation

```mermaid
flowchart TD
    A[Repository change detected] --> B[Compare API definition with previous version]
    B --> C[Identify changed routes, parameters, responses and security]
    C --> D[Agent drafts documentation update]
    D --> E[Agent validates links, examples and schema names]
    E --> F{Human review required}
    F -->|Approved| G[Publish documentation]
    F -->|Rejected or changed| H[Revise draft or add review feedback]
    H --> D
    G --> I[Record source commit and publication version]
    E -->|Validation fails| J[Stop publication]
    J --> K[Rollback draft and preserve previous documentation]
```

## Tools and data sources

| Component | Purpose |
|---|---|
| Repository | Detect code changes and identify the commit that changed the API |
| API definition | Provide routes, methods, parameters, schemas and authentication details |
| Documentation system | Store the draft, review status, published version and history |
| Static analysis/tooling | Compare the API before and after the change and validate code examples |
| Pull-request or review system | Create a review request and require human approval |
| Test suite | Verify sample requests and responses against the implementation |

## Approval and rollback

Publication is not automatic. A human must approve the generated description, examples, security details and version references. The previous documentation state remains a rollback target; if validation or review fails, the agent restores or leaves unchanged the last approved documentation and records the failure.

## Comparison with AI-assisted code completion

AI-assisted code completion reacts to the developer's current input and primarily suggests text. An agentic workflow has a broader goal, can inspect repository and API context, call tools, draft a documentation change, run validation, open a review request, and stop or rollback on failure. Agency therefore changes the workflow from suggestion to bounded automation with checkpoints and verification.
