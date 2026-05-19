using System.Text.Json;
using AireApi.Application.Interfaces;

namespace AireApi.Infrastructure.ExternalServices;

public class ClimaExternoService : IClimaExternoService
{
    private readonly HttpClient _httpClient;

    // Coordenadas aproximadas para ubicaciones conocidas de la planta
    private static readonly Dictionary<string, (double Lat, double Lon)> _coordenadasPlanta = new(StringComparer.OrdinalIgnoreCase)
    {
        ["zona norte"]   = (13.8, -89.2),
        ["zona sur"]     = (13.5, -89.2),
        ["zona este"]    = (13.7, -88.9),
        ["zona oeste"]   = (13.7, -89.4),
        ["principal"]    = (13.7, -89.2),
    };

    private static readonly (double Lat, double Lon) _defaultCoords = (13.6929, -89.2182);

    public ClimaExternoService(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<DatosClimaDto?> ObtenerDatosClimaAsync(string ubicacion)
    {
        try
        {
            var (lat, lon) = ResolverCoordenadas(ubicacion);

            var url = $"https://api.open-meteo.com/v1/forecast" +
                      $"?latitude={lat}&longitude={lon}" +
                      $"&current=temperature_2m,relative_humidity_2m,weathercode" +
                      $"&timezone=America/El_Salvador";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var current = doc.RootElement.GetProperty("current");
            var temperatura = current.GetProperty("temperature_2m").GetDouble();
            var humedad = current.GetProperty("relative_humidity_2m").GetDouble();
            var weatherCode = current.GetProperty("weathercode").GetInt32();

            return new DatosClimaDto(temperatura, humedad, InterpretarCodigoClima(weatherCode));
        }
        catch
        {
            return null;
        }
    }

    private static (double Lat, double Lon) ResolverCoordenadas(string ubicacion)
    {
        foreach (var key in _coordenadasPlanta.Keys)
        {
            if (ubicacion.Contains(key, StringComparison.OrdinalIgnoreCase))
                return _coordenadasPlanta[key];
        }
        return _defaultCoords;
    }

    private static string InterpretarCodigoClima(int codigo) => codigo switch
    {
        0              => "Cielo despejado",
        1 or 2 or 3    => "Parcialmente nublado",
        45 or 48       => "Niebla",
        51 or 53 or 55 => "Llovizna",
        61 or 63 or 65 => "Lluvia",
        71 or 73 or 75 => "Nieve",
        80 or 81 or 82 => "Chubascos",
        95             => "Tormenta",
        _              => "Condicion desconocida"
    };
}
