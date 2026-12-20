import { Injectable, inject } from '@angular/core';
import { SIN_AVISO } from '../interceptors/interceptor-token';
import { HttpClient, HttpContext } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Propuesta } from '../models/propuesta';
import { ConsultaPagina, FiltrosGrilla, Pagina } from '../models/pagina';
import { RutasApiService } from './rutas-api.service';
import { IntensidadViaje } from '../enums/intensidad-viaje';
import { RespuestaCliente } from '../enums/respuesta-cliente';
import { ActualizarPropuestaRequest, CrearPropuestaRequest, GuardarItinerarioRequest, ResumenPropuestas } from '../models/propuesta';
import { AlternativaItinerario, AlternativaDia } from '../models/alternativa-itinerario';

@Injectable({ providedIn: 'root' })
export class PropuestasService {
  private readonly http = inject(HttpClient);
  private readonly rutasApi = inject(RutasApiService);

  exportar(consulta: FiltrosGrilla): Observable<Blob> {
    return this.http.get(this.rutasApi.exportar(this.rutasApi.propuestas), { params: consulta, responseType: 'blob' });
  }

  obtenerPagina(consulta: ConsultaPagina): Observable<Pagina<Propuesta>> {
    return this.http.get<Pagina<Propuesta>>(this.rutasApi.paginado(this.rutasApi.propuestas), { params: consulta });
  }

  obtenerResumen(): Observable<ResumenPropuestas> {
    return this.http.get<ResumenPropuestas>(this.rutasApi.resumen(this.rutasApi.propuestas));
  }

  obtenerTodas(): Observable<Propuesta[]> {
    return this.http.get<Propuesta[]>(this.rutasApi.propuestas);
  }

  obtenerPorId(id: number): Observable<Propuesta> {
    return this.http.get<Propuesta>(this.rutasApi.propuestaPorId(id));
  }

  crear(request: CrearPropuestaRequest): Observable<Propuesta> {
    return this.http.post<Propuesta>(this.rutasApi.propuestas, request);
  }

  actualizar(id: number, request: ActualizarPropuestaRequest): Observable<Propuesta> {
    return this.http.put<Propuesta>(this.rutasApi.propuestaPorId(id), request);
  }

  presentar(id: number): Observable<Propuesta> {
    return this.http.post<Propuesta>(this.rutasApi.presentarPropuesta(id), {});
  }

  registrarRespuesta(id: number, respuesta: RespuestaCliente): Observable<Propuesta> {
    return this.http.post<Propuesta>(this.rutasApi.registrarRespuesta(id), { respuesta });
  }

  descargarPdf(id: number): Observable<Blob> {
    return this.http.get(this.rutasApi.pdfPropuesta(id), { responseType: 'blob' });
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(this.rutasApi.eliminarPropuesta(id));
  }

  guardarItinerario(
    id: number,
    destinoId: number,
    request: GuardarItinerarioRequest
  ): Observable<Propuesta> {
    return this.http.put<Propuesta>(this.rutasApi.itinerarioDeDestino(id, destinoId), request);
  }

  generarAlternativas(
    id: number,
    destinoId: number,
    preferencias: string
  ): Observable<AlternativaItinerario[]> {
    return this.http.post<AlternativaItinerario[]>(
      `${this.rutasApi.itinerarioDeDestino(id, destinoId)}/alternativas`,
      { preferencias },
      { context: new HttpContext().set(SIN_AVISO, true) }
    );
  }

  aplicarAlternativa(
    id: number,
    destinoId: number,
    alternativa: AlternativaItinerario
  ): Observable<Propuesta> {
    return this.http.post<Propuesta>(
      `${this.rutasApi.itinerarioDeDestino(id, destinoId)}/aplicar-alternativa`,
      { alternativa }
    );
  }

  generarAlternativasDia(
    id: number,
    destinoId: number,
    fecha: string,
    instrucciones: string
  ): Observable<AlternativaDia[]> {
    return this.http.post<AlternativaDia[]>(
      `${this.rutasApi.itinerarioDeDestino(id, destinoId)}/dia/alternativas`,
      { fecha, instrucciones }
    );
  }

  aplicarAlternativaDia(
    id: number,
    destinoId: number,
    alternativa: AlternativaDia
  ): Observable<Propuesta> {
    return this.http.post<Propuesta>(
      `${this.rutasApi.itinerarioDeDestino(id, destinoId)}/dia/aplicar-alternativa`,
      { alternativa }
    );
  }

  generarCambioDestino(
    id: number,
    destinoId: number,
    nuevoDestinoId: number,
    preferencias: string
  ): Observable<AlternativaItinerario[]> {
    return this.http.post<AlternativaItinerario[]>(
      `${this.rutasApi.cambiarDestino(id, destinoId)}/alternativas`,
      { nuevoDestinoId, preferencias },
      { context: new HttpContext().set(SIN_AVISO, true) }
    );
  }

  cambiarDestino(
    id: number,
    destinoId: number,
    nuevoDestinoId: number,
    alternativa: AlternativaItinerario
  ): Observable<Propuesta> {
    return this.http.post<Propuesta>(
      this.rutasApi.cambiarDestino(id, destinoId),
      { nuevoDestinoId, alternativa }
    );
  }
}
