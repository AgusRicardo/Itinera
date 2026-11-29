export enum PeriodoRendimiento {
  EsteMes = 1,
  MesAnterior = 2,
  Ultimos90Dias = 3,
  EsteAnio = 4
}

export const etiquetasPeriodo: Record<PeriodoRendimiento, string> = {
  [PeriodoRendimiento.EsteMes]: 'Este mes',
  [PeriodoRendimiento.MesAnterior]: 'Mes anterior',
  [PeriodoRendimiento.Ultimos90Dias]: 'Últimos 90 días',
  [PeriodoRendimiento.EsteAnio]: 'Este año'
};

/** Rango [desde, hasta) en días locales; hasta es el comienzo del día siguiente al último. */
export function rangoDePeriodo(periodo: PeriodoRendimiento, hoy = new Date()): { desde: Date; hasta: Date } {
  const anio = hoy.getFullYear();
  const mes = hoy.getMonth();
  const manana = new Date(anio, mes, hoy.getDate() + 1);

  switch (periodo) {
    case PeriodoRendimiento.MesAnterior:
      return { desde: new Date(anio, mes - 1, 1), hasta: new Date(anio, mes, 1) };
    case PeriodoRendimiento.Ultimos90Dias:
      return { desde: new Date(anio, mes, hoy.getDate() - 89), hasta: manana };
    case PeriodoRendimiento.EsteAnio:
      return { desde: new Date(anio, 0, 1), hasta: manana };
    default:
      return { desde: new Date(anio, mes, 1), hasta: manana };
  }
}
