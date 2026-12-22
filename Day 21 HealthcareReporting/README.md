# Healthcare Reporting - Cloud and Containers

This project demonstrates a container-ready ASP.NET Core healthcare report service for Day 21.

## Run with Docker Compose

```powershell
cd "D:\HexaWare\C SHARP\Day 21 HealthcareReporting"
docker compose up --build
```

Open:

- Health: http://localhost:8080/health
- Generate report: POST http://localhost:8080/api/reports?year=2026&month=12

## Stop the containers

```powershell
docker compose down
```

The SQL Server container uses a development password and should be replaced by a secret-managed credential outside local development.

## Documentation

- [architecture.md](docs/architecture.md)
- [cloud-recommendation.md](docs/cloud-recommendation.md)
- [cloud-cost-analysis.md](docs/cloud-cost-analysis.md)
