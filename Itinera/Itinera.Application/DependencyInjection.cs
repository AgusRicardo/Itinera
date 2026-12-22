using Itinera.Application.Auditoria.Interfaces;
using Itinera.Application.Auditoria.Services;
using Itinera.Application.Cobranzas.Interfaces;
using Itinera.Application.Cobranzas.Services;
using Itinera.Application.Cotizaciones.Interfaces;
using Itinera.Application.Cotizaciones.Services;
using Itinera.Application.Rendimiento.Interfaces;
using Itinera.Application.Rendimiento.Services;
﻿using Itinera.Application.Actividades.Interfaces;
using Itinera.Application.Actividades.Services;
using Itinera.Application.Cargos.Interfaces;
using Itinera.Application.Cargos.Services;
using Itinera.Application.Ciudades.Interfaces;
using Itinera.Application.Ciudades.Services;
using Itinera.Application.Clientes.Interfaces;
using Itinera.Application.Clientes.Services;
using Itinera.Application.Conceptos.Interfaces;
using Itinera.Application.Conceptos.Services;
using Itinera.Application.Destinos.Interfaces;
using Itinera.Application.Destinos.Services;
using Itinera.Application.Empleados.Interfaces;
using Itinera.Application.Empleados.Services;
using Itinera.Application.Empresas.Interfaces;
using Itinera.Application.Empresas.Services;
using Itinera.Application.EstadosFacturas.Interfaces;
using Itinera.Application.EstadosFacturas.Services;
using Itinera.Application.MediosPago.Interfaces;
using Itinera.Application.MediosPago.Services;
using Itinera.Application.PuntosVenta.Interfaces;
using Itinera.Application.PuntosVenta.Services;
using Itinera.Application.CategoriasIva.Interfaces;
using Itinera.Application.CategoriasIva.Services;
using Itinera.Application.LetrasComprobante.Interfaces;
using Itinera.Application.LetrasComprobante.Services;
using Itinera.Application.EstadosPropuestas.Interfaces;
using Itinera.Application.EstadosPropuestas.Services;
using Itinera.Application.Facturacion.Interfaces;
using Itinera.Application.Facturacion.Services;
using Itinera.Application.Etiquetas.Interfaces;
using Itinera.Application.Etiquetas.Services;
using Itinera.Application.Paises.Interfaces;
using Itinera.Application.Paises.Services;
using Itinera.Application.Propuestas.Interfaces;
using Itinera.Application.Propuestas.Mappers;
using Itinera.Application.Propuestas.Services;
using Itinera.Application.Propuestas.Planificacion;
using Microsoft.Extensions.DependencyInjection;

namespace Itinera.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPropuestaService, PropuestaService>();
        services.AddScoped<IRendimientoService, RendimientoService>();
        services.AddScoped<IConsultaAuditoriaService, ConsultaAuditoriaService>();
        services.AddScoped<ArmadorItinerario>();
        services.AddSingleton<PropuestaMapper>();
        services.AddScoped<IGeneradorItinerariosService, GeneradorItinerariosService>();
        services.AddSingleton<ValidadorItinerarioGenerado>();
        services.AddSingleton<AjustadorItinerarioGenerado>();
        services.AddScoped<IPaisService, PaisService>();
        services.AddScoped<ICiudadService, CiudadService>();
        services.AddScoped<IDestinoService, DestinoService>();
        services.AddScoped<IActividadService, ActividadService>();
        services.AddScoped<ICargoService, CargoService>();
        services.AddScoped<IEmpresaService, EmpresaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IEmpleadoService, EmpleadoService>();
        services.AddScoped<IEstadoPropuestaService, EstadoPropuestaService>();
        services.AddScoped<IEstadoFacturaService, EstadoFacturaService>();
        services.AddScoped<IFacturaService, FacturaService>();
        services.AddScoped<IMedioPagoService, MedioPagoService>();
        services.AddScoped<IPuntoVentaService, PuntoVentaService>();
        services.AddScoped<ICategoriaIvaService, CategoriaIvaService>();
        services.AddScoped<IReglaLetraComprobanteService, ReglaLetraComprobanteService>();
        services.AddScoped<ICotizacionService, CotizacionService>();
        services.AddScoped<ICobranzasService, CobranzasService>();
        services.AddScoped<IConceptoFacturaService, ConceptoFacturaService>();
        services.AddScoped<IEtiquetaService, EtiquetaService>();

        return services;
    }

}
