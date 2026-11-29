import { TipoToastr } from '../enums/tipo-toastr';

export interface ToastrMensaje {
  id: number;
  tipo: TipoToastr;
  texto: string;
}
