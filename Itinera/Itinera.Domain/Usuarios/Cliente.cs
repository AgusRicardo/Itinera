using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Itinera.Domain.Propuestas;

namespace Itinera.Domain.Usuarios;

public class Cliente : Persona
{
    public List<Propuesta> Propuestas { get; private set; } = new();
    public List<EmpresaCliente> Empresas { get; private set; } = new();

    /// <summary>Vacía en los clientes cargados antes de pedir la condición frente al IVA.</summary>
    public int? CategoriaIvaId { get; private set; }
    public CategoriaIva? CategoriaIva { get; private set; }

    /// <summary>CUIT o DNI según la categoría, solo con números.</summary>
    public string? NumeroDocumento { get; private set; }

    private Cliente()
    {
    }

    public Cliente(
        string nombre,
        string apellido,
        string email,
        string telefono
    ) : base(nombre, apellido, email, telefono)
    {
    }

    public void AsignarCondicionFiscal(CategoriaIva categoria, string numeroDocumento)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        NumeroDocumento = DocumentoFiscal.Normalizar(categoria.TipoDocumento, numeroDocumento);
        CategoriaIva = categoria;
        CategoriaIvaId = categoria.Id;
    }

    public void AsociarPropuesta(Propuesta propuesta)
    {
        Propuestas.Add(propuesta);
    }
}
