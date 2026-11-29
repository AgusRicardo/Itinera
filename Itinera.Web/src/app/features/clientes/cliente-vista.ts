import { EstadoRegistro } from '../../core/enums/estados-vista';

export interface ClienteVista {
  id: number;
  nombre: string;
  nombrePrincipal: string;
  apellido: string;
  email: string;
  telefono: string;
  propuestas: number;
  ultimaGestion: string | null;
  estado: EstadoRegistro;
}
