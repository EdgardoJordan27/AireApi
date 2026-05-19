namespace AireApi.Domain.Entities;

public class LecturaAire
{
    public int Id { get; set; }
    public int SensorId { get; set; }
    public double PM2_5 { get; set; }
    public double PM10 { get; set; }
    public double CO2 { get; set; }
    public DateTime FechaHora { get; set; }

    public SensorCalidadAire Sensor { get; set; } = null!;
}
