import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { MedioPago } from '../models/factura';
import { RutasApiService } from './rutas-api.service';

@Injectable({ providedIn: 'root' })
export class MediosPagoService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  obtenerTodos(): Observable<MedioPago[]> {
    return this.http.get<MedioPago[]>(this.rutasApi.mediosPago);
  }
}
