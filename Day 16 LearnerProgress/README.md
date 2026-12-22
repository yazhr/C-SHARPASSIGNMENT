# Day 16 – Learner Progress

A .NET 10 console sample comparing asynchronous ADO.NET and EF Core 10 for learner progress and enrolments.

## Run

1. Install the .NET 10 SDK and have SQL Server or LocalDB available.
2. Optionally set `LEARNERPROGRESS_SQLSERVER_CONNECTION` to your SQL Server connection string. If unset, the app uses `(localdb)\\MSSQLLocalDB` and creates/updates the `LearnerProgress` database.
3. Run `dotnet run` from this project directory.

At startup the app applies the checked-in migration, inserts sample rows only when the Learners table is empty, demonstrates repository CRUD, prints EF Core and ADO.NET SQL, reproduces lazy-loading N+1 queries, then displays Include/projection fixes and basic query timings. SQL command logs are enabled so the extra lazy-loading commands are inspectable.

See [COMPARISON.md](COMPARISON.md) for the ADO.NET-versus-EF Core comparison and [Migrations/InitialLearnerProgress.sql](Migrations/InitialLearnerProgress.sql) for the schema script.
