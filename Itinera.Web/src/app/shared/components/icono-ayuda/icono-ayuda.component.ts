import { Component, input } from '@angular/core';

import { TooltipDirective } from '../tooltip/tooltip.directive';

/** Ícono de información que muestra una explicación breve al pasar el mouse. */
@Component({
  selector: 'app-icono-ayuda',
  imports: [TooltipDirective],
  host: { class: 'inline-flex align-middle' },
  template: `
    <span class="inline-flex cursor-help text-itinera-muted hover:text-itinera-foreground" tabindex="0" [attr.aria-label]="texto()" [appTooltip]="texto()">
      <svg viewBox="0 0 24 24" class="h-3.5 w-3.5" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
        <circle cx="12" cy="12" r="9" />
        <path d="M12 11v5" />
        <path d="M12 8h.01" />
      </svg>
    </span>
  `
})
export class IconoAyudaComponent {
  readonly texto = input.required<string>();
}
