using Itinera.Security.Domain;
using Xunit;

namespace Itinera.UnitTests.Seguridad;

public sealed class GrupoUsuariosTests
{
    [Fact]
    public void Renombrar_quita_los_espacios_de_los_extremos()
    {
        var grupo = new GrupoUsuarios("Ventas");

        grupo.Renombrar("  Ventas mayoristas ");

        Assert.Equal("Ventas mayoristas", grupo.Nombre);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Renombrar_exige_un_nombre(string nombre)
    {
        var grupo = new GrupoUsuarios("Ventas");

        Assert.Throws<ArgumentException>(() => grupo.Renombrar(nombre));
        Assert.Equal("Ventas", grupo.Nombre);
    }

    [Fact]
    public void Renombrar_respeta_el_largo_maximo()
    {
        var grupo = new GrupoUsuarios("Ventas");

        Assert.Throws<ArgumentException>(() => grupo.Renombrar(new string('a', UsuarioComponent.LargoMaximoNombre + 1)));
    }
}
