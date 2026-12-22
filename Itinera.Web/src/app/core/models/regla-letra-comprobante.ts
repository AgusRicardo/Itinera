export interface ReglaLetraComprobante {
  id: number;
  emisor: string;
  receptor: string;
  letra: string;
}

export type ReglaLetraComprobanteRequest = Omit<ReglaLetraComprobante, 'id'>;

/** Coincide con ReglaLetraComprobante.LetrasValidas del backend. */
export const letrasPorEmisorYReceptor = ['A', 'B', 'C', 'E', 'M'];

/** Las condiciones y categorías de la carga inicial; se sugieren al escribir, pero se puede usar otra. */
export const condicionesEmisor = [
  'IVA RESPONSABLE INSCRITO',
  'IVA EXENTO',
  'NO RESPONSABLE IVA',
  'RESPONSABLE MONOTRIBUTO',
  'MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO',
  'MONOTRIBUTISTA SOCIAL'
];

export const categoriasReceptor = [
  'Cliente del Exterior',
  'Consumidor Final',
  'IVA Liberado Ley 19.640',
  'IVA No Alcanzado',
  'Monotributista Social',
  'Monotributo Trab. Indep. Promovido',
  'Proveedor del Exterior',
  'Responsable Inscripto',
  'Responsable Monotributo',
  'Sujeto Exento',
  'Sujeto No Categorizado'
];
