import { Component, ElementRef, inject, input, output, signal } from '@angular/core';
import { NgTemplateOutlet } from '@angular/common';

import { Tema, etiquetasTema } from '../../../core/enums/tema';
import { TemaService } from '../../../core/services/tema.service';
import { TooltipDirective } from '../tooltip/tooltip.directive';

@Component({
  selector: 'app-menu-configuracion',
  imports: [NgTemplateOutlet, TooltipDirective],
  host: {
    class: 'relative block',
    '(document:click)': 'cerrarSiEsAfuera($event)',
    '(document:keydown.escape)': 'abierto.set(false)'
  },
  templateUrl: './menu-configuracion.component.html'
})
export class MenuConfiguracionComponent {
  private readonly elemento = inject<ElementRef<HTMLElement>>(ElementRef);
  protected readonly tema = inject(TemaService);

  /** Menú lateral contraído: solo se ve el ícono y el panel se abre hacia el costado. */
  readonly compacto = input(false);
  readonly cambiarPassword = output<void>();

  protected readonly abierto = signal(false);
  protected readonly temas = Object.values(Tema).map(valor => ({ valor, etiqueta: etiquetasTema[valor] }));

  protected elegirTema(tema: Tema): void {
    this.tema.elegir(tema);
  }

  protected abrirCambioPassword(): void {
    this.abierto.set(false);
    this.cambiarPassword.emit();
  }

  protected cerrarSiEsAfuera(evento: Event): void {
    if (!this.elemento.nativeElement.contains(evento.target as Node)) {
      this.abierto.set(false);
    }
  }
}
