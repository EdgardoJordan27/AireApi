namespace AireApi.Application.DTOs;

public record RegistrarLecturaDto(
    int SensorId,
    double PM2_5,
    double PM10,
    double CO2,
    DateTime FechaHora
);

public record LecturaResponseDto(
    int Id,
    int SensorId,
    double PM2_5,
    double PM10,
    double CO2,
    DateTime FechaHora
);

public record LecturaEnriquecidaDto(
    int Id,
    int SensorId,
    double PM2_5,
    double PM10,
    double CO2,
    DateTime FechaHora,
    double? TemperaturaExterna,
    double? HumedadExterna,
    string? DescripcionClima
);

public record AlertaResponseDto(
    int Id,
    int SensorId,
    string Nivel,
    string Mensaje,
    DateTime FechaHora
);

public record SensorDto(
    int Id,
    string Ubicacion,
    string TipoGas,
    string Estado
);

public record LoginDto(string Usuario, string Password);

public record TokenResponseDto(string Token, DateTime Expiracion);

public record FiltroLecturaDto(
    int? SensorId,
    DateTime? FechaDesde,
    DateTime? FechaHasta,
    string? Contaminante
);
