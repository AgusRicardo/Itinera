using Itinera.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Itinera.Infrastructure.Persistence.Configurations.Dominio;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasBaseType<Itinera.Domain.Common.Persona>();

        builder.HasMany(x => x.Propuestas)
               .WithOne(x => x.Cliente);

        builder.Property(x => x.NumeroDocumento)
               .HasMaxLength(11);

        builder.HasOne(x => x.CategoriaIva)
               .WithMany()
               .HasForeignKey(x => x.CategoriaIvaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
