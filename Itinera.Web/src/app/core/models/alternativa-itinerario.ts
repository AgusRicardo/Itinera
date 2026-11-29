export interface ActividadAlternativa {
  actividadId: number | null;
  nombre: string;
  descripcion: string;
  costoFinal: number;
  duracionEstimada: number;
  fechaHoraInicio: string;
  observaciones: string;
  orden: number;
  pedidaPorCliente: boolean;
}

export interface AlternativaItinerario {
  nombre: string;
  descripcion: string;
  costoEstimado: number;
  actividades: ActividadAlternativa[];
}

export interface AlternativaDia {
  fecha: string;
  descripcion: string;
  costoEstimado: number;
  actividades: ActividadAlternativa[];
}
