using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IoTTelemetryLab.Controllers;

[Authorize]
[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly ITelemetryRepository _repository;

    public StatsController(ITelemetryRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("axes")]
    public async Task<ActionResult<List<AxisMaximum>>> GetAxes(CancellationToken ct)
        => await _repository.GetAxisMaximumsAsync(ct);
}
