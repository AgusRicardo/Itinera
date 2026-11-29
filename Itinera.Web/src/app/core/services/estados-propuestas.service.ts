import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { RutasApiService } from './rutas-api.service';
import { EstadoPropuestaCatalogo } from '../models/estados';

@Injectable({ providedIn: 'root' })
export class EstadosPropuestasService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerTodos(): Observable<EstadoPropuestaCatalogo[]> {
    return this.http.get<EstadoPropuestaCatalogo[]>(this.rutasApi.estadosPropuestas);
  }
}
