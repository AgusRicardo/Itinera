using System.Reflection;
using Itinera.Api.Controllers;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace Itinera.UnitTests.Seguridad;

public sealed class PermisosAtomicosTests
{
    private static readonly HashSet<string> Codigos = Permisos.Catalogo.Select(permiso => permiso.Codigo).ToHashSet();

    [Fact]
    public void Ningun_permiso_agrupa_varias_acciones()
        => Assert.DoesNotContain(Codigos, codigo => codigo.Contains("gestionar"));

    [Fact]
    public void Los_codigos_no_se_repiten()
        => Assert.Equal(Permisos.Catalogo.Count, Codigos.Count);

    [Fact]
    public void Cada_permiso_del_catalogo_protege_algo_de_la_api()
    {
        var exigidos = typeof(ApiController).Assembly.GetTypes()
            .SelectMany(tipo => tipo.GetCustomAttributes<AuthorizeAttribute>()
                .Concat(tipo.GetMethods().SelectMany(metodo => metodo.GetCustomAttributes<AuthorizeAttribute>())))
            .Select(atributo => atributo.Policy)
            .OfType<string>()
            .ToHashSet();

        Assert.Empty(exigidos.Except(Codigos));
        // Asignar otro empleado se valida dentro de la creación de la propuesta.
        Assert.Equal([Permisos.PropuestasAsignarEmpleado], Codigos.Except(exigidos));
    }

    [Fact]
    public void Un_permiso_general_se_convierte_en_sus_acciones()
        => Assert.Equal(
            [Permisos.ClientesCrear, Permisos.ClientesModificar, Permisos.ClientesCambiarEstado],
            EquivalenciasPermisos.Convertir(["clientes.gestionar", "clientes.ver"]));

    [Fact]
    public void Seguridad_sola_no_se_convierte_en_permisos_de_plataforma()
        => Assert.Empty(EquivalenciasPermisos.Convertir(["seguridad.gestionar"]));

    [Fact]
    public void Las_equivalencias_solo_entregan_permisos_del_catalogo()
    {
        var convertidos = EquivalenciasPermisos.Convertir(
        [
            "catalogos.gestionar", "catalogos.operativos.gestionar", "etiquetas.gestionar", "clientes.gestionar",
            "empleados.gestionar", "conceptos.gestionar", "seguridad.gestionar", "plataforma.empresas.gestionar",
            "plataforma.usuarios.gestionar", "plataforma.roles.gestionar", "plataforma.grupos.gestionar"
        ]);

        Assert.NotEmpty(convertidos);
        Assert.Empty(convertidos.Except(Codigos));
    }
}
