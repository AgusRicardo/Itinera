export interface TramoDeuda {
  tramo: string;
  vencido: boolean;
  importe: number;
  facturas: number;
}

export interface CobroMensual {
  mes: string;
  enDolares: number;
  /** Pesos cobrados, convertidos a dólares. */
  enPesos: number;
  pesosRecibidos: number;
}

export interface Deudor {
  clienteId: number;
  cliente: string;
  email: string;
  telefono: string;
  facturas: number;
  saldo: number;
  vencido: number;
  diasDeAtraso: number;
  ultimoPago: string | null;
}

export interface Cobranzas {
  porCobrar: number;
  vencido: number;
  facturasVencidas: number;
  cobradoEsteMes: number;
  cobradoMesAnterior: number;
  diasPromedioDeCobro: number | null;
  antiguedad: TramoDeuda[];
  meses: CobroMensual[];
  clientes: Deudor[];
  empleados: { id: number; nombre: string }[];
}
