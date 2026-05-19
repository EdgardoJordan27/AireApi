using AireApi.Application.DTOs;
using AireApi.Application.Interfaces;
using AireApi.Domain.Entities;
using AireApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AireApi.Infrastructure.Repositories;

public class SensorRepository : ISensorRepository
{
    private readonly AireDbContext _context;

    public SensorRepository(AireDbContext context) => _context = context;

    public async Task<SensorCalidadAire?> ObtenerPorIdAsync(int id) =>
        await _context.Sensores.FindAsync(id);

    public async Task<IEnumerable<SensorCalidadAire>> ObtenerTodosAsync() =>
        await _context.Sensores.ToListAsync();

    public async Task<SensorCalidadAire> AgregarAsync(SensorCalidadAire sensor)
    {
        _context.Sensores.Add(sensor);
        await _context.SaveChangesAsync();
        return sensor;
    }
}

public class LecturaRepository : ILecturaRepository
{
    private readonly AireDbContext _context;

    public LecturaRepository(AireDbContext context) => _context = context;

    public async Task<LecturaAire> AgregarAsync(LecturaAire lectura)
    {
        _context.Lecturas.Add(lectura);
        await _context.SaveChangesAsync();
        return lectura;
    }

    public async Task<LecturaAire?> ObtenerPorIdAsync(int id) =>
        await _context.Lecturas.Include(l => l.Sensor).FirstOrDefaultAsync(l => l.Id == id);

    public async Task<IEnumerable<LecturaAire>> ObtenerFiltradoAsync(FiltroLecturaDto filtro)
    {
        var query = _context.Lecturas.AsQueryable();

        if (filtro.SensorId.HasValue)
            query = query.Where(l => l.SensorId == filtro.SensorId.Value);

        if (filtro.FechaDesde.HasValue)
            query = query.Where(l => l.FechaHora >= filtro.FechaDesde.Value);

        if (filtro.FechaHasta.HasValue)
            query = query.Where(l => l.FechaHora <= filtro.FechaHasta.Value);

        if (!string.IsNullOrWhiteSpace(filtro.Contaminante))
        {
            query = filtro.Contaminante.ToLower() switch
            {
                "pm2_5" => query.Where(l => l.PM2_5 > 0),
                "pm10"  => query.Where(l => l.PM10 > 0),
                "co2"   => query.Where(l => l.CO2 > 0),
                _       => query
            };
        }

        return await query.OrderByDescending(l => l.FechaHora).ToListAsync();
    }
}

public class AlertaRepository : IAlertaRepository
{
    private readonly AireDbContext _context;

    public AlertaRepository(AireDbContext context) => _context = context;

    public async Task<AlertaAire> AgregarAsync(AlertaAire alerta)
    {
        _context.Alertas.Add(alerta);
        await _context.SaveChangesAsync();
        return alerta;
    }

    public async Task<IEnumerable<AlertaAire>> ObtenerPorSensorAsync(int sensorId) =>
        await _context.Alertas
            .Where(a => a.SensorId == sensorId)
            .OrderByDescending(a => a.FechaHora)
            .ToListAsync();
}
