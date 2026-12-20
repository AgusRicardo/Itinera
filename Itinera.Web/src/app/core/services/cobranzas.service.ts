import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Cobranzas } from '../models/cobranzas';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class CobranzasService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtener(empleadoId: number | null): Observable<Cobranzas> {
    return this.http.get<Cobranzas>(this.rutasApi.cobranzas, { params: this.filtros(empleadoId) });
  }

  exportar(empleadoId: number | null): Observable<Blob> {
    return this.http.get(this.rutasApi.exportar(this.rutasApi.cobranzas), {
      params: this.filtros(empleadoId),
      responseType: 'blob'
    });
  }

  private filtros(empleadoId: number | null): Record<string, number> {
    return empleadoId ? { empleadoId } : {};
  }
}
