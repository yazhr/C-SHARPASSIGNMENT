# Customer Delivery Response Prompt

## Before

```text
Answer this customer.
```

## After

```text
Write a customer-support response to this delayed-delivery complaint:

"My order was due yesterday. The tracking page has not changed for two days. I need the order urgently."

Policy context:
- Standard delivery is 3-5 business days.
- The customer is outside the promised period.
- Offer a trace with the carrier, not a refund unless the policy's escalation threshold is met.
- The exact carrier details are unknown.
- Do not promise a specific delivery date.

Use this structure:
1. Empathy
2. Explain that we are tracing the shipment
3. State the next action and expected response window
4. Ask for the order number if required
5. Closing

Use a calm, apologetic, and solution-oriented tone. Do not invent delivery dates or compensation.
```
