export interface ActividadDisponible {
  id: number;
  nombre: string;
  descripcion: string;
  costoBase: number;
  duracionEstimada: number;
  destinoId: number;
  activo: boolean;
  generadoPorIA: boolean;
  ciudadId: number;
  ciudadNombre: string;
  paisId: number;
  paisNombre: string;
}

export type ActividadRequest = Pick<
  ActividadDisponible,
  'nombre' | 'descripcion' | 'costoBase' | 'duracionEstimada' | 'destinoId'
>;
