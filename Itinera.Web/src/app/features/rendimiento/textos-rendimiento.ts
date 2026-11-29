import { EmbudoRendimiento, RendimientoAgente } from '../../core/models/rendimiento';
import { ColumnaRendimiento } from './columna-rendimiento';
import { SegmentoRendimiento } from './segmento-rendimiento';

/** Mismos colores que el componente de estado. */
export const segmentosEstado: SegmentoRendimiento<RendimientoAgente>[] = [
  { etiqueta: 'Borrador', color: 'bg-stone-300', valor: agente => agente.borradores },
  { etiqueta: 'Presentada', color: 'bg-blue-500', valor: agente => agente.presentadas },
  { etiqueta: 'Aceptada', color: 'bg-emerald-500', valor: agente => agente.aceptadas },
  { etiqueta: 'Rechazada', color: 'bg-red-500', valor: agente => agente.rechazadas },
  { etiqueta: 'Cancelada', color: 'bg-stone-600', valor: agente => agente.canceladas }
];

export const etapasEmbudo: SegmentoRendimiento<EmbudoRendimiento>[] = [
  { etiqueta: 'Creadas', color: 'bg-itinera-accent/40', valor: embudo => embudo.creadas },
  { etiqueta: 'Presentadas', color: 'bg-itinera-accent/60', valor: embudo => embudo.presentadas },
  { etiqueta: 'Respondidas', color: 'bg-itinera-accent/80', valor: embudo => embudo.respondidas },
  { etiqueta: 'Aceptadas', color: 'bg-itinera-accent', valor: embudo => embudo.aceptadas },
  { etiqueta: 'Facturadas', color: 'bg-itinera-foreground', valor: embudo => embudo.facturadas }
];

/** Qué significa cada columna; se muestra al pasar el mouse por el encabezado. */
export const columnasRendimiento: ColumnaRendimiento[] = [
  { titulo: 'Agente', descripcion: 'Empleado que creó las propuestas.', numerica: false },
  { titulo: 'Abiertas', descripcion: 'Propuestas del período que siguen en borrador o presentadas, esperando avanzar.', numerica: true },
  { titulo: 'Aceptadas', descripcion: 'Propuestas del período que el cliente aceptó.', numerica: true },
  { titulo: 'Rechazadas', descripcion: 'Propuestas del período que el cliente rechazó.', numerica: true },
  { titulo: 'Canceladas', descripcion: 'Propuestas del período que se eliminaron antes de cerrarse.', numerica: true },
  { titulo: 'Conversión', descripcion: 'Aceptadas sobre el total de propuestas que el cliente ya respondió (aceptadas más rechazadas).', numerica: true },
  { titulo: 'Vendido', descripcion: 'Total de las facturas emitidas en el período, sin contar las anuladas.', numerica: true },
  { titulo: 'Días hasta presentar', descripcion: 'Promedio de días entre que se crea una propuesta y se la presenta al cliente por primera vez.', numerica: true },
  { titulo: 'Por cobrar', descripcion: 'Saldo pendiente hoy de las facturas del agente, de cualquier período.', numerica: true }
];

export const descripcionesIndicadores = {
  creadas: 'Propuestas creadas en el período, comparadas con el período anterior de igual duración.',
  conversion: 'Aceptadas sobre las propuestas que el cliente ya respondió. La variación se mide en puntos.',
  vendido: 'Total facturado en el período, sin contar facturas anuladas.',
  saldo: 'Lo que falta cobrar hoy de todas las facturas, y cuántas están vencidas.',
  embudo: 'Cuántas propuestas creadas en el período llegaron a cada etapa.',
  estados: 'Cómo están hoy las propuestas que cada agente creó en el período.'
};
