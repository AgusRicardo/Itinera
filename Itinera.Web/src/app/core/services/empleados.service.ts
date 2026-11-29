import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { RutasApiService } from './rutas-api.service';
import { EmpleadoApi } from '../models/empleado';

@Injectable({ providedIn: 'root' })
export class EmpleadosService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerTodos(): Observable<EmpleadoApi[]> {
    return this.http.get<EmpleadoApi[]>(this.rutasApi.empleados);
  }
}
