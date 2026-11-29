import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { FiltrosRendimiento, RendimientoEquipo } from '../models/rendimiento';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class RendimientoService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtener(filtros: FiltrosRendimiento): Observable<RendimientoEquipo> {
    return this.http.get<RendimientoEquipo>(this.rutasApi.rendimiento, { params: { ...filtros } });
  }

  exportar(filtros: FiltrosRendimiento): Observable<Blob> {
    return this.http.get(this.rutasApi.exportar(this.rutasApi.rendimiento), { params: { ...filtros }, responseType: 'blob' });
  }
}
