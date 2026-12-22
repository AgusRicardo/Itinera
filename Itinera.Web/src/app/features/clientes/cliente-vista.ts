import { EstadoRegistro } from '../../core/enums/estados-vista';
import { TipoDocumento } from '../../core/enums/tipo-documento';

export interface ClienteVista {
  id: number;
  nombre: string;
  nombrePrincipal: string;
  apellido: string;
  email: string;
  telefono: string;
  categoriaIvaId: number | null;
  categoriaIva: string | null;
  tipoDocumento: TipoDocumento | null;
  numeroDocumento: string | null;
  /** El documento listo para mostrar, con su tipo: «CUIT 20-12345678-6». */
  documento: string;
  propuestas: number;
  ultimaGestion: string | null;
  estado: EstadoRegistro;
}
