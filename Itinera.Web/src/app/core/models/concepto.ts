export interface Concepto {
  id: number;
  descripcion: string;
  precio: number;
  porcentaje: number | null;
  esDescuento: boolean;
}

export type ConceptoRequest = Omit<Concepto, 'id'>;
