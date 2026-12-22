using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EmpresaEntidad = Itinera.Domain.Empresa.Empresa;

namespace Itinera.Infrastructure.Persistence.Configurations.Facturacion;

public sealed class ReglaLetraComprobanteConfiguration : IEntityTypeConfiguration<ReglaLetraComprobante>
{
    public void Configure(EntityTypeBuilder<ReglaLetraComprobante> builder)
    {
        builder.ToTable("ReglasLetraComprobante");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Emisor)
            .IsRequired()
            .HasMaxLength(150);
        builder.Property(x => x.Receptor)
            .IsRequired()
            .HasMaxLength(150);
        builder.Property(x => x.Letra)
            .IsRequired()
            .HasMaxLength(1);
        builder.HasIndex(x => new { x.EmpresaId, x.Emisor, x.Receptor })
            .IsUnique()
            .HasFilter("\"Activo\"");
        builder.HasOne<EmpresaEntidad>()
            .WithMany()
            .HasForeignKey(x => x.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
