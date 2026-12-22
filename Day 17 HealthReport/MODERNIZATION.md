# Healthcare reporting modernization

## Adopted features

| Feature | Use in this module | Reason |
|---|---|---|
| `field` keyword (C# 14) | Validated `PatientRecord` properties | Keeps validation next to the property without separately declared backing fields. |
| Extension members (C# 14) | `PatientCount` and `TotalCost` on `HealthReport` | Places derived report values on the reporting abstraction without adding mutable state to it. |
| Null-conditional assignment (C# 14) | `audit?.LastGeneratedAt = generatedAt` | Records audit data when supplied without branching; a missing optional audit sink remains a no-op. |
| Collection expressions | List initialization and sample patient data use `[]` / `[...]` | Makes collection creation concise while retaining target-typed collection semantics. |
| Partial constructors (C# 14) | The `HealthReport` constructor declaration and implementation live in separate partial declarations | Separates the public type declaration from initialization, a useful seam for generated or platform-specific code. |
| Lambda parameter modifiers (C# 14) | `(in patient) => ...` targets the `PatientFilter` delegate | Shows the C# 14 omitted-type form while preserving the delegate's readonly-by-reference contract. |

## Intentionally not adopted

| Feature or alternative | Decision |
|---|---|
| Partial events | Not used; a partial constructor is the smaller fit for the report's initialization concern. |
| Unbound generic `nameof` and implicit span conversions | Not used because the report has no generic diagnostic or span-processing need; adopting them would add no clarity here. |
| Permissive CSV recovery | Rejected: malformed rows fail with a line-specific error instead of silently producing an incomplete healthcare summary. |
| Full CSV quoting/escaping support | Not implemented in the small file-based demonstration; use a CSV library for production input. |

## File-based CSV application

The standalone script reads the expected `PatientId,PatientName,Condition,Cost` header, validates each row and cost, then prints patient count, total, and average. The included CSV contains synthetic sample data only.

From the repository directory, run:

```powershell
dotnet run --file FileBasedApp\health-report.cs -- FileBasedApp\patients.csv
```

A file-based app is convenient for a small one-file utility: the SDK compiles and runs the source without a hand-authored project. It is not a replacement for a project when the application needs a maintained dependency graph, multiple source files, stable project configuration, IDE/solution organization, or a full CSV parser. Input paths are resolved relative to the current working directory. This example intentionally supports only unquoted comma-separated fields, requires a fixed header/order, and loads the entire file into memory.

## Grow the script into a project

The .NET SDK can scaffold a project from the script and translate supported file-based directives:

```powershell
dotnet project convert FileBasedApp\health-report.cs --output FileBasedApp\HealthReport.Cli
dotnet run --project FileBasedApp\HealthReport.Cli\health-report.csproj -- FileBasedApp\patients.csv
```

The converted directory is intentionally excluded from the main reporting project's compile glob so the script does not introduce a second entry point into that project. The conversion preserves a starting point, not production readiness: review its project files and handle external content, dependencies, and deployment configuration explicitly.

## AI-generated refactoring suggestion review

| Suggested change | Decision | Reason |
|---|---|---|
| Replace explicit property backing fields with validated `field` accessors. | Accept | Validation stays local to each property and avoids redundant storage declarations. |
| Add extension properties for common report aggregates. | Accept | Aggregates are derived views; extension members keep the report model focused on data and core behavior. |
| Use collection expressions for the internal list and sample records. | Accept | The target types are clear at each use, making the initial collection values easier to scan. |
| Use null-conditional assignment for optional audit state. | Accept | The audit sink is optional and its absence should not prevent summary creation. |
| Split initialization into a partial constructor. | Accept | Demonstrates a practical separation point while keeping construction behavior explicit. |
| Use an `in` filter lambda with an omitted parameter type. | Accept | It matches the custom delegate contract and demonstrates C# 14 lambda modifier inference. |
| Swallow malformed CSV rows and continue with the rest. | Reject | Silent row loss can make totals look valid while being incomplete; fail with the input line number instead. |
| Put CSV parsing, reporting rules, and console output into the `HealthReport` model. | Reject | It couples I/O to the report abstraction; the script remains a separate command-line adapter. |
