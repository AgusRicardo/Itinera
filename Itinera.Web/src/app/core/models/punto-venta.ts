export interface PuntoVenta {
  id: number;
  numero: number;
  sistema: string;
  domicilio: string;
  nombreFantasia: string | null;
  actividad: string;
}

export type PuntoVentaRequest = Omit<PuntoVenta, 'id'>;
