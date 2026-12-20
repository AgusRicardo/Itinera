using Itinera.Domain.Common;

namespace Itinera.Domain.Facturacion;

/// <summary>Cuántos pesos vale un dólar en un día, según la agencia. Rige hasta que se cargue otra.</summary>
public class Cotizacion
{
    public int Id { get; private set; }
    public int EmpresaId { get; private set; }
    public DateOnly Fecha { get; private set; }
    public decimal Valor { get; private set; }

    private Cotizacion()
    {
    }

    public Cotizacion(int empresaId, DateOnly fecha, decimal valor)
    {
        if (empresaId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empresaId));
        if (fecha > DateOnly.FromDateTime(FechaComercial.Hoy()))
            throw new ArgumentException("La fecha de la cotización no puede ser futura.", nameof(fecha));

        EmpresaId = empresaId;
        Fecha = fecha;
        Actualizar(valor);
    }

    public void Actualizar(decimal valor)
    {
        var redondeado = Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        if (redondeado <= 0)
            throw new ArgumentException("La cotización debe ser mayor a cero.", nameof(valor));

        Valor = redondeado;
    }

    public decimal ConvertirADolares(decimal pesos)
        => Math.Round(pesos / Valor, 2, MidpointRounding.AwayFromZero);
}
