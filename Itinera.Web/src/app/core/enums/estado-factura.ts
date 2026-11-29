/** Coincide con EstadoFactura del backend. */
export enum EstadoFactura {
  Pendiente = 'Pendiente',
  ParcialmentePagada = 'ParcialmentePagada',
  Pagada = 'Pagada',
  Anulada = 'Anulada'
}

/** Estados en los que todavía se pueden registrar pagos. */
export const estadosConSaldo: readonly string[] = [EstadoFactura.Pendiente, EstadoFactura.ParcialmentePagada];
