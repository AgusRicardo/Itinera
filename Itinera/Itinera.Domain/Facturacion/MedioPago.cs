namespace Itinera.Domain.Facturacion;

/// <summary>Forma en que el cliente paga (transferencia, efectivo). Es un catálogo cargado por migración.</summary>
public class MedioPago
{
    public int Id { get; private set; }
    public string Descripcion { get; private set; }

    private MedioPago()
    {
    }

    public MedioPago(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción del medio de pago es obligatoria.", nameof(descripcion));

        Descripcion = descripcion.Trim();
    }
}
