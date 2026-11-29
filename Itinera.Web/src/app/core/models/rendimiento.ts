export interface IndicadoresRendimiento {
  propuestasCreadas: number;
  conversion: number | null;
  vendido: number;
  saldoPorCobrar: number;
  facturasVencidas: number;
}

export interface EmbudoRendimiento {
  creadas: number;
  presentadas: number;
  respondidas: number;
  aceptadas: number;
  facturadas: number;
}

export interface RendimientoAgente {
  empleadoId: number;
  nombre: string;
  borradores: number;
  presentadas: number;
  abiertas: number;
  aceptadas: number;
  rechazadas: number;
  canceladas: number;
  conversion: number | null;
  vendido: number;
  diasPromedioPresentacion: number | null;
  porCobrar: number;
}

export interface AgenteRendimiento {
  id: number;
  nombre: string;
}

export interface RendimientoEquipo {
  actual: IndicadoresRendimiento;
  anterior: IndicadoresRendimiento;
  embudo: EmbudoRendimiento;
  agentes: RendimientoAgente[];
  empleados: AgenteRendimiento[];
}

export interface FiltrosRendimiento {
  desde: string;
  hasta: string;
  empleadoId?: number;
}
