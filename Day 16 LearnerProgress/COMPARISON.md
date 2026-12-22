# ADO.NET and EF Core comparison

This console app runs the same learner/enrolment-count result through Microsoft.Data.SqlClient and EF Core 10 against SQL Server. Both implementations return learner ID, full name, and a count that includes learners with no enrolments.

## SQL shape

ADO.NET uses an explicit `LEFT JOIN`, `GROUP BY`, and `COUNT`. The command text is in `Data/AdoLearnerProgressReader.cs` and appears in the console output. EF Core's `Select` projection with `learner.Enrollments.Count()` generates SQL using a correlated count/subquery; call `ToQueryString()` output is printed before the demo. Both issue one server query for this count. Exact SQL formatting and query plans depend on the EF Core/provider version and database schema.

## Trade-offs

- **ADO.NET:** direct control over SQL, parameters, command behavior, and result reading; minimal ORM overhead. Mapping, connection/command lifecycle, and SQL maintenance are manual. The sample uses async `SqlConnection`/`SqlCommand`/`SqlDataReader` and cancellation tokens.
- **EF Core:** strongly typed LINQ, relationship mapping, change tracking for writes, and simpler composition; the provider translates queries and adds materialization/change-tracking overhead. `AsNoTracking()` is used for read-only results; CRUD uses tracked entities.
- The displayed timings are local measurements for five warmed-up executions, not a general performance claim. They include connection and client materialization costs; use representative data, repeated isolated runs, and database query plans for meaningful benchmarks.

## N+1 demonstration

The lazy-loading method first reads learners and then touches each virtual `Enrollments` navigation, causing one additional query per learner. SQL command logging makes those round trips visible. The `Include` version loads relationships with the initial query; the projection version asks the server only for the count and avoids loading enrollment entities. For the count-only use case, prefer the projection.

## Run and migration

Requires the .NET 10 SDK and a reachable SQL Server. By default the app uses LocalDB at `(localdb)\\MSSQLLocalDB`. Override it by setting `LEARNERPROGRESS_SQLSERVER_CONNECTION` to a valid SQL Server connection string. The application applies the checked-in EF migration at startup and inserts small sample data only when there are no learners. It logs generated EF SQL and runs demonstration add/update/delete operations.

The migration is represented by `Migrations/20261210150000_InitialLearnerProgress.cs`, its model snapshot, and the equivalent SQL script `Migrations/InitialLearnerProgress.sql`. The application applies the C# migration via `Database.MigrateAsync()`; do not separately execute the script against the same database unless you also manage the EF migration history.
