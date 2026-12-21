import { Component, EventEmitter, Input, Output, signal, computed } from '@angular/core';

import { sinTildes } from '../../../core/utils/texto';
import { OpcionBuscable } from './opcion-buscable';

@Component({
  selector: 'app-buscador-opciones',
  host: { class: 'block' },
  templateUrl: './buscador-opciones.component.html'
})
export class BuscadorOpcionesComponent {
  private readonly opcionesActuales = signal<OpcionBuscable[]>([]);

  @Input()
  set opciones(valor: OpcionBuscable[]) {
    this.opcionesActuales.set(valor);
  }

  @Input() placeholder = 'Buscar...';
  @Input() idCampo = '';
  @Input() limpiarAlSeleccionar = false;
  /** Si tiene texto, cuando no hay resultados ofrece un botón para crear lo buscado. */
  @Input() textoCrear = '';
  @Output() crear = new EventEmitter<string>();
  @Output() seleccionada = new EventEmitter<OpcionBuscable>();
  @Output() textoBuscado = new EventEmitter<string>();

  protected readonly texto = signal('');
  protected readonly abierto = signal(false);
  protected readonly resultados = computed(() => {
    const busqueda = sinTildes(this.texto().trim());
    return busqueda.length < 3
      ? []
      : this.opcionesActuales()
          .filter(opcion => sinTildes(opcion.nombre).includes(busqueda))
          .slice(0, 8);
  });

  protected buscar(valor: string): void {
    this.texto.set(valor);
    const textoNormalizado = valor.trim();
    this.abierto.set(textoNormalizado.length >= 3);
    this.textoBuscado.emit(textoNormalizado);
  }

  protected seleccionar(opcion: OpcionBuscable): void {
    this.texto.set(this.limpiarAlSeleccionar ? '' : opcion.nombre);
    this.abierto.set(false);
    this.seleccionada.emit(opcion);
  }

  protected pedirCreacion(): void {
    const texto = this.texto().trim();
    this.limpiar();
    this.crear.emit(texto);
  }

  limpiar(): void {
    this.texto.set('');
    this.abierto.set(false);
  }

  protected cerrar(): void {
    this.abierto.set(false);
  }
}
