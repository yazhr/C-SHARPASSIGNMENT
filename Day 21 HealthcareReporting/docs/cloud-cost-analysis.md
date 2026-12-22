# Qualitative Cost Analysis

The reporting workload is likely busy for only a short month-end period and idle otherwise. A fixed virtual-machine fleet would retain compute cost for the whole month.

Container scaling can reduce cost by:

- Scaling to one or more replicas only when report volume or queue depth is high.
- Scaling down to a small minimum or zero replicas during idle periods.
- Shortening month-end scale-out without provisioning a permanently oversized VM.
- Paying for database compute separately and right-sizing the database independently.

The database is usually the largest steady-state cost and may not scale as aggressively as stateless report containers. The best cost control is to scale container replicas with demand while selecting an appropriate SQL Server 2025 service tier and retention policy.

This is a qualitative estimate, not a price quote. Final cost depends on region, report size, concurrency, SQL tier, storage class, data egress, monitoring volume, and private networking.
