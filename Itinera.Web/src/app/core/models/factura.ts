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
  /** Vacíos en las facturas anteriores a la numeración por punto de venta. */
  letra: string | null;
  puntoVenta: number | null;
  numeroComprobante: number | null;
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
  puntoVentaId: number;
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

/** La letra que llevará la factura: la condición de la agencia (emisor) cruzada con la del cliente (receptor). */
export interface LetraFactura {
  emisor: string;
  receptor: string;
  letra: string;
}

export interface MedioPago {
  id: number;
  descripcion: string;
}
