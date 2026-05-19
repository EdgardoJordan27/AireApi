using AireApi.Application.DTOs;
using AireApi.Application.Interfaces;
using AireApi.Domain.Entities;

namespace AireApi.Application.Services;

public class AlertaService : IAlertaService
{
    private readonly IAlertaRepository _alertaRepository;

    public AlertaService(IAlertaRepository alertaRepository)
    {
        _alertaRepository = alertaRepository;
    }

    public async Task<IEnumerable<AlertaAire>> EvaluarYGenerarAlertasAsync(LecturaAire lectura)
    {
        var alertasGeneradas = new List<AlertaAire>();
        var (nivel, mensaje) = DeterminarNivelAlerta(lectura);

        if (nivel is null)
            return alertasGeneradas;

        var alerta = new AlertaAire
        {
            SensorId = lectura.SensorId,
            Nivel = nivel,
            Mensaje = mensaje!,
            FechaHora = DateTime.UtcNow
        };

        var guardada = await _alertaRepository.AgregarAsync(alerta);
        alertasGeneradas.Add(guardada);
        return alertasGeneradas;
    }

    public async Task<IEnumerable<AlertaResponseDto>> ObtenerAlertasPorSensorAsync(int sensorId)
    {
        var alertas = await _alertaRepository.ObtenerPorSensorAsync(sensorId);
        return alertas.Select(a => new AlertaResponseDto(a.Id, a.SensorId, a.Nivel, a.Mensaje, a.FechaHora));
    }

    private static (string? nivel, string? mensaje) DeterminarNivelAlerta(LecturaAire l)
    {
        if (l.CO2 > 5000 || l.PM2_5 > 250)
            return ("extrema", "Nivel de contaminacion extremadamente alto. Riesgo severo para la salud.");

        if (l.PM2_5 > 150 || l.PM10 > 200)
            return ("critica", "La calidad del aire es peligrosa. Se recomienda permanecer en interiores y usar mascarilla.");

        if (l.PM2_5 is > 50 and <= 150 || l.CO2 > 1000)
            return ("moderada", "La calidad del aire es poco saludable para grupos sensibles (ninos, adultos mayores, personas con enfermedades respiratorias).");

        if (l.PM2_5 is >= 25 and <= 50)
            return ("leve", "La calidad del aire es moderada, se recomienda reducir actividades al aire libre prolongadas.");

        return (null, null);
    }
}
