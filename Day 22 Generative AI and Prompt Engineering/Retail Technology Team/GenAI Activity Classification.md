# Generative AI Activity Classification

| Activity | Classification | Justification |
|---|---|---|
| Generate SQL for a report | Suitable with review | AI can draft a query quickly, but it must be tested against the schema and verified for correct joins, filters, and permissions. |
| Write a promotional email draft | Suitable with review | AI can create a first draft, but marketing, offer terms, and brand claims need human approval. |
| Set product prices automatically with no review | Unsuitable | Pricing is a high-impact business decision that must use approved rules and controls; AI guesswork could create losses or misleading prices. |
| Explain a stack trace | Suitable with review | AI can suggest likely causes, but the actual runtime environment and trace must be checked before changes are made. |
| Summarise customer feedback with names included in the prompt | Unsuitable | Personal customer names add unnecessary sensitive data. Anonymise or aggregate the feedback before sending it to a model. |
| Produce a first draft of API documentation | Suitable with review | AI can structure and rephrase material, but sample requests, responses, authentication, and version details must match the implementation. |
| Generate a regex | Suitable with review | AI can propose a pattern, but it must be tested against positive, negative, empty, and edge-case inputs. |
| Confirm a library version from memory | Unsuitable | Model memory is not a reliable package source; verify the version in NuGet, package documentation, lock files, or the project manifest. |
