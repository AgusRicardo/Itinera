import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ConsultaPagina, Pagina } from '../models/pagina';
import { RutasApiService } from './rutas-api.service';
import { Empresa, RegistrarEmpresaRequest } from '../models/empresa';

@Injectable({ providedIn: 'root' })
export class EmpresasService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<Empresa>> {
    return this.http.get<Pagina<Empresa>>(this.rutasApi.paginado(this.rutasApi.empresas), { params: consulta });
  }

  obtenerTodas(): Observable<Empresa[]> {
    return this.http.get<Empresa[]>(this.rutasApi.empresas);
  }

  registrar(request: RegistrarEmpresaRequest): Observable<{ empresaId: number }> {
    return this.http.post<{ empresaId: number }>(
      this.rutasApi.onboardingEmpresas,
      request
    );
  }

  actualizar(
    id: number,
    empresa: Pick<Empresa, 'razonSocial' | 'cuit' | 'telefono'>
  ): Observable<Empresa> {
    return this.http.put<Empresa>(this.rutasApi.empresaPorId(id), empresa);
  }

  desactivar(id: number): Observable<void> {
    return this.http.delete<void>(this.rutasApi.empresaPorId(id));
  }
}
