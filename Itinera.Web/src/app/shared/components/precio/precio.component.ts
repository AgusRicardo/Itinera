import { Component, computed, inject, input } from '@angular/core';

import { CotizacionActualService } from '../../../core/services/cotizacion-actual.service';
import { MonedaPipe } from '../../pipes/moneda.pipe';

/**
 * Un importe en dólares con su equivalente en pesos. Usa la cotización indicada o, si no se indica,
 * la vigente hoy; sin cotización muestra solo los dólares.
 */
@Component({
  selector: 'app-precio',
  imports: [MonedaPipe],
  template: `<span class="whitespace-nowrap">{{ importe() | moneda:decimales() }}</span>@if (pesos() !== null) {<span [class]="enLinea() ? 'ml-1 whitespace-nowrap font-normal text-itinera-muted' : 'block whitespace-nowrap text-[11px] font-normal leading-tight text-itinera-muted'">{{ enLinea() ? '(' : '' }}{{ pesos() | moneda:decimales():'ARS' }}{{ enLinea() ? ')' : '' }}</span>}`
})
export class PrecioComponent {
  private readonly cotizacionActual = inject(CotizacionActualService);

  readonly importe = input<number | null | undefined>(null);
  readonly decimales = input<number | undefined>(undefined);
  /** Pesos por dólar a usar en vez de la cotización de hoy, por ejemplo la de emisión de una factura. */
  readonly cotizacion = input<number | null | undefined>(undefined);
  /** Entre paréntesis al lado, para usar dentro de una frase. */
  readonly enLinea = input(false);

  protected readonly pesos = computed(() => {
    const importe = this.importe();
    const cotizacion = this.cotizacion() ?? this.cotizacionActual.valor();

    return importe === null || importe === undefined || !cotizacion
      ? null
      : Math.round(importe * cotizacion * 100) / 100;
  });

  constructor() {
    this.cotizacionActual.asegurarCargada();
  }
}
