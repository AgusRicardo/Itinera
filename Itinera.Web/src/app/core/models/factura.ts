import { Moneda } from '../enums/moneda';

export interface Factura {
  id: number;
  numero: string;
  fechaEmision: string;
  fechaVencimiento: string;
  importeTotal: number;
  saldoPendiente: number;
  cotizacionEmision: number | null;
  estado: string;
  propuestaId: number;
  empresaId: number;
  empresaNombre: string;
  clienteNombre: string;
  detalles: DetalleFactura[];
  pagos: PagoFactura[];
}

export interface DetalleFactura {
  id: number;
  descripcion: string;
  cantidad: number;
  precioUnitario: number;
  porcentaje: number | null;
  subTotal: number;
  esDescuento: boolean;
  grupo: string | null;
}

export interface PagoFactura {
  id: number;
  fecha: string;
  importe: number;
  moneda: Moneda;
  importeRecibido: number;
  cotizacionAplicada: number | null;
  medioPagoId: number;
  medioPago: string;
  referencia: string | null;
  registradoPor: string | null;
}

export interface CrearFacturaRequest {
  propuestaId: number;
  fechaVencimiento: string;
  detalles: {
    conceptoId: number;
    cantidad: number;
  }[];
}

export interface RegistrarPagoRequest {
  importe: number;
  moneda: Moneda;
  cotizacion: number | null;
  fecha: string;
  medioPagoId: number;
  referencia: string | null;
}

/** El importe va en la moneda en que se registró el pago; la moneda y la cotización no cambian. */
export interface ModificarPagoRequest {
  importe: number;
  fecha: string;
  medioPagoId: number;
  referencia: string | null;
}

export interface MedioPago {
  id: number;
  descripcion: string;
}
