# Suitable Cases and Prompts

## 1. Generate SQL for a report

**Prompt**

> Using this SQL Server schema: `[paste table names, columns, relationships, and data types]`, draft a read-only query for monthly sales by region. Include the region, total sales, and order count for 2026-12. Use parameter placeholders for the date range and do not modify data.

**Verification points**

- Confirm table names and column names against the current schema.
- Confirm that joins do not duplicate rows.
- Check date boundaries and region filters.
- Test the query against a non-production or masked database.
- Verify permissions and inspect the execution plan for a report-sized dataset.

## 2. Explain a stack trace

**Prompt**

> Analyse this stack trace and application context. Identify the most likely fault, distinguish facts from assumptions, list two hypotheses, and recommend safe diagnostic steps. Do not edit the application or claim that the root cause is confirmed.

**Verification points**

- Match every hypothesis to the supplied frames and log entries.
- Reproduce the failure locally or in a controlled environment.
- Inspect application configuration and dependency versions.
- Confirm the root cause with runtime evidence before changing code.

## 3. Produce a first draft of API documentation

**Prompt**

> Produce a first draft of API documentation for this endpoint: `[paste route, HTTP method, parameters, authentication, request body, and response examples]`. Include purpose, inputs, successful response, validation errors, example request, and example response. Mark uncertain details explicitly.

**Verification points**

- Compare routes and parameter names with the implementation.
- Confirm HTTP status codes and authentication requirements.
- Test every documented example.
- Remove placeholders and replace uncertain details with confirmed values.
