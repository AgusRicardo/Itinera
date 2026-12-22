import { Injectable, computed, inject, signal } from '@angular/core';

import { Cotizacion } from '../models/cotizacion';
import { fechaLocalIso } from '../utils/fechas';
import { AutenticacionService } from './autenticacion.service';
import { CotizacionesService } from './cotizaciones.service';

/** La cotización del dólar que rige hoy en la agencia del usuario, pedida una sola vez por sesión y día. */
@Injectable({ providedIn: 'root' })
export class CotizacionActualService {
  private readonly cotizacionesService = inject(CotizacionesService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly actual = signal<Cotizacion | null>(null);
  private cargadaPara: string | null = null;

  /** Pesos por dólar; null si no hay cotización cargada o el usuario no puede verla. */
  readonly valor = computed(() => this.actual()?.valor ?? null);

  asegurarCargada(): void {
    const hoy = fechaLocalIso(new Date());
    const clave = `${this.autenticacion.obtenerUsuario()?.email ?? ''}|${hoy}`;

    if (clave === this.cargadaPara) {
      return;
    }

    this.cargadaPara = clave;
    this.actual.set(null);

    if (!this.autenticacion.tienePermiso('cotizaciones.ver')) {
      return;
    }

    this.cotizacionesService.obtenerVigente(hoy).subscribe({
      next: cotizacion => this.actual.set(cotizacion),
      error: () => this.actual.set(null)
    });
  }

  recargar(): void {
    this.cargadaPara = null;
    this.asegurarCargada();
  }
}
