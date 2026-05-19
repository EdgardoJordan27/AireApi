using System.Text;
using System.Text.Json;

namespace AireApi.API.Middleware;

public class ValidacionLecturaMiddleware
{
    private readonly RequestDelegate _next;

    public ValidacionLecturaMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Method == HttpMethods.Post &&
            context.Request.Path.StartsWithSegments("/api/lecturas"))
        {
            context.Request.EnableBuffering();
            var body = await new StreamReader(context.Request.Body, Encoding.UTF8).ReadToEndAsync();
            context.Request.Body.Position = 0;

            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                var camposNegativos = new List<string>();

                if (root.TryGetProperty("pM2_5", out var pm25) && pm25.GetDouble() < 0)
                    camposNegativos.Add("PM2_5");

                if (root.TryGetProperty("pM10", out var pm10) && pm10.GetDouble() < 0)
                    camposNegativos.Add("PM10");

                if (root.TryGetProperty("cO2", out var co2) && co2.GetDouble() < 0)
                    camposNegativos.Add("CO2");

                if (camposNegativos.Count > 0)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/json";
                    var error = JsonSerializer.Serialize(new
                    {
                        mensaje = "Los valores de los contaminantes no pueden ser negativos.",
                        campos = camposNegativos
                    });
                    await context.Response.WriteAsync(error);
                    return;
                }
            }
            catch
            {
                // Si no se puede parsear el cuerpo se deja pasar para que el framework lo maneje
            }
        }

        await _next(context);
    }
}
