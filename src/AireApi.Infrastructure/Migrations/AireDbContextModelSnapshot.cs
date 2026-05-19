using AireApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace AireApi.Infrastructure.Migrations;

[DbContext(typeof(AireDbContext))]
partial class AireDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "9.0.5")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        MySqlModelBuilderExtensions.AutoIncrementColumns(modelBuilder);

        modelBuilder.Entity("AireApi.Domain.Entities.AlertaAire", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));
            b.Property<DateTime>("FechaHora").HasColumnType("datetime(6)");
            b.Property<string>("Mensaje").IsRequired().HasMaxLength(500).HasColumnType("varchar(500)");
            b.Property<string>("Nivel").IsRequired().HasMaxLength(50).HasColumnType("varchar(50)");
            b.Property<int>("SensorId").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex(new[] { "SensorId", "FechaHora" }, "idx_alertas_sensor_fecha");
            b.ToTable("alertas_aire");
        });

        modelBuilder.Entity("AireApi.Domain.Entities.LecturaAire", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));
            b.Property<double>("CO2").HasColumnType("double");
            b.Property<DateTime>("FechaHora").HasColumnType("datetime(6)");
            b.Property<double>("PM10").HasColumnType("double");
            b.Property<double>("PM2_5").HasColumnType("double");
            b.Property<int>("SensorId").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex(new[] { "SensorId", "FechaHora" }, "idx_lecturas_sensor_fecha");
            b.ToTable("lecturas_aire");
        });

        modelBuilder.Entity("AireApi.Domain.Entities.SensorCalidadAire", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Estado").IsRequired().HasMaxLength(50).HasDefaultValue("activo").HasColumnType("varchar(50)");
            b.Property<string>("TipoGas").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
            b.Property<string>("Ubicacion").IsRequired().HasMaxLength(200).HasColumnType("varchar(200)");
            b.HasKey("Id");
            b.ToTable("sensores_calidad_aire");
        });

        modelBuilder.Entity("AireApi.Domain.Entities.AlertaAire", b =>
        {
            b.HasOne("AireApi.Domain.Entities.SensorCalidadAire", "Sensor")
                .WithMany("Alertas").HasForeignKey("SensorId")
                .HasConstraintName("fk_alerta_sensor").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Sensor");
        });

        modelBuilder.Entity("AireApi.Domain.Entities.LecturaAire", b =>
        {
            b.HasOne("AireApi.Domain.Entities.SensorCalidadAire", "Sensor")
                .WithMany("Lecturas").HasForeignKey("SensorId")
                .HasConstraintName("fk_lectura_sensor").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Sensor");
        });

        modelBuilder.Entity("AireApi.Domain.Entities.SensorCalidadAire", b =>
        {
            b.Navigation("Alertas");
            b.Navigation("Lecturas");
        });
#pragma warning restore 612, 618
    }
}
