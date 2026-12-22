import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { AutenticacionService } from '../../core/services/autenticacion.service';
import { ConfirmacionService } from '../../core/services/confirmacion.service';
import { ToastrService } from '../../core/services/toastr.service';
import { PuntosVentaService } from '../../core/services/puntos-venta.service';
import { PuntoVenta } from '../../core/models/punto-venta';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { textoRequerido } from '../../core/utils/validadores';
import { ColumnaOrdenableComponent } from '../../shared/components/columna-ordenable/columna-ordenable.component';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { FiltrosGrillaComponent } from '../../shared/components/filtros-grilla/filtros-grilla.component';
import { AccionMenu } from '../../shared/components/menu-acciones/accion-menu';
import { MenuAccionesComponent } from '../../shared/components/menu-acciones/menu-acciones.component';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { TablaComponent } from '../../shared/components/tabla/tabla.component';
import { ConPermisoDirective } from '../../shared/directives/con-permiso.directive';

@Component({
  selector: 'app-puntos-venta',
  imports: [
    ConPermisoDirective,
    ReactiveFormsModule,
    ColumnaOrdenableComponent,
    MenuAccionesComponent,
    MenuPrincipalComponent,
    EncabezadoComponent,
    FiltrosGrillaComponent,
    TablaComponent
  ],
  templateUrl: './puntos-venta.component.html'
})
export class PuntosVentaComponent {
  private readonly servicio = inject(PuntosVentaService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly toastr = inject(ToastrService);
  private readonly formularioConstructor = inject(FormBuilder);

  protected readonly grilla = new GrillaPaginada<PuntoVenta>(
    consulta => this.servicio.obtenerPagina(consulta),
    'No se pudieron cargar los puntos de venta.');
  protected readonly editando = signal<PuntoVenta | null>(null);
  protected readonly modalAbierto = signal(false);
  protected readonly guardando = signal(false);
  protected readonly tieneAcciones = ['puntos-venta.modificar', 'puntos-venta.eliminar']
    .some(permiso => this.autenticacion.tienePermiso(permiso));
  /** Los sistemas con que ARCA da de alta un punto de venta; se sugieren, pero se puede escribir otro. */
  protected readonly sistemasArca = [
    'Factura electrónica - Web Service',
    'Factura electrónica - Monotributo - Web Service',
    'Comprobantes en línea',
    'RECE para aplicativo y web services',
    'Controlador fiscal'
  ];

  protected readonly formulario = this.formularioConstructor.nonNullable.group({
    numero: this.formularioConstructor.control<number | null>(null, [Validators.required, Validators.min(1), Validators.max(99999)]),
    sistema: ['', [textoRequerido, Validators.maxLength(100)]],
    domicilio: ['', [textoRequerido, Validators.maxLength(200)]],
    nombreFantasia: ['', Validators.maxLength(150)],
    actividad: ['', [textoRequerido, Validators.maxLength(200)]]
  });

  /** Como lo muestra ARCA: cinco dígitos con ceros adelante. */
  protected formatearNumero(numero: number): string {
    return numero.toString().padStart(5, '0');
  }

  protected acciones(elemento: PuntoVenta): AccionMenu[] {
    return [
      { texto: 'Editar', permiso: 'puntos-venta.modificar', ejecutar: () => this.abrir(elemento) },
      { texto: 'Eliminar', permiso: 'puntos-venta.eliminar', peligro: true, ejecutar: () => this.eliminar(elemento) }
    ];
  }

  protected abrir(elemento?: PuntoVenta): void {
    this.editando.set(elemento ?? null);
    this.formulario.reset({
      numero: elemento?.numero ?? null,
      sistema: elemento?.sistema ?? '',
      domicilio: elemento?.domicilio ?? '',
      nombreFantasia: elemento?.nombreFantasia ?? '',
      actividad: elemento?.actividad ?? ''
    });
    this.modalAbierto.set(true);
  }

  protected cerrar(): void {
    if (!this.guardando()) {
      this.modalAbierto.set(false);
    }
  }

  protected guardar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    const valores = this.formulario.getRawValue();
    const actual = this.editando();
    const request = {
      numero: Number(valores.numero),
      sistema: valores.sistema.trim(),
      domicilio: valores.domicilio.trim(),
      nombreFantasia: valores.nombreFantasia.trim() || null,
      actividad: valores.actividad.trim()
    };
    const guardado$ = actual
      ? this.servicio.actualizar(actual.id, request)
      : this.servicio.crear(request);

    guardado$.subscribe({
      next: () => {
        this.guardando.set(false);
        this.modalAbierto.set(false);
        this.grilla.cargar();
        this.toastr.exito(actual ? 'Punto de venta actualizado.' : 'Punto de venta creado.');
      },
      error: () => this.guardando.set(false)
    });
  }

  private async eliminar(elemento: PuntoVenta): Promise<void> {
    const confirmado = await this.confirmacion.confirmar({
      titulo: `¿Eliminar el punto de venta ${this.formatearNumero(elemento.numero)}?`,
      mensaje: 'Deja de aparecer en la grilla.',
      accion: 'Eliminar',
      peligro: true
    });

    if (!confirmado) {
      return;
    }

    this.servicio.eliminar(elemento.id).subscribe({
      next: () => {
        this.grilla.cargar();
        this.toastr.exito('Punto de venta eliminado.');
      }
    });
  }
}
