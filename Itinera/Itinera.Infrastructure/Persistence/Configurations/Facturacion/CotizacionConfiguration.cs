using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EmpresaEntidad = Itinera.Domain.Empresa.Empresa;

namespace Itinera.Infrastructure.Persistence.Configurations.Facturacion;

public sealed class CotizacionConfiguration : IEntityTypeConfiguration<Cotizacion>
{
    public void Configure(EntityTypeBuilder<Cotizacion> builder)
    {
        builder.ToTable("Cotizaciones");
        builder.HasKey(cotizacion => cotizacion.Id);
        builder.Property(cotizacion => cotizacion.Valor)
            .HasPrecision(18, 2);
        builder.Property(cotizacion => cotizacion.RegistradoPor)
            .HasMaxLength(150);
        builder.HasIndex(cotizacion => new { cotizacion.EmpresaId, cotizacion.Fecha, cotizacion.FechaRegistro });
        builder.HasOne<EmpresaEntidad>()
            .WithMany()
            .HasForeignKey(cotizacion => cotizacion.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
