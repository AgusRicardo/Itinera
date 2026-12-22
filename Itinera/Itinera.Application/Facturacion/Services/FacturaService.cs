using Itinera.Application.Common.Auditoria;
using Itinera.Application.Common.Services;
using Itinera.Application.Common.Paginacion;
using Itinera.Application.Common.Exceptions;
using Itinera.Application.Common.Interfaces;
using Itinera.Application.Conceptos.Interfaces;
using Itinera.Application.Cotizaciones.Interfaces;
using Itinera.Application.Facturacion.Dtos;
using Itinera.Application.Facturacion.Interfaces;
using Itinera.Application.Facturacion.Mappers;
using Itinera.Application.MediosPago.Interfaces;
using Itinera.Application.Clientes.Interfaces;
using Itinera.Application.Empresas.Interfaces;
using Itinera.Application.LetrasComprobante.Interfaces;
using Itinera.Application.PuntosVenta.Interfaces;
using Itinera.Application.Propuestas.Interfaces;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Itinera.Domain.Propuestas;

namespace Itinera.Application.Facturacion.Services;

public sealed class FacturaService(
    IFacturaRepository facturaRepository,
    IPropuestaRepository propuestaRepository,
    IConceptoFacturaRepository conceptoRepository,
    ICotizacionRepository cotizacionRepository,
    IMedioPagoRepository medioPagoRepository,
    IPuntoVentaRepository puntoVentaRepository,
    IReglaLetraComprobanteRepository reglaLetraRepository,
    IClienteRepository clienteRepository,
    IEmpresaRepository empresaRepository,
    ICurrentUserService currentUserService,
    IAuditoriaService auditoriaService,
    IUnidadDeTrabajo unidadDeTrabajo)
    : PaginadoService<Factura, FacturaResponse, ListadoComercialRequest>(facturaRepository), IFacturaService
{
    private readonly IFacturaRepository _facturaRepository = facturaRepository;
    private readonly IPropuestaRepository _propuestaRepository = propuestaRepository;
    private readonly IConceptoFacturaRepository _conceptoRepository = conceptoRepository;
    private readonly IAuditoriaService _auditoriaService = auditoriaService;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo = unidadDeTrabajo;

    public async Task<FacturaResponse> CrearAsync(CrearFacturaRequest request)
    {
        Propuesta propuesta = await ObtenerPropuestaAsync(request.PropuestaId);

        if (propuesta.Estado != EstadoPropuesta.Aceptada)
            throw new InvalidOperationException(
                "Solo se puede generar una factura para una propuesta aceptada.");

        if (await _facturaRepository.ExisteActivaPorPropuestaAsync(propuesta.Id))
            throw new InvalidOperationException(
                "La propuesta ya posee una factura activa.");

        var fechaVencimiento = FechaUtc(request.FechaVencimiento);

        if (fechaVencimiento.Date < FechaComercial.Hoy())
            throw new ArgumentException(
                "La fecha de vencimiento no puede ser anterior a la fecha de emisión.",
                nameof(request));

        var puntoVenta = await puntoVentaRepository.GetByIdAsync(request.PuntoVentaId)
            ?? throw new PuntoVentaNoEncontradoException(request.PuntoVentaId);
        var (letra, datosFiscales) = await ResolverComprobanteAsync(propuesta);
        var numero = await _facturaRepository
            .GetSiguienteNumeroComprobanteAsync(propuesta.EmpresaId, puntoVenta.Id, letra.Letra);
        var constructor = ConstructorFactura
            .Para(propuesta, puntoVenta, letra.Letra, numero, datosFiscales, fechaVencimiento)
            .ConCotizacion(await cotizacionRepository.GetVigenteAsync(DateOnly.FromDateTime(FechaComercial.Hoy())))
            .ConCostoDelViaje();

        var conceptos = (await _conceptoRepository.GetAllAsync())
            .ToDictionary(concepto => concepto.Id);

        foreach (var detalle in request.Detalles)
        {
            if (detalle.Cantidad <= 0)
                throw new ArgumentException(
                    "La cantidad de cada concepto debe ser mayor a cero.",
                    nameof(request));
            if (!conceptos.TryGetValue(detalle.ConceptoId, out var concepto))
                throw new ConceptoFacturaNoEncontradoException(detalle.ConceptoId);

            constructor.ConConcepto(concepto, detalle.Cantidad);
        }

        var factura = constructor.Construir();

        return await _unidadDeTrabajo.EjecutarAsync(async () =>
        {
            await _facturaRepository.AddAsync(factura);
            await _auditoriaService.RegistrarAsync(
                AccionAuditoria.CrearFactura,
                nameof(Factura),
                factura.Id,
                FotoAuditoria.De(factura).Describir());

            return FacturaMapper.ToResponse(factura);
        });
    }

    public async Task<LetraFacturaResponse> ObtenerLetraAsync(int propuestaId)
        => (await ResolverComprobanteAsync(await ObtenerPropuestaAsync(propuestaId))).Letra;

    /// <summary>
    /// Cruza la condición frente al IVA de la agencia (emisor) con la categoría del cliente (receptor)
    /// en la grilla de letras por emisor y receptor.
    /// </summary>
    private async Task<(LetraFacturaResponse Letra, DatosFiscalesFactura DatosFiscales)> ResolverComprobanteAsync(
        Propuesta propuesta)
    {
        var empresa = await empresaRepository.GetByIdAsync(propuesta.EmpresaId)
            ?? throw new InvalidOperationException("No se encontró la agencia de la propuesta.");
        var cliente = await clienteRepository.GetByIdConInactivosAsync(propuesta.ClienteId)
            ?? throw new ClienteNoEncontradoException(propuesta.ClienteId);

        var receptor = cliente.CategoriaIva?.Nombre
            ?? throw new InvalidOperationException(
                $"{cliente.Nombre} {cliente.Apellido} no tiene cargada la categoría de IVA. Completala en Clientes para poder facturar.");
        var regla = await reglaLetraRepository.BuscarAsync(empresa.CondicionIva, receptor)
            ?? throw new InvalidOperationException(
                $"No hay una letra cargada para {empresa.CondicionIva} y {receptor}. Agregala en Letras por emisor y receptor.");

        return (
            new LetraFacturaResponse { Emisor = regla.Emisor, Receptor = regla.Receptor, Letra = regla.Letra },
            new DatosFiscalesFactura(
                empresa.CondicionIva, receptor, cliente.CategoriaIva!.TipoDocumento, cliente.NumeroDocumento!));
    }

    public async Task<FacturaResponse> ObtenerPorIdAsync(int id)
    {
        var factura = await ObtenerFacturaAsync(id);
        return FacturaMapper.ToResponse(factura);
    }

    public async Task<List<FacturaResponse>> ObtenerTodosAsync()
    {
        var facturas = await _facturaRepository.GetAllAsync();
        return FacturaMapper.ToResponse(facturas);
    }

    public async Task<FacturaResponse> RegistrarPagoAsync(
        int id,
        RegistrarPagoRequest request)
    {
        var factura = await ObtenerFacturaAsync(id);
        if (request.Importe <= 0)
            throw new ArgumentException(
                "El importe del pago debe ser mayor a cero.",
                nameof(request));

        var antes = FotoAuditoria.De(factura);
        var pago = await CrearPagoAsync(request);
        factura.RegistrarPago(pago);

        return await GuardarAsync(
            factura, antes, AccionAuditoria.RegistrarPagoFactura, $"{Describir(pago)}; ");
    }

    public async Task<FacturaResponse> ModificarPagoAsync(int id, int pagoId, ModificarPagoRequest request)
    {
        var factura = await ObtenerFacturaAsync(id);
        var pago = factura.Pagos.FirstOrDefault(pago => pago.Id == pagoId)
            ?? throw new PagoNoEncontradoException(pagoId);

        var antes = FotoAuditoria.De(factura);
        var pagoAntes = Describir(pago);
        factura.ModificarPago(
            pago,
            request.Importe,
            FechaUtc(request.Fecha),
            await ObtenerMedioPagoAsync(request.MedioPagoId),
            request.Referencia);

        return await GuardarAsync(
            factura,
            antes,
            AccionAuditoria.ModificarPagoFactura,
            $"Pago #{pago.Id}: {pagoAntes} → {Describir(pago)}; ");
    }

    private async Task<Pago> CrearPagoAsync(RegistrarPagoRequest request)
    {
        var fecha = FechaUtc(request.Fecha);
        var medioPago = await ObtenerMedioPagoAsync(request.MedioPagoId);
        if (request.Moneda == Moneda.USD)
            return new Pago(request.Importe, fecha, medioPago, request.Referencia, currentUserService.Nombre);

        var dia = DateOnly.FromDateTime(request.Fecha);
        var cotizacion = await cotizacionRepository.GetVigenteAsync(dia)
            ?? throw new InvalidOperationException($"No hay una cotización cargada para el {dia:dd/MM/yyyy}.");

        if (request.Cotizacion != cotizacion.Valor)
            throw new InvalidOperationException("La cotización cambió. Revisá el importe y volvé a registrar el pago.");

        return Pago.EnPesos(
            request.Importe, cotizacion, fecha, medioPago, request.Referencia, currentUserService.Nombre);
    }

    private async Task<MedioPago> ObtenerMedioPagoAsync(int id)
        => await medioPagoRepository.GetByIdAsync(id) ?? throw new MedioPagoNoEncontradoException(id);

    private static string Describir(Pago pago)
        => DetalleAuditoria.DescribirValores(pago.CotizacionAplicada is decimal cotizacion
            ?
            [
                ("Pago en ARS", pago.ImporteRecibido),
                ("Cotización", cotizacion),
                ("Equivale a USD", pago.Importe),
                ("Medio de pago", pago.MedioPago.Descripcion),
                ("Referencia", pago.Referencia)
            ]
            : [("Pago en USD", pago.Importe), ("Medio de pago", pago.MedioPago.Descripcion), ("Referencia", pago.Referencia)]);

    public async Task AnularAsync(int id)
    {
        var factura = await ObtenerFacturaAsync(id);
        var antes = FotoAuditoria.De(factura);
        factura.Anular();

        await GuardarAsync(factura, antes, AccionAuditoria.AnularFactura);
    }

    private Task<FacturaResponse> GuardarAsync(
        Factura factura,
        FotoAuditoria antes,
        AccionAuditoria accion,
        string detalleInicial = "")
        => _unidadDeTrabajo.EjecutarAsync(async () =>
        {
            await _facturaRepository.UpdateAsync(factura);
            await _auditoriaService.RegistrarAsync(
                accion,
                nameof(Factura),
                factura.Id,
                detalleInicial + antes.DescribirCambiosHasta(FotoAuditoria.De(factura)));

            return FacturaMapper.ToResponse(factura);
        });

    protected override List<FacturaResponse> Convertir(IEnumerable<Factura> entidades)
        => FacturaMapper.ToResponse(entidades);

    private async Task<Factura> ObtenerFacturaAsync(int id)
    {
        var factura = await _facturaRepository.GetByIdAsync(id);
        return factura ?? throw new FacturaNoEncontradaException(id);
    }

    private async Task<Propuesta> ObtenerPropuestaAsync(int id)
    {
        var propuesta = await _propuestaRepository.GetByIdAsync(id);
        return propuesta ?? throw new PropuestaNoEncontradaException(id);
    }

    private static DateTime FechaUtc(DateTime fecha)
        => DateTime.SpecifyKind(fecha, DateTimeKind.Utc);
}
