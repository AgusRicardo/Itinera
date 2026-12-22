export interface Cotizacion {
  id: number;
  fecha: string;
  /** Pesos por dólar. */
  valor: number;
  /** Cuándo se cargó, con hora: si hay varias el mismo día, rige la última. */
  fechaRegistro: string;
  registradoPor: string | null;
}
