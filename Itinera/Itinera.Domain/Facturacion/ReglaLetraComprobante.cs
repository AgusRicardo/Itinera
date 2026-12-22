namespace Itinera.Domain.Facturacion;

/// <summary>
/// Qué letra de comprobante corresponde según la condición frente al IVA de quien emite (la agencia)
/// y la categoría de quien recibe (el cliente).
/// </summary>
public class ReglaLetraComprobante
{
    public static readonly IReadOnlyList<string> LetrasValidas = ["A", "B", "C", "E", "M"];

    public static readonly IReadOnlyList<string> CondicionesEmisor =
    [
        "IVA RESPONSABLE INSCRITO",
        "IVA EXENTO",
        "NO RESPONSABLE IVA",
        "RESPONSABLE MONOTRIBUTO",
        "MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO",
        "MONOTRIBUTISTA SOCIAL"
    ];

    private static readonly string[] CategoriasReceptor =
    [
        "Cliente del Exterior",
        "Consumidor Final",
        "IVA Liberado Ley 19.640",
        "IVA No Alcanzado",
        "Monotributista Social",
        "Monotributo Trab. Indep. Promovido",
        "Proveedor del Exterior",
        "Responsable Inscripto",
        "Responsable Monotributo",
        "Sujeto Exento",
        "Sujeto No Categorizado"
    ];

    /// <summary>Una letra por cada categoría de receptor, en el orden de <see cref="CategoriasReceptor"/>.</summary>
    private static readonly string[] LetrasPorEmisor =
    [
        "EBBBAABAABB",
        "ECCCCCCCCCC",
        "ECCCCCCCCCC",
        "ECCCCCCCCCC",
        "ECCCCCCCCCC",
        "ECCCCCCCCCC"
    ];

    public int Id { get; private set; }
    public string Emisor { get; private set; }
    public string Receptor { get; private set; }
    public string Letra { get; private set; }
    public int EmpresaId { get; private set; }
    public bool Activo { get; private set; } = true;

    private ReglaLetraComprobante()
    {
    }

    public ReglaLetraComprobante(string emisor, string receptor, string letra, int empresaId)
    {
        if (empresaId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empresaId));

        EmpresaId = empresaId;
        Actualizar(emisor, receptor, letra);
    }

    /// <summary>Las que se cargan en cada agencia nueva; después las administra la agencia.</summary>
    public static IEnumerable<ReglaLetraComprobante> Predeterminadas(int empresaId)
        => CondicionesEmisor.SelectMany((emisor, fila) => CategoriasReceptor.Select((receptor, columna) =>
            new ReglaLetraComprobante(emisor, receptor, LetrasPorEmisor[fila][columna].ToString(), empresaId)));

    public void Actualizar(string emisor, string receptor, string letra)
    {
        if (string.IsNullOrWhiteSpace(emisor))
            throw new ArgumentException("La condición del emisor es obligatoria.", nameof(emisor));
        if (string.IsNullOrWhiteSpace(receptor))
            throw new ArgumentException("La categoría del receptor es obligatoria.", nameof(receptor));

        var letraNormalizada = letra?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!LetrasValidas.Contains(letraNormalizada))
            throw new ArgumentException($"La letra debe ser {string.Join(", ", LetrasValidas)}.", nameof(letra));

        Emisor = emisor.Trim();
        Receptor = receptor.Trim();
        Letra = letraNormalizada;
    }

    public void Desactivar() => Activo = false;
}
