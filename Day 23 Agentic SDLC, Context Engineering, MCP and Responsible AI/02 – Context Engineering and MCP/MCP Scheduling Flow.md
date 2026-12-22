# MCP Appointment Scheduling Flow

```mermaid
flowchart LR
    P[Patient scheduling request] --> C[MCP client]
    C --> A[Scheduling agent]
    A --> S[MCP server]
    S --> T1[Tool: find_appointment_slots]
    T1 --> R1[Available slot results]
    R1 --> S
    S --> C
    C --> P
    A -->|Optional approved request| T2[Tool: book_appointment]
```

## MCP request map

**Example request:** "Find me an afternoon cardiology appointment next week, preferably after 3 PM."

1. **Client:** Sends the natural-language request and authorized patient context to the scheduling agent.
2. **Agent:** Extracts speciality, week, date preference and authorized context. It identifies the need for schedule data.
3. **MCP server:** Receives the structured tool request and applies authentication, authorization and scheduling rules.
4. **Tool call:** `find_appointment_slots` receives doctor speciality or identifier, date range, time range and duration.
5. **Result:** The server returns vetted slot objects with date, timezone and doctor.
6. **Client/agent:** Formats the result and asks the patient to select or confirm.

## MCP tool versus MCP resource

| MCP concept | Scheduling example | Effect |
|---|---|---|
| Tool | `find_appointment_slots` or `book_appointment` | Performs an action or query with arguments; a booking tool can change a state |
| Resource | Current policy document or read-only doctor-schedule source | Provides contextual data identified by a resource URI; it does not itself perform the scheduling action |

In this example, a resource could expose appointment rules or an approved schedule document, while a tool performs the find or booking operation.
