import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Factura } from '../models/factura';
import { ConsultaPagina, FiltrosGrilla, Pagina } from '../models/pagina';
import { RutasApiService } from './rutas-api.service';
import { CrearFacturaRequest, LetraFactura, ModificarPagoRequest, RegistrarPagoRequest } from '../models/factura';

@Injectable({ providedIn: 'root' })
export class FacturasService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  exportar(consulta: FiltrosGrilla): Observable<Blob> {
    return this.http.get(this.rutasApi.exportar(this.rutasApi.facturas), { params: consulta, responseType: 'blob' });
  }

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<Factura>> {
    return this.http.get<Pagina<Factura>>(this.rutasApi.paginado(this.rutasApi.facturas), { params: consulta });
  }

  obtenerTodas(): Observable<Factura[]> {
    return this.http.get<Factura[]>(this.rutasApi.facturas);
  }

  obtenerPorId(id: number): Observable<Factura> {
    return this.http.get<Factura>(this.rutasApi.facturaPorId(id));
  }

  crear(request: CrearFacturaRequest): Observable<Factura> {
    return this.http.post<Factura>(this.rutasApi.facturas, request);
  }

  registrarPago(id: number, request: RegistrarPagoRequest): Observable<Factura> {
    return this.http.post<Factura>(this.rutasApi.pagosFactura(id), request);
  }

  obtenerLetra(propuestaId: number): Observable<LetraFactura> {
    return this.http.get<LetraFactura>(this.rutasApi.letraFactura, { params: { propuestaId } });
  }

  modificarPago(id: number, pagoId: number, request: ModificarPagoRequest): Observable<Factura> {
    return this.http.put<Factura>(this.rutasApi.pagoFactura(id, pagoId), request);
  }

  anular(id: number): Observable<void> {
    return this.http.post<void>(this.rutasApi.anularFactura(id), {});
  }

  descargarPdf(id: number): Observable<Blob> {
    return this.http.get(this.rutasApi.pdfFactura(id), { responseType: 'blob' });
  }
}
