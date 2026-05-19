using AireApi.Application.DTOs;
using AireApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AireApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LecturasController : ControllerBase
{
    private readonly ILecturaService _lecturaService;

    public LecturasController(ILecturaService lecturaService) =>
        _lecturaService = lecturaService;

    /// <summary>
    /// Registra una nueva lectura de calidad del aire proveniente de un sensor.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(LecturaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarLecturaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var resultado = await _lecturaService.RegistrarLecturaAsync(dto);
            return CreatedAtAction(nameof(ObtenerEnriquecida), new { id = resultado.Id }, resultado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Consulta lecturas aplicando filtros opcionales por sensor, rango de fechas y tipo de contaminante.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LecturaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Consultar(
        [FromQuery] int? sensorId,
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] string? contaminante)
    {
        var filtro = new FiltroLecturaDto(sensorId, fechaDesde, fechaHasta, contaminante);
        var lecturas = await _lecturaService.ObtenerLecturasAsync(filtro);
        return Ok(lecturas);
    }

    /// <summary>
    /// Retorna una lectura enriquecida con datos de clima externo (temperatura, humedad, descripcion).
    /// </summary>
    [HttpGet("{id}/enriquecida")]
    [ProducesResponseType(typeof(LecturaEnriquecidaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerEnriquecida(int id)
    {
        try
        {
            var resultado = await _lecturaService.ObtenerLecturaEnriquecidaAsync(id);
            return Ok(resultado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}
