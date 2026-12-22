using Itinera.Domain.Common;

namespace Itinera.Domain.Facturacion;

/// <summary>
/// La condición de la agencia y los datos del cliente al emitir la factura. Se copian en la factura:
/// si después cambian, el comprobante emitido no cambia.
/// </summary>
public sealed record DatosFiscalesFactura(
    string CondicionIvaEmisor,
    string CategoriaIvaReceptor,
    TipoDocumento TipoDocumentoReceptor,
    string DocumentoReceptor);
