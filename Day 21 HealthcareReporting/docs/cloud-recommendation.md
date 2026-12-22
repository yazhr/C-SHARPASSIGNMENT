# Cloud and Deployment Recommendation

## Container deployment versus virtual-machine deployment

| Option | Strengths | Limitations | Fit |
|---|---|---|---|
| Virtual machine | Familiar operating-system control and simple SQL Server lift-and-shift | Dedicated VM capacity, OS patching, slower scaling, and idle month-end cost | Suitable when strict VM control is required |
| Containers | Small deployment units, repeatable builds, fast scale-out, and scale-to-zero patterns | Requires container operations and image security processes | Preferred for the variable report workload |

**Recommendation:** Use containers on Azure Container Apps for the report service, with a private SQL Server 2025 managed or VM-based database service and Azure Blob Storage. Containers reduce idle compute and deployment friction while the database uses a separate capacity plan.

## Public, private and hybrid cloud

- **Public cloud:** Services run in a provider's shared infrastructure with strong isolation and flexible scaling.
- **Private cloud:** Dedicated infrastructure is managed for one organization.
- **Hybrid cloud:** Public and private environments are connected and share identity, network, or data workflows.

**Recommendation:** For this healthcare scenario, use public cloud with private networking and controlled service endpoints. This provides elasticity and managed security features while restricting report and database traffic. Hybrid cloud should be considered only if a legal or technical requirement keeps systems or records on premises.

Healthcare data requires encryption in transit and at rest, least-privilege identities, private endpoints, audit logs, regional residency controls, and retention policies. These controls apply regardless of public or hybrid placement.
