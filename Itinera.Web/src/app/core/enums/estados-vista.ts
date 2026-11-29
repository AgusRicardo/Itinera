/** Estados que calcula la pantalla; no vienen del backend. */
export enum EstadoRegistro {
  Activo = 'Activo',
  Inactivo = 'Inactivo',
  Activa = 'Activa',
  Inactiva = 'Inactiva'
}

export enum EstadoItinerario {
  SinItinerario = 'Sin itinerario',
  Incompleto = 'Incompleto',
  Listo = 'Listo'
}

export enum EstadoActividadPedida {
  Incluida = 'Incluida',
  FaltaUbicar = 'Falta ubicar'
}
