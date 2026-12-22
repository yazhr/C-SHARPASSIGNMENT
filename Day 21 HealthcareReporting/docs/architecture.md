# Healthcare Reporting Architecture

The proposed Azure architecture separates report generation from managed data and monitoring services.

```mermaid
flowchart LR
    User[Authorized healthcare users] -->|HTTPS| APIM[Azure API Management]
    APIM --> ACA[Azure Container Apps<br/>report service]
    ACA -->|Private endpoint| SQL[SQL Server 2025<br/>Azure SQL Managed Instance or VM]
    ACA -->|Private endpoint| Blob[Azure Blob Storage<br/>report files]
    ACA -->|Metrics and logs| Monitor[Azure Monitor and Log Analytics]
    SQL --> Monitor
    Blob --> Monitor
```

## Components

- **Azure API Management**: HTTPS entry point, authentication, throttling, and API versioning.
- **Azure Container Apps**: Hosts the report-generation container and scales from zero or a small minimum to month-end demand.
- **SQL Server 2025**: Stores healthcare reporting data. Azure SQL Managed Instance is preferred when managed SQL behavior is required; a SQL Server 2025 VM can be used for a strict lift-and-shift or feature requirement.
- **Azure Blob Storage**: Stores generated reports as objects with private endpoints, encryption, retention, and lifecycle rules.
- **Azure Monitor and Log Analytics**: Collects container metrics, application traces, health events, and audit logs.
- **Virtual Network**: Keeps compute, SQL, storage, and monitoring access behind private endpoints where supported.
