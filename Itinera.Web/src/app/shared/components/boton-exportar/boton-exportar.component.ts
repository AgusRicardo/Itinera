import { Component, input, output } from '@angular/core';

import { TooltipDirective } from '../tooltip/tooltip.directive';

@Component({
  selector: 'app-boton-exportar',
  imports: [TooltipDirective],
  template: `
    <button
      type="button"
      class="flex items-center justify-center gap-2 rounded-lg border bg-itinera-card px-4 py-2.5 text-sm font-medium transition-colors hover:bg-itinera-secondary disabled:opacity-50"
      [disabled]="exportando() || sinDatos()"
      [appTooltip]="sinDatos() ? 'No hay resultados para exportar' : 'Descarga en Excel lo que coincide con los filtros aplicados'"
      (click)="exportar.emit()"
    >
      <svg viewBox="0 0 24 24" class="h-4 w-4" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
        <path d="M4 17v2a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-2" />
        <path d="m7 11 5 5 5-5" />
        <path d="M12 4v12" />
      </svg>
      {{ exportando() ? 'Exportando…' : 'Exportar' }}
    </button>
  `
})
export class BotonExportarComponent {
  readonly exportando = input(false);
  readonly sinDatos = input(false);
  readonly exportar = output<void>();
}
