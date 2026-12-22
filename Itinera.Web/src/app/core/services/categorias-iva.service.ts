import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ConsultaPagina, Pagina } from '../models/pagina';
import { CategoriaIva, CategoriaIvaRequest } from '../models/categoria-iva';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class CategoriasIvaService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<CategoriaIva>> {
    return this.http.get<Pagina<CategoriaIva>>(this.rutasApi.paginado(this.rutasApi.categoriasIva), { params: consulta });
  }

  obtenerTodas(): Observable<CategoriaIva[]> {
    return this.http.get<CategoriaIva[]>(this.rutasApi.categoriasIva);
  }

  crear(request: CategoriaIvaRequest): Observable<CategoriaIva> {
    return this.http.post<CategoriaIva>(this.rutasApi.categoriasIva, request);
  }

  actualizar(id: number, request: CategoriaIvaRequest): Observable<CategoriaIva> {
    return this.http.put<CategoriaIva>(this.rutasApi.categoriaIvaPorId(id), request);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(this.rutasApi.categoriaIvaPorId(id));
  }
}
