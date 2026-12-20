import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ConsultaPagina, FiltrosGrilla, Pagina } from '../models/pagina';
import { RegistroAuditoria, UsuarioAuditoria } from '../models/registro-auditoria';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class AuditoriaService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<RegistroAuditoria>> {
    return this.http.get<Pagina<RegistroAuditoria>>(this.rutasApi.paginado(this.rutasApi.auditoria), { params: consulta });
  }

  exportar(consulta: FiltrosGrilla): Observable<Blob> {
    return this.http.get(this.rutasApi.exportar(this.rutasApi.auditoria), { params: consulta, responseType: 'blob' });
  }

  obtenerUsuarios(): Observable<UsuarioAuditoria[]> {
    return this.http.get<UsuarioAuditoria[]>(this.rutasApi.usuariosAuditoria);
  }
}
