import { TipoDocumento } from '../enums/tipo-documento';

export interface CategoriaIva {
  id: number;
  codigoArca: number;
  nombre: string;
  abreviatura: string;
  letraComprobante: string;
  tipoDocumento: TipoDocumento;
}

export type CategoriaIvaRequest = Omit<CategoriaIva, 'id'>;

/** Coincide con CategoriaIva.LetrasValidas del backend. */
export const letrasComprobante = ['A', 'B', 'E', 'M'];
