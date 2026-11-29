/** Coincide con EstadoPropuesta del backend. */
export enum EstadoPropuesta {
  Borrador = 'Borrador',
  Presentada = 'Presentada',
  Aceptada = 'Aceptada',
  Rechazada = 'Rechazada',
  Eliminada = 'Eliminada'
}

/** Una propuesta aceptada o eliminada ya no se modifica. */
export const estadosCerrados: readonly string[] = [EstadoPropuesta.Aceptada, EstadoPropuesta.Eliminada];
