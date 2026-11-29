import { Injectable, effect, signal } from '@angular/core';

import { Tema } from '../enums/tema';

/**
 * Apariencia elegida por el usuario. Se guarda en el navegador y se aplica como
 * atributo data-tema del documento; index.html la aplica antes de que cargue Angular.
 */
@Injectable({ providedIn: 'root' })
export class TemaService {
  private readonly clave = 'itinera_tema';
  private readonly sistemaOscuro = window.matchMedia('(prefers-color-scheme: dark)');
  private readonly oscuroDelSistema = signal(this.sistemaOscuro.matches);

  readonly actual = signal(this.leer());

  constructor() {
    this.sistemaOscuro.addEventListener('change', evento => this.oscuroDelSistema.set(evento.matches));

    effect(() => {
      const oscuro = this.actual() === Tema.Oscuro
        || (this.actual() === Tema.Sistema && this.oscuroDelSistema());

      document.documentElement.dataset['tema'] = oscuro ? Tema.Oscuro : Tema.Claro;
    });
  }

  elegir(tema: Tema): void {
    this.actual.set(tema);

    try {
      localStorage.setItem(this.clave, tema);
    } catch {
      return;
    }
  }

  private leer(): Tema {
    try {
      const guardado = localStorage.getItem(this.clave);
      return Object.values(Tema).includes(guardado as Tema) ? guardado as Tema : Tema.Claro;
    } catch {
      return Tema.Claro;
    }
  }
}
