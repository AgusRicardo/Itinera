import { IntensidadViaje } from '../enums/intensidad-viaje';
import { Itinerario } from './itinerario';

export interface DestinoPropuesta {
  id: number;
  orden: number;
  descripcion: string;
  fechaLlegada: string;
  fechaPartida: string;
  itinerario: Itinerario | null;
  faltantes: string[];
}

export interface LimitesIntensidad {
  minutosDisponibles: number;
  minutosTrasladoEntreActividades: number;
  minutosPausaDescanso: number;
  minutosTrasladoPorDestino: number;
  maxActividadesPorDia: number;
}

export interface Propuesta {
  id: number;
  fechaCreacion: string;
  presupuesto: number;
  fechaInicio: string;
  fechaFin: string;
  cantidadViajeros: number;
  preferencias: string;
  intensidadViaje: IntensidadViaje;
  estado: string;
  clienteId: number;
  clienteNombre: string;
  empleadoId: number;
  empleadoNombre: string;
  /** Quién la cargó; puede no ser el responsable. */
  creadorNombre: string | null;
  etiquetas: {
    id: number;
    nombre: string;
  }[];
  destinos: DestinoPropuesta[];
  actividades: {
    id: number;
    destinoId: number;
    nombre: string;
    costoBase: number;
  }[];
  presupuestoUsado: number;
  presupuestoDisponible: number;
  itinerariosCompletos: boolean;
  facturaActivaId: number | null;
  limites: LimitesIntensidad;
}

export interface EstadiaRequest {
  destinoId: number;
  fechaLlegada: string;
  fechaPartida: string;
}

export interface ActualizarPropuestaRequest {
  presupuesto: number;
  cantidadViajeros: number;
  fechaInicio: string;
  fechaFin: string;
  preferencias: string;
  intensidadViaje: IntensidadViaje;
  destinos: EstadiaRequest[];
  actividadIds: number[];
  etiquetaIds: number[];
}

export interface CrearPropuestaRequest extends ActualizarPropuestaRequest {
  clienteId: number;
  empleadoId: number;
}

export interface GuardarItinerarioRequest {
  actividades: {
    actividadId: number;
    fechaHoraInicio: string;
    observaciones: string;
  }[];
}

export interface ResumenPropuestas {
  total: number;
  borradores: number;
  presentadas: number;
  aceptadas: number;
}
