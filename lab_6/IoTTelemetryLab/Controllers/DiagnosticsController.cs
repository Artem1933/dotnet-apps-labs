using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IoTTelemetryLab.Security;

namespace IoTTelemetryLab.Controllers;

[Authorize(Roles = Roles.Admin)]
[ApiController]
[Route("api/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    [HttpGet("error")]
    public IActionResult ThrowError()
        => throw new InvalidOperationException("Тестовий виняток для перевірки глобального обробника.");
}
