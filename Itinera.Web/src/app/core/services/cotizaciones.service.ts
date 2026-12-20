import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Cotizacion } from '../models/cotizacion';
import { ConsultaPagina, Pagina } from '../models/pagina';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class CotizacionesService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<Cotizacion>> {
    return this.http.get<Pagina<Cotizacion>>(this.rutasApi.paginado(this.rutasApi.cotizaciones), { params: consulta });
  }

  /** La que rige en la fecha indicada; null si no hay ninguna cargada. */
  obtenerVigente(fecha: string): Observable<Cotizacion | null> {
    return this.http.get<Cotizacion | null>(this.rutasApi.cotizacionVigente, { params: { fecha } });
  }

  registrar(fecha: string, valor: number): Observable<Cotizacion> {
    return this.http.post<Cotizacion>(this.rutasApi.cotizaciones, { fecha, valor });
  }
}
