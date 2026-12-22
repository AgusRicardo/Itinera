import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ConsultaPagina, Pagina } from '../models/pagina';
import { PuntoVenta, PuntoVentaRequest } from '../models/punto-venta';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class PuntosVentaService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<PuntoVenta>> {
    return this.http.get<Pagina<PuntoVenta>>(this.rutasApi.paginado(this.rutasApi.puntosVenta), { params: consulta });
  }

  obtenerTodos(): Observable<PuntoVenta[]> {
    return this.http.get<PuntoVenta[]>(this.rutasApi.puntosVenta);
  }

  crear(request: PuntoVentaRequest): Observable<PuntoVenta> {
    return this.http.post<PuntoVenta>(this.rutasApi.puntosVenta, request);
  }

  actualizar(id: number, request: PuntoVentaRequest): Observable<PuntoVenta> {
    return this.http.put<PuntoVenta>(this.rutasApi.puntoVentaPorId(id), request);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(this.rutasApi.puntoVentaPorId(id));
  }
}
