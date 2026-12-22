using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EmpresaEntidad = Itinera.Domain.Empresa.Empresa;

namespace Itinera.Infrastructure.Persistence.Configurations.Facturacion;

public sealed class CategoriaIvaConfiguration : IEntityTypeConfiguration<CategoriaIva>
{
    public void Configure(EntityTypeBuilder<CategoriaIva> builder)
    {
        builder.ToTable("CategoriasIva");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x => x.Abreviatura)
            .IsRequired()
            .HasMaxLength(20);
        builder.Property(x => x.LetraComprobante)
            .IsRequired()
            .HasMaxLength(1);
        builder.HasIndex(x => new { x.EmpresaId, x.CodigoArca })
            .IsUnique()
            .HasFilter("\"Activo\"");
        builder.HasOne<EmpresaEntidad>()
            .WithMany()
            .HasForeignKey(x => x.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
