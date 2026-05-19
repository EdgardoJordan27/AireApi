using AireApi.Application.DTOs;
using AireApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AireApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AlertasController : ControllerBase
{
    private readonly IAlertaService _alertaService;

    public AlertasController(IAlertaService alertaService) =>
        _alertaService = alertaService;

    /// <summary>
    /// Obtiene todas las alertas generadas para un sensor especifico.
    /// </summary>
    [HttpGet("sensor/{sensorId}")]
    [ProducesResponseType(typeof(IEnumerable<AlertaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerPorSensor(int sensorId)
    {
        var alertas = await _alertaService.ObtenerAlertasPorSensorAsync(sensorId);
        return Ok(alertas);
    }
}
