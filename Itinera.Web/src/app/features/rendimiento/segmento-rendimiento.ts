/** Una barra o tramo de barra: qué valor toma y cómo se pinta. */
export interface SegmentoRendimiento<T> {
  etiqueta: string;
  color: string;
  valor: (dato: T) => number;
}
