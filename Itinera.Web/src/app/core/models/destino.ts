export interface DestinoApi {
  id: number;
  activo: boolean;
  /** Deshabilitado: sigue en el catálogo pero no se ofrece en propuestas nuevas. */
  habilitado: boolean;
  ciudadId: number;
  ciudadNombre: string;
  paisId: number;
  paisNombre: string;
}
