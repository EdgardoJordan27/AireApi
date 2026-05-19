using AireApi.Application.DTOs;
using AireApi.Domain.Entities;

namespace AireApi.Application.Interfaces;

public interface ILecturaService
{
    Task<LecturaResponseDto> RegistrarLecturaAsync(RegistrarLecturaDto dto);
    Task<IEnumerable<LecturaResponseDto>> ObtenerLecturasAsync(FiltroLecturaDto filtro);
    Task<LecturaEnriquecidaDto> ObtenerLecturaEnriquecidaAsync(int lecturaId);
}

public interface IAlertaService
{
    Task<IEnumerable<AlertaResponseDto>> ObtenerAlertasPorSensorAsync(int sensorId);
    Task<IEnumerable<AlertaAire>> EvaluarYGenerarAlertasAsync(LecturaAire lectura);
}

public interface ISensorRepository
{
    Task<SensorCalidadAire?> ObtenerPorIdAsync(int id);
    Task<IEnumerable<SensorCalidadAire>> ObtenerTodosAsync();
    Task<SensorCalidadAire> AgregarAsync(SensorCalidadAire sensor);
}

public interface ILecturaRepository
{
    Task<LecturaAire> AgregarAsync(LecturaAire lectura);
    Task<IEnumerable<LecturaAire>> ObtenerFiltradoAsync(FiltroLecturaDto filtro);
    Task<LecturaAire?> ObtenerPorIdAsync(int id);
}

public interface IAlertaRepository
{
    Task<AlertaAire> AgregarAsync(AlertaAire alerta);
    Task<IEnumerable<AlertaAire>> ObtenerPorSensorAsync(int sensorId);
}

public interface IClimaExternoService
{
    Task<DatosClimaDto?> ObtenerDatosClimaAsync(string ubicacion);
}

public record DatosClimaDto(double Temperatura, double Humedad, string Descripcion);

public interface IJwtService
{
    string GenerarToken(string usuario, string rol);
}
