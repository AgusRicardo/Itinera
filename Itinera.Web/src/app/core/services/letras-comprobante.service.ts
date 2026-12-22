import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ConsultaPagina, Pagina } from '../models/pagina';
import { ReglaLetraComprobante, ReglaLetraComprobanteRequest } from '../models/regla-letra-comprobante';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class LetrasComprobanteService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<ReglaLetraComprobante>> {
    return this.http.get<Pagina<ReglaLetraComprobante>>(this.rutasApi.paginado(this.rutasApi.letrasComprobante), { params: consulta });
  }

  crear(request: ReglaLetraComprobanteRequest): Observable<ReglaLetraComprobante> {
    return this.http.post<ReglaLetraComprobante>(this.rutasApi.letrasComprobante, request);
  }

  actualizar(id: number, request: ReglaLetraComprobanteRequest): Observable<ReglaLetraComprobante> {
    return this.http.put<ReglaLetraComprobante>(this.rutasApi.letraComprobantePorId(id), request);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(this.rutasApi.letraComprobantePorId(id));
  }
}
