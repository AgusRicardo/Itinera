import { Directive, TemplateRef, ViewContainerRef, effect, inject, input } from '@angular/core';

import { AutenticacionService } from '../../core/services/autenticacion.service';

/** Muestra el elemento solo si el usuario tiene el permiso: *appConPermiso="'clientes.crear'". */
@Directive({ selector: '[appConPermiso]' })
export class ConPermisoDirective {
  private readonly plantilla = inject<TemplateRef<unknown>>(TemplateRef);
  private readonly contenedor = inject(ViewContainerRef);
  private readonly autenticacion = inject(AutenticacionService);

  readonly appConPermiso = input.required<string>();

  constructor() {
    effect(() => {
      this.contenedor.clear();

      if (this.autenticacion.tienePermiso(this.appConPermiso())) {
        this.contenedor.createEmbeddedView(this.plantilla);
      }
    });
  }
}
