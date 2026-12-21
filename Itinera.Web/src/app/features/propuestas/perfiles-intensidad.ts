import { IntensidadViaje } from '../../core/enums/intensidad-viaje';

export interface PerfilIntensidadVista {
  valor: IntensidadViaje;
  nivel: number;
  descripcion: string;
  detalles: string[];
}

/** Resume los perfiles de PlanificacionItinerario (appsettings de la API); si cambian allá, actualizar acá. */
export const perfilesIntensidad: PerfilIntensidadVista[] = [
  {
    valor: IntensidadViaje.Baja,
    nivel: 1,
    descripcion: 'Descansos amplios',
    detalles: ['Hasta 4 h de actividades por día', '1 a 3 actividades por día', '60 min de descanso', '40 % de días libres']
  },
  {
    valor: IntensidadViaje.Media,
    nivel: 2,
    descripcion: 'Ritmo equilibrado',
    detalles: ['Hasta 7 h de actividades por día', '2 a 5 actividades por día', '45 min de descanso', '20 % de días libres']
  },
  {
    valor: IntensidadViaje.Alta,
    nivel: 3,
    descripcion: 'Aprovecha el día',
    detalles: ['Hasta 10 h de actividades por día', '3 a 7 actividades por día', '30 min de descanso', 'Sin días libres']
  }
];
