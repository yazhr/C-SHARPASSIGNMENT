using HealthcareReporting.Models;
using HealthcareReporting.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareReporting.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController(ReportService reportService) : ControllerBase
{
    [HttpPost]
    public ActionResult<Report> Generate(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromBody] IReadOnlyCollection<PatientReport> patients)
    {
        try
        {
            Report report = reportService.Generate(new DateOnly(year, month, 1), patients);
            return Ok(report);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}
