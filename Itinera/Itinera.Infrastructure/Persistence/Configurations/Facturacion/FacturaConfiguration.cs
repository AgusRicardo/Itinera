using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Itinera.Infrastructure.Persistence.Configurations.Facturacion;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Numero)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.ImporteTotal)
               .HasPrecision(18, 2);
        builder.Property(x => x.SaldoPendiente)
               .HasPrecision(18, 2);
        builder.Property(x => x.CotizacionEmision)
               .HasPrecision(18, 2);
        builder.HasIndex(x => new { x.EmpresaId, x.Numero })
               .IsUnique();
        builder.Ignore(x => x.Estado);

        builder.Property(x => x.Letra)
               .HasMaxLength(1);
        builder.Property(x => x.CondicionIvaEmisor)
               .HasMaxLength(150);
        builder.Property(x => x.CategoriaIvaReceptor)
               .HasMaxLength(100);
        builder.Property(x => x.DocumentoReceptor)
               .HasMaxLength(11);
        builder.HasOne(x => x.PuntoVenta)
               .WithMany()
               .HasForeignKey(x => x.PuntoVentaId)
               .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.EmpresaId, x.PuntoVentaId, x.Letra, x.NumeroComprobante })
               .IsUnique()
               .HasFilter("\"NumeroComprobante\" IS NOT NULL");

        builder.HasOne(x => x.EstadoFacturaCatalogo)
               .WithMany()
               .HasForeignKey(x => x.EstadoFacturaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Propuesta)
               .WithMany(x => x.Facturas)
               .HasForeignKey(x => x.PropuestaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Detalles)
               .WithOne(x => x.Factura)
               .HasForeignKey(x => x.FacturaId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Pagos)
               .WithOne(x => x.Factura)
               .HasForeignKey(x => x.FacturaId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
