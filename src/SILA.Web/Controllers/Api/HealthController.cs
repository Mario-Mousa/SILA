using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Data;
using SILA.Web.Models.Api;

namespace SILA.Web.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/health")]
[Produces("application/json")]
public sealed class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        ApplicationDbContext context,
        IWebHostEnvironment environment,
        ILogger<HealthController> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// Returns live application and SQL Server database connectivity status.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Get()
    {
        bool canConnect;
        try
        {
            canConnect = await _context.Database.CanConnectAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Health check could not reach the database.");
            canConnect = false;
        }

        var payload = new HealthStatusDto(
            Status: canConnect ? "Healthy" : "Degraded",
            Database: canConnect ? "Connected" : "Unavailable",
            TimestampUtc: DateTime.UtcNow,
            Environment: _environment.EnvironmentName);

        return canConnect
            ? Ok(payload)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, payload);
    }
}
