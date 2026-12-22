import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Propuesta } from '../../core/models/propuesta';
import { PropuestasService } from '../../core/services/propuestas.service';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { ToastrService } from '../../core/services/toastr.service';
import { AutenticacionService } from '../../core/services/autenticacion.service';
import { EstadoComponent } from '../../shared/components/estado/estado.component';
import { RespuestaCliente } from '../../core/enums/respuesta-cliente';
import { EstadoPropuesta, estadosCerrados } from '../../core/enums/estado-propuesta';
import { EstadoItinerario } from '../../core/enums/estados-vista';
import { descargarArchivo } from '../../core/utils/descargar-archivo';
import { ConPermisoDirective } from '../../shared/directives/con-permiso.directive';
import { PrecioComponent } from '../../shared/components/precio/precio.component';

@Component({
  selector: 'app-detalle-propuesta',
  imports: [
    PrecioComponent,
    ConPermisoDirective,
    RouterLink,
    DatePipe,
    MenuPrincipalComponent,
    EstadoComponent
  ],
  templateUrl: './detalle-propuesta.component.html'
})
export class DetallePropuestaComponent {
  private readonly ruta = inject(ActivatedRoute);
  private readonly propuestasService = inject(PropuestasService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly toastr = inject(ToastrService);

  protected readonly propuesta = signal<Propuesta | null>(null);
  protected readonly cargando = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly RespuestaCliente = RespuestaCliente;
  protected readonly EstadoPropuesta = EstadoPropuesta;
  protected readonly EstadoItinerario = EstadoItinerario;
  protected readonly respuesta = signal(RespuestaCliente.Aceptada);
  protected readonly procesando = signal(false);
  protected readonly descargando = signal(false);

  protected puedeCrearFactura(): boolean {
    return this.autenticacion.tienePermiso('facturacion.crear');
  }

  protected puedeRegistrarRespuesta(): boolean {
    return this.autenticacion.tienePermiso('propuestas.registrar-respuesta');
  }

  protected puedeEditarItinerario(): boolean {
    return this.autenticacion.tienePermiso('itinerarios.editar');
  }

  protected puedeGenerarConIa(): boolean {
    return this.autenticacion.tienePermiso('itinerarios.generar-ia');
  }

  protected editable(): boolean {
    const estado = this.propuesta()?.estado;

    return !estadosCerrados.includes(estado ?? '');
  }

  protected puedeEditarPropuesta(): boolean {
    return this.editable() && this.autenticacion.tienePermiso('propuestas.editar');
  }

  protected nombresDestinos(): string {
    return (this.propuesta()?.destinos ?? [])
      .map(destino => destino.descripcion.split(',')[0])
      .join(' · ');
  }

  protected cantidadListos(): number {
    return this.propuesta()?.destinos.filter(destino => !destino.faltantes.length).length ?? 0;
  }

  protected destinosPendientes(): string {
    return (this.propuesta()?.destinos ?? [])
      .filter(destino => destino.faltantes.length)
      .map(destino => destino.descripcion)
      .join(' · ');
  }

  protected porcentajePresupuesto(): number {
    const propuesta = this.propuesta();

    return propuesta ? Math.min(100, propuesta.presupuestoUsado / propuesta.presupuesto * 100) : 0;
  }

  protected puedePresentar(): boolean {
    return this.autenticacion.tienePermiso('propuestas.presentar');
  }

  constructor() {
    const id = Number(this.ruta.snapshot.paramMap.get('id'));

    this.propuestasService.obtenerPorId(id).subscribe({
      next: propuesta => {
        this.propuesta.set(propuesta);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudo cargar la propuesta.');
        this.cargando.set(false);
      }
    });
  }

  protected descargarPdf(): void {
    const actual = this.propuesta();
    if (!actual) {
      return;
    }

    this.descargando.set(true);
    this.propuestasService.descargarPdf(actual.id).subscribe({
      next: contenido => {
        descargarArchivo(contenido, `propuesta-${actual.id}.pdf`);
        this.descargando.set(false);
      },
      error: () => {
        this.toastr.error('No se pudo descargar el PDF.');
        this.descargando.set(false);
      }
    });
  }

  protected presentar(): void {
    const actual = this.propuesta();
    if (!actual) {
      return;
    }

    this.procesando.set(true);
    this.error.set(null);

    this.propuestasService.presentar(actual.id).subscribe({
      next: propuesta => {
        this.propuesta.set(propuesta);
        this.procesando.set(false);
        this.toastr.exito('Propuesta presentada.');
      },
      error: () => this.procesando.set(false)
    });
  }

  protected registrarRespuesta(): void {
    const actual = this.propuesta();
    if (!actual) {
      return;
    }

    this.procesando.set(true);
    this.error.set(null);

    this.propuestasService.registrarRespuesta(actual.id, this.respuesta()).subscribe({
      next: propuesta => {
        this.propuesta.set(propuesta);
        this.procesando.set(false);
        this.toastr.exito('Respuesta registrada.');
      },
      error: () => this.procesando.set(false)
    });
  }
}
