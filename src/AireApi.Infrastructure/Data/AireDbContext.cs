using AireApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AireApi.Infrastructure.Data;

public class AireDbContext : DbContext
{
    public AireDbContext(DbContextOptions<AireDbContext> options) : base(options) { }

    public DbSet<SensorCalidadAire> Sensores => Set<SensorCalidadAire>();
    public DbSet<LecturaAire> Lecturas => Set<LecturaAire>();
    public DbSet<AlertaAire> Alertas => Set<AlertaAire>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SensorCalidadAire>(e =>
        {
            e.ToTable("sensores_calidad_aire");
            e.HasKey(s => s.Id);
            e.Property(s => s.Ubicacion).IsRequired().HasMaxLength(200);
            e.Property(s => s.TipoGas).IsRequired().HasMaxLength(100);
            e.Property(s => s.Estado).HasMaxLength(50).HasDefaultValue("activo");
        });

        modelBuilder.Entity<LecturaAire>(e =>
        {
            e.ToTable("lecturas_aire");
            e.HasKey(l => l.Id);
            e.Property(l => l.PM2_5).HasColumnType("double");
            e.Property(l => l.PM10).HasColumnType("double");
            e.Property(l => l.CO2).HasColumnType("double");
            e.HasOne(l => l.Sensor)
                .WithMany(s => s.Lecturas)
                .HasForeignKey(l => l.SensorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AlertaAire>(e =>
        {
            e.ToTable("alertas_aire");
            e.HasKey(a => a.Id);
            e.Property(a => a.Nivel).IsRequired().HasMaxLength(50);
            e.Property(a => a.Mensaje).IsRequired().HasMaxLength(500);
            e.HasOne(a => a.Sensor)
                .WithMany(s => s.Alertas)
                .HasForeignKey(a => a.SensorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
