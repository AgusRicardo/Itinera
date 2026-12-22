using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EmpresaEntidad = Itinera.Domain.Empresa.Empresa;

namespace Itinera.Infrastructure.Persistence.Configurations.Facturacion;

public sealed class PuntoVentaConfiguration : IEntityTypeConfiguration<PuntoVenta>
{
    public void Configure(EntityTypeBuilder<PuntoVenta> builder)
    {
        builder.ToTable("PuntosVenta");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Sistema)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x => x.Domicilio)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(x => x.NombreFantasia)
            .HasMaxLength(150);
        builder.Property(x => x.Actividad)
            .IsRequired()
            .HasMaxLength(200);
        builder.HasIndex(x => new { x.EmpresaId, x.Numero })
            .IsUnique()
            .HasFilter("\"Activo\"");
        builder.HasOne<EmpresaEntidad>()
            .WithMany()
            .HasForeignKey(x => x.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
