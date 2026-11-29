import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { RutasApiService } from './rutas-api.service';
import { EstadoFacturaCatalogo } from '../models/estados';

@Injectable({ providedIn: 'root' })
export class EstadosFacturasService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerTodos(): Observable<EstadoFacturaCatalogo[]> {
    return this.http.get<EstadoFacturaCatalogo[]>(this.rutasApi.estadosFacturas);
  }
}
