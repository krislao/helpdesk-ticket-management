using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SystemController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public SystemController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    // GET: /api/system
    [HttpGet]
    public IActionResult GetSystemInfo()
    {
        return Ok(new
        {
            Application = "HelpDesk API",
            Environment = _environment.EnvironmentName,
            Status = "Running",
            Timestamp = DateTimeOffset.UtcNow
        });
    }

    // GET: /api/system/ping
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new
        {
            Message = "HelpDesk API is responding",
            Timestamp = DateTimeOffset.UtcNow
        });
    }

    // GET: /api/system/echo/hello
    [HttpGet("echo/{message}")]
    public IActionResult Echo(string message)
    {
        return Ok(new
        {
            Message = message
        });
    }
}
