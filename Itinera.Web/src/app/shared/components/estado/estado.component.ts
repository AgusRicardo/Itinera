import { Component, computed, input } from '@angular/core';

import { EstadoFactura } from '../../../core/enums/estado-factura';
import { EstadoPropuesta } from '../../../core/enums/estado-propuesta';
import { EstadoActividadPedida, EstadoItinerario, EstadoRegistro } from '../../../core/enums/estados-vista';

const verde = 'bg-emerald-500';
const azul = 'bg-blue-500';
const ambar = 'bg-amber-500';
const rojo = 'bg-red-500';

const colores: Record<string, string> = {
  [EstadoRegistro.Activo]: verde,
  [EstadoRegistro.Activa]: verde,
  [EstadoPropuesta.Aceptada]: verde,
  [EstadoItinerario.Listo]: verde,
  [EstadoActividadPedida.Incluida]: verde,
  [EstadoFactura.Pagada]: verde,
  [EstadoPropuesta.Presentada]: azul,
  [EstadoFactura.ParcialmentePagada]: azul,
  [EstadoItinerario.SinItinerario]: ambar,
  [EstadoItinerario.Incompleto]: ambar,
  [EstadoActividadPedida.FaltaUbicar]: ambar,
  [EstadoFactura.Pendiente]: ambar,
  [EstadoPropuesta.Rechazada]: rojo,
  [EstadoFactura.Anulada]: rojo
};

const textos: Record<string, string> = {
  [EstadoFactura.ParcialmentePagada]: 'Parcialmente pagada'
};

@Component({
  selector: 'app-estado',
  template: `
    <span class="inline-flex items-center gap-1.5 whitespace-nowrap text-xs font-medium">
      <span class="h-1.5 w-1.5 rounded-full" [class]="color()" aria-hidden="true"></span>
      {{ texto() }}
    </span>
  `
})
export class EstadoComponent {
  readonly estado = input.required<string>();

  protected readonly color = computed(() => colores[this.estado()] ?? 'bg-stone-400');
  protected readonly texto = computed(() =>
    textos[this.estado()] ?? this.estado());
}
