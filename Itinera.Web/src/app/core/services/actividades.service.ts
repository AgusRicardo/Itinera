import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ConsultaPagina, Pagina } from '../models/pagina';
import { RutasApiService } from './rutas-api.service';
import { ActividadDisponible, ActividadRequest } from '../models/actividad';

@Injectable({ providedIn: 'root' })
export class ActividadesService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<ActividadDisponible>> {
    return this.http.get<Pagina<ActividadDisponible>>(this.rutasApi.paginado(this.rutasApi.actividades), { params: consulta });
  }

  obtenerTodas(): Observable<ActividadDisponible[]> {
    return this.http.get<ActividadDisponible[]>(this.rutasApi.actividades);
  }

  crear(request: ActividadRequest): Observable<ActividadDisponible> {
    return this.http.post<ActividadDisponible>(this.rutasApi.actividades, request);
  }

  actualizar(id: number, request: ActividadRequest): Observable<ActividadDisponible> {
    return this.http.put<ActividadDisponible>(this.rutasApi.actividadPorId(id), request);
  }

  habilitar(id: number, habilitar: boolean): Observable<ActividadDisponible> {
    return this.http.post<ActividadDisponible>(`${this.rutasApi.actividadPorId(id)}/${habilitar ? 'habilitar' : 'deshabilitar'}`, {});
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(this.rutasApi.actividadPorId(id));
  }
}
