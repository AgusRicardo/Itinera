import { Injectable, signal } from '@angular/core';

import { TipoToastr } from '../enums/tipo-toastr';
import { ToastrMensaje } from '../models/toastr-mensaje';

@Injectable({ providedIn: 'root' })
export class ToastrService {
  private siguienteId = 0;
  readonly mensajes = signal<ToastrMensaje[]>([]);

  exito(texto: string): void {
    this.mostrar(TipoToastr.Exito, texto);
  }

  error(texto: string): void {
    this.mostrar(TipoToastr.Error, texto);
  }

  advertencia(texto: string): void {
    this.mostrar(TipoToastr.Advertencia, texto);
  }

  cerrar(id: number): void {
    this.mensajes.update(mensajes => mensajes.filter(mensaje => mensaje.id !== id));
  }

  private mostrar(tipo: TipoToastr, texto: string): void {
    const id = ++this.siguienteId;
    this.mensajes.update(mensajes => [...mensajes, { id, tipo, texto }]);
    setTimeout(() => this.cerrar(id), tipo === TipoToastr.Error ? 6000 : 3500);
  }
}
