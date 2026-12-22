using HealthcareReporting.Data;
using HealthcareReporting.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ApplicationDbContext>();
builder.Services.AddScoped<ReportService>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
