export interface ClienteApi {
  id: number;
  nombre: string;
  apellido: string;
  email: string;
  telefono: string;
  activo?: boolean;
  cantidadPropuestas?: number;
  ultimaGestion?: string | null;
}

export interface ResumenClientes {
  total: number;
  activos: number;
  conPropuestas: number;
  nuevosEsteMes: number;
}
