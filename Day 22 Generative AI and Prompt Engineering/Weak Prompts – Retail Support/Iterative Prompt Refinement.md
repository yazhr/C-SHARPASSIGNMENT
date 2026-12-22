# Iterative Prompt Refinement

## Version 1

```text
Write a product description.
```

**Improvement:** This is too broad and does not specify the product, audience, length, or evidence.

## Version 2

```text
Write a short product description for a travel backpack for university students.
Use a practical tone.
```

**Improvement:** This adds an audience and tone, but the result can still vary in length and make unsupported feature claims.

## Version 3

```text
Write exactly 50 words for a university-student audience describing a 30-litre water-resistant travel backpack.
Use a practical, friendly tone.
Use only these facts:
- Padded laptop sleeve fits a 15-inch laptop
- Front pocket for small accessories
- Carry-on compatible
- Available in black
Do not claim scratch resistance, waterproofing, or warranty coverage.
```

**Improvement:** This makes the output measurable and controlled: exact length, audience, tone, facts, and prohibited claims are all explicit. It is easier to review, reproduce, and verify.
