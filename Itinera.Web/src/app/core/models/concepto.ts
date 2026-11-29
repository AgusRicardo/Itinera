export interface Concepto {
  id: number;
  descripcion: string;
  precio: number;
  porcentaje: number | null;
}

export type ConceptoRequest = Omit<Concepto, 'id'>;
