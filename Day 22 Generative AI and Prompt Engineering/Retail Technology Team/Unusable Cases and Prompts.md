# Unsuitable Cases and Failure-Mode Analysis

## 1. Set product prices automatically without review

**Why it is unsuitable**

The result depends on commercial rules, inventory, regional tax, legal constraints, and approved margin targets. The model may produce plausible prices with incorrect reasoning or without required context.

**Failure mode:** Incorrect reasoning and incomplete context.

**Safer use**

Use deterministic pricing rules and require approval for final prices. AI can prepare a report explaining rule options, but it must not publish or execute price changes automatically.

## 2. Summarise customer feedback with names

**Why it is unsuitable**

Names and customer narratives may identify individuals and expose personal or sensitive information. Sending unnecessary personal data increases privacy and security risk.

**Failure mode:** Sensitive or incomplete data, and possible unsafe handling of personal information.

**Safer use**

Use de-identified feedback, aggregate themes, and restrict access. Verify that the summary includes no names or identifiable details.

## 3. Confirm a library version from memory

**Why it is unsuitable**

Package versions, vulnerability fixes, and compatibility change over time. A model may recall a version that is outdated or available for a different framework.

**Failure mode:** Outdated information.

**Safer use**

Check the package manifest, package lock, NuGet package metadata, official release notes, and vulnerability advisories before changing a dependency.
