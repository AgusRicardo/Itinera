using Itinera.Application.Facturacion.Dtos;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.Facturacion.Mappers;

public static class FacturaMapper
{
    public static FacturaResponse ToResponse(Factura factura)
        => new()
        {
            Id = factura.Id,
            Numero = factura.Numero,
            FechaEmision = factura.FechaEmision,
            FechaVencimiento = factura.FechaVencimiento,
            ImporteTotal = factura.ImporteTotal,
            SaldoPendiente = factura.SaldoPendiente,
            CotizacionEmision = factura.CotizacionEmision,
            Estado = factura.Estado.ToString(),
            PropuestaId = factura.PropuestaId,
            EmpresaId = factura.EmpresaId,
            EmpresaNombre = factura.Propuesta.Empleado?.Empresa?.RazonSocial ?? string.Empty,
            EmpresaCuit = factura.Propuesta?.Empleado?.Empresa?.CUIT ?? string.Empty,
            EmpresaTelefono = factura.Propuesta?.Empleado?.Empresa?.Telefono ?? string.Empty,
            // Las facturas numeradas guardan los datos fiscales de su emisión; las anteriores muestran los actuales.
            EmpresaCondicionIva = factura.CondicionIvaEmisor
                ?? factura.Propuesta?.Empleado?.Empresa?.CondicionIva ?? string.Empty,
            ClienteCategoriaIva = factura.CategoriaIvaReceptor ?? factura.Propuesta?.Cliente?.CategoriaIva?.Nombre,
            ClienteTipoDocumento = factura.TipoDocumentoReceptor ?? factura.Propuesta?.Cliente?.CategoriaIva?.TipoDocumento,
            ClienteDocumento = factura.DocumentoReceptor ?? factura.Propuesta?.Cliente?.NumeroDocumento,
            ClienteEmail = factura.Propuesta?.Cliente?.Email ?? string.Empty,
            Letra = factura.Letra,
            PuntoVenta = factura.PuntoVenta?.Numero,
            NumeroComprobante = factura.NumeroComprobante,
            ClienteNombre = factura.Propuesta.Cliente is null
                ? string.Empty
                : $"{factura.Propuesta.Cliente.Nombre} {factura.Propuesta.Cliente.Apellido}".Trim(),
            Detalles = factura.Detalles.OrderBy(detalle => detalle.Orden).ThenBy(detalle => detalle.Id).Select(detalle => new DetalleFacturaResponse
            {
                Id = detalle.Id,
                Descripcion = detalle.Descripcion,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                Porcentaje = detalle.Porcentaje,
                SubTotal = detalle.SubTotal,
                EsDescuento = detalle.EsDescuento,
                Grupo = detalle.Grupo
            }).ToList(),
            Pagos = factura.Pagos.Select(pago => new PagoResponse
            {
                Id = pago.Id,
                Fecha = pago.Fecha,
                Importe = pago.Importe,
                Moneda = pago.Moneda,
                ImporteRecibido = pago.ImporteRecibido,
                CotizacionAplicada = pago.CotizacionAplicada,
                MedioPagoId = pago.MedioPagoId,
                MedioPago = pago.MedioPago?.Descripcion ?? string.Empty,
                Referencia = pago.Referencia,
                RegistradoPor = pago.RegistradoPor
            }).ToList()
        };

    public static List<FacturaResponse> ToResponse(IEnumerable<Factura> facturas)
        => facturas.Select(ToResponse).ToList();
}
