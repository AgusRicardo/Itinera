using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Itinera.Infrastructure.Persistence.Configurations.Facturacion;

public class MedioPagoConfiguration : IEntityTypeConfiguration<MedioPago>
{
    public void Configure(EntityTypeBuilder<MedioPago> builder)
    {
        builder.ToTable("MediosPago");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Descripcion)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasData(
            new { Id = 1, Descripcion = "Transferencia" },
            new { Id = 2, Descripcion = "Efectivo" });
    }
}
