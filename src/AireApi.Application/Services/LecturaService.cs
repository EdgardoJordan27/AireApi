using AireApi.Application.DTOs;
using AireApi.Application.Interfaces;
using AireApi.Domain.Entities;

namespace AireApi.Application.Services;

public class LecturaService : ILecturaService
{
    private readonly ILecturaRepository _lecturaRepository;
    private readonly ISensorRepository _sensorRepository;
    private readonly IAlertaService _alertaService;
    private readonly IClimaExternoService _climaService;

    public LecturaService(
        ILecturaRepository lecturaRepository,
        ISensorRepository sensorRepository,
        IAlertaService alertaService,
        IClimaExternoService climaService)
    {
        _lecturaRepository = lecturaRepository;
        _sensorRepository = sensorRepository;
        _alertaService = alertaService;
        _climaService = climaService;
    }

    public async Task<LecturaResponseDto> RegistrarLecturaAsync(RegistrarLecturaDto dto)
    {
        var sensor = await _sensorRepository.ObtenerPorIdAsync(dto.SensorId)
            ?? throw new KeyNotFoundException($"No existe un sensor con Id {dto.SensorId}.");

        var lectura = new LecturaAire
        {
            SensorId = dto.SensorId,
            PM2_5 = dto.PM2_5,
            PM10 = dto.PM10,
            CO2 = dto.CO2,
            FechaHora = dto.FechaHora == default ? DateTime.UtcNow : dto.FechaHora
        };

        var guardada = await _lecturaRepository.AgregarAsync(lectura);
        await _alertaService.EvaluarYGenerarAlertasAsync(guardada);

        return MapToResponse(guardada);
    }

    public async Task<IEnumerable<LecturaResponseDto>> ObtenerLecturasAsync(FiltroLecturaDto filtro)
    {
        var lecturas = await _lecturaRepository.ObtenerFiltradoAsync(filtro);
        return lecturas.Select(MapToResponse);
    }

    public async Task<LecturaEnriquecidaDto> ObtenerLecturaEnriquecidaAsync(int lecturaId)
    {
        var lectura = await _lecturaRepository.ObtenerPorIdAsync(lecturaId)
            ?? throw new KeyNotFoundException($"No existe una lectura con Id {lecturaId}.");

        var ubicacion = lectura.Sensor?.Ubicacion ?? string.Empty;
        var clima = await _climaService.ObtenerDatosClimaAsync(ubicacion);

        return new LecturaEnriquecidaDto(
            lectura.Id,
            lectura.SensorId,
            lectura.PM2_5,
            lectura.PM10,
            lectura.CO2,
            lectura.FechaHora,
            clima?.Temperatura,
            clima?.Humedad,
            clima?.Descripcion
        );
    }

    private static LecturaResponseDto MapToResponse(LecturaAire l) =>
        new(l.Id, l.SensorId, l.PM2_5, l.PM10, l.CO2, l.FechaHora);
}
