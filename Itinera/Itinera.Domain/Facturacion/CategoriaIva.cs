using Itinera.Domain.Common;

namespace Itinera.Domain.Facturacion;

/// <summary>
/// Condición frente al IVA de quien recibe la factura, con su código de ARCA y la letra del
/// comprobante que le corresponde cuando lo emite un responsable inscripto.
/// </summary>
public class CategoriaIva
{
    /// <summary>Letras de comprobante que puede emitir un responsable inscripto.</summary>
    public static readonly IReadOnlyList<string> LetrasValidas = ["A", "B", "E", "M"];

    public int Id { get; private set; }
    public int CodigoArca { get; private set; }
    public string Nombre { get; private set; }
    public string Abreviatura { get; private set; }
    public string LetraComprobante { get; private set; }

    /// <summary>El documento que se le pide al cliente de esta categoría.</summary>
    public TipoDocumento TipoDocumento { get; private set; }
    public int EmpresaId { get; private set; }
    public bool Activo { get; private set; } = true;

    private CategoriaIva()
    {
    }

    public CategoriaIva(
        int codigoArca,
        string nombre,
        string abreviatura,
        string letraComprobante,
        TipoDocumento tipoDocumento,
        int empresaId)
    {
        if (empresaId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empresaId));

        EmpresaId = empresaId;
        Actualizar(codigoArca, nombre, abreviatura, letraComprobante, tipoDocumento);
    }

    /// <summary>Las que se cargan en cada agencia nueva; después las administra la agencia.</summary>
    public static IEnumerable<CategoriaIva> Predeterminadas(int empresaId) =>
    [
        new(1, "Responsable Inscripto", "R. Insc", "A", TipoDocumento.Cuit, empresaId),
        new(4, "Sujeto Exento", "Exento", "B", TipoDocumento.Cuit, empresaId),
        new(5, "Consumidor Final", "C. Final", "B", TipoDocumento.Dni, empresaId)
    ];

    public void Actualizar(
        int codigoArca,
        string nombre,
        string abreviatura,
        string letraComprobante,
        TipoDocumento tipoDocumento)
    {
        if (!Enum.IsDefined(tipoDocumento))
            throw new ArgumentOutOfRangeException(nameof(tipoDocumento), "Elegí si se pide CUIT o DNI.");
        if (codigoArca <= 0)
            throw new ArgumentOutOfRangeException(nameof(codigoArca), "El código de ARCA debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
        if (string.IsNullOrWhiteSpace(abreviatura))
            throw new ArgumentException("La abreviatura es obligatoria.", nameof(abreviatura));

        var letra = letraComprobante?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!LetrasValidas.Contains(letra))
            throw new ArgumentException(
                $"La letra del comprobante debe ser {string.Join(", ", LetrasValidas)}.", nameof(letraComprobante));

        CodigoArca = codigoArca;
        Nombre = nombre.Trim();
        Abreviatura = abreviatura.Trim();
        LetraComprobante = letra;
        TipoDocumento = tipoDocumento;
    }

    public void Desactivar() => Activo = false;
}
