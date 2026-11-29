import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ConsultaPagina, Pagina } from '../models/pagina';
import { RutasApiService } from './rutas-api.service';
import { UsuarioAdministracion, CrearUsuarioEmpresaRequest } from '../models/usuario';
import { RolAdministracion } from '../models/rol';
import { Cargo } from '../models/cargo';

@Injectable({ providedIn: 'root' })
export class UsuariosService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<UsuarioAdministracion>> {
    return this.http.get<Pagina<UsuarioAdministracion>>(this.rutasApi.paginado(this.rutasApi.usuarios), { params: consulta });
  }

  buscar(texto: string): Observable<UsuarioAdministracion[]> {
    return this.http.get<UsuarioAdministracion[]>(
      this.rutasApi.usuariosBuscar,
      { params: { texto } }
    );
  }

  obtenerRoles(): Observable<RolAdministracion[]> {
    return this.http.get<RolAdministracion[]>(this.rutasApi.roles);
  }

  obtenerCargos(): Observable<Cargo[]> {
    return this.http.get<Cargo[]>(this.rutasApi.cargos);
  }

  restablecerPassword(usuarioId: string, passwordNueva: string): Observable<void> {
    return this.http.post<void>(this.rutasApi.usuarioPassword(usuarioId), { passwordNueva });
  }

  crear(request: CrearUsuarioEmpresaRequest): Observable<unknown> {
    return this.http.post(this.rutasApi.administracionUsuarios, request);
  }

  asignarEmpresa(
    usuarioId: string,
    empresaId: number,
    cargoId: number,
    telefono = ''
  ): Observable<void> {
    return this.http.put<void>(this.rutasApi.usuarioEmpresa(usuarioId), {
      empresaId,
      cargoId,
      telefono
    });
  }

  asignarRol(usuarioId: string, rolId: number): Observable<void> {
    return this.http.post<void>(this.rutasApi.usuarioRoles(usuarioId), { rolId });
  }

  quitarRol(usuarioId: string, rolId: number): Observable<void> {
    return this.http.delete<void>(`${this.rutasApi.usuarioRoles(usuarioId)}/${rolId}`);
  }

  cambiarEstado(usuarioId: string, activo: boolean): Observable<void> {
    const ruta = activo
      ? this.rutasApi.usuarioActivar(usuarioId)
      : this.rutasApi.usuarioDesactivar(usuarioId);

    return this.http.post<void>(ruta, {});
  }
}
