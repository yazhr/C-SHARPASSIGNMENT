namespace HealthcareReporting.Data;

public sealed class ApplicationDbContext
{
    public string ConnectionString { get; }

    public ApplicationDbContext(IConfiguration configuration)
    {
        ConnectionString = configuration.GetConnectionString("HealthcareDatabase")
            ?? throw new InvalidOperationException("HealthcareDatabase connection string is missing.");
    }
}
