namespace Itinera.Domain.Facturacion;

/// <summary>Punto de venta habilitado en ARCA desde el que la agencia emite sus comprobantes.</summary>
public class PuntoVenta
{
    public const int NumeroMaximo = 99_999;

    public int Id { get; private set; }

    /// <summary>Número que asigna ARCA; va adelante del número de cada comprobante (0001-00000123).</summary>
    public int Numero { get; private set; }

    /// <summary>Sistema de facturación con que se dio de alta en ARCA (web service, comprobantes en línea…).</summary>
    public string Sistema { get; private set; }
    public string Domicilio { get; private set; }
    public string? NombreFantasia { get; private set; }
    public string Actividad { get; private set; }
    public int EmpresaId { get; private set; }
    public bool Activo { get; private set; } = true;

    private PuntoVenta()
    {
    }

    public PuntoVenta(
        int numero,
        string sistema,
        string domicilio,
        string? nombreFantasia,
        string actividad,
        int empresaId)
    {
        if (empresaId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empresaId));

        EmpresaId = empresaId;
        Actualizar(numero, sistema, domicilio, nombreFantasia, actividad);
    }

    public void Actualizar(int numero, string sistema, string domicilio, string? nombreFantasia, string actividad)
    {
        if (numero is < 1 or > NumeroMaximo)
            throw new ArgumentOutOfRangeException(nameof(numero), $"El número de punto de venta va de 1 a {NumeroMaximo}.");

        Numero = numero;
        Sistema = Obligatorio(sistema, nameof(sistema), "El sistema es obligatorio.");
        Domicilio = Obligatorio(domicilio, nameof(domicilio), "El domicilio es obligatorio.");
        Actividad = Obligatorio(actividad, nameof(actividad), "La actividad es obligatoria.");
        NombreFantasia = string.IsNullOrWhiteSpace(nombreFantasia) ? null : nombreFantasia.Trim();
    }

    public void Desactivar() => Activo = false;

    private static string Obligatorio(string valor, string campo, string mensaje)
        => string.IsNullOrWhiteSpace(valor) ? throw new ArgumentException(mensaje, campo) : valor.Trim();
}
