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
  medioPago: string;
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
  medioPago: string;
}
