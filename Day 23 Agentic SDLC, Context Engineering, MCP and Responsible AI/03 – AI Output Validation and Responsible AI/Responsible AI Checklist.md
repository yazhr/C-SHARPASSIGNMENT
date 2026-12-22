# Responsible AI Output Checklist

## 1. Candidate-screening rule set

**Decision: Revise**

Potential bias risks include demographic proxies, unfair weighting, education or postcode requirements that correlate with protected characteristics, and opaque thresholds. The rules should use only role-relevant criteria, equal or evidence-based standards, documented rationale and human review.

Remove or challenge proxies, test outcomes across protected and relevant demographic groups, set an appeal process, retain a reason for adverse decisions, and require a human decision-maker. The candidate-screening output must not make an automated hiring decision.

## 2. Generated code snippet

**Decision: Revise before use**

Licensing and intellectual-property questions include:

- Is the generated implementation derived from a known public or licensed source?
- Was it generated from confidential repository or third-party context?
- Which license applies to dependencies and copied portions?
- Can the organization safely use, modify and redistribute the result?
- Are source attribution, notices, patent terms and security obligations required?
- Must the team require a license review or originality check before merging?

The team should run the snippet through security review, tests and license review, and confirm authorship and dependency terms before adoption.

## 3. Technical summary

**Decision: Revise**

Hallucination signs include invented source names, unverifiable links, unsupported numbers, citations that do not discuss the claim, and conclusions stronger than the supplied evidence.

Verify every reference in the source library, confirm numbers against primary data or logs, compare calculations independently, remove unsupported claims, and record a source for each factual statement.
