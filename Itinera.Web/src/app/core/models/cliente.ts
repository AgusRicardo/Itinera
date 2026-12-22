import { TipoDocumento } from '../enums/tipo-documento';

export interface ClienteApi {
  id: number;
  nombre: string;
  apellido: string;
  email: string;
  telefono: string;
  categoriaIvaId?: number | null;
  categoriaIva?: string | null;
  tipoDocumento?: TipoDocumento | null;
  numeroDocumento?: string | null;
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
