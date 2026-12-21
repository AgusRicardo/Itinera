import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { AutenticacionService } from '../../core/services/autenticacion.service';
import { ConceptosService } from '../../core/services/conceptos.service';
import { Concepto } from '../../core/models/concepto';
import { ToastrService } from '../../core/services/toastr.service';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { ColumnaOrdenableComponent } from '../../shared/components/columna-ordenable/columna-ordenable.component';
import { InputMonedaComponent } from '../../shared/components/input-moneda/input-moneda.component';
import { MenuAccionesComponent } from '../../shared/components/menu-acciones/menu-acciones.component';
import { AccionMenu } from '../../shared/components/menu-acciones/accion-menu';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { ConfirmacionService } from '../../core/services/confirmacion.service';
import { textoRequerido } from '../../core/utils/validadores';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { FiltrosGrillaComponent } from '../../shared/components/filtros-grilla/filtros-grilla.component';
import { TablaComponent } from '../../shared/components/tabla/tabla.component';
import { ConPermisoDirective } from '../../shared/directives/con-permiso.directive';
import { PrecioComponent } from '../../shared/components/precio/precio.component';

@Component({
  selector: 'app-conceptos',
  imports: [
    PrecioComponent,
    ConPermisoDirective,
    ReactiveFormsModule,
    ColumnaOrdenableComponent,
    InputMonedaComponent,
    MenuAccionesComponent,
    MenuPrincipalComponent,
    EncabezadoComponent,
    FiltrosGrillaComponent,
    TablaComponent
  ],
  templateUrl: './conceptos.component.html'
})
export class ConceptosComponent {
  private readonly conceptosService = inject(ConceptosService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly toastr = inject(ToastrService);
  private readonly formularioConstructor = inject(FormBuilder);

  protected readonly grilla = new GrillaPaginada<Concepto>(
    consulta => this.conceptosService.obtenerPagina(consulta),
    'No se pudieron cargar los conceptos.');
  protected readonly editando = signal<Concepto | null>(null);
  protected readonly modalAbierto = signal(false);
  protected readonly guardando = signal(false);
  protected readonly tieneAcciones = ['conceptos.modificar', 'conceptos.eliminar']
    .some(permiso => this.autenticacion.tienePermiso(permiso));

  protected readonly formulario = this.formularioConstructor.nonNullable.group({
    descripcion: ['', [textoRequerido, Validators.maxLength(300)]],
    esDescuento: [false],
    esPorcentaje: [false],
    precio: [0, [Validators.required, Validators.min(0)]],
    porcentaje: [10, [Validators.required, Validators.min(0.01), Validators.max(100)]]
  });

  protected acciones(concepto: Concepto): AccionMenu[] {
    return [
      { texto: 'Editar', permiso: 'conceptos.modificar', ejecutar: () => this.abrir(concepto) },
      { texto: 'Eliminar', permiso: 'conceptos.eliminar', peligro: true, ejecutar: () => this.eliminar(concepto) }
    ];
  }

  protected abrir(concepto?: Concepto): void {
    this.editando.set(concepto ?? null);
    this.formulario.reset({
      descripcion: concepto?.descripcion ?? '',
      esDescuento: concepto?.esDescuento ?? false,
      esPorcentaje: concepto?.porcentaje != null,
      precio: concepto?.precio ?? 0,
      porcentaje: concepto?.porcentaje ?? 10
    });
    this.modalAbierto.set(true);
  }

  protected faltaImporteDelDescuento(): boolean {
    const { esDescuento, esPorcentaje, precio } = this.formulario.getRawValue();

    return esDescuento && !esPorcentaje && !precio;
  }

  protected cerrar(): void {
    if (!this.guardando()) {
      this.modalAbierto.set(false);
    }
  }

  protected guardar(): void {
    const { descripcion, esDescuento, esPorcentaje, precio, porcentaje } = this.formulario.getRawValue();
    if (this.formulario.invalid || this.faltaImporteDelDescuento()) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    const concepto = this.editando();
    const request = {
      descripcion: descripcion.trim(),
      precio: esPorcentaje ? 0 : precio,
      porcentaje: esPorcentaje ? porcentaje : null,
      esDescuento
    };
    const guardado$ = concepto
      ? this.conceptosService.actualizar(concepto.id, request)
      : this.conceptosService.crear(request);

    guardado$.subscribe({
      next: () => {
        this.guardando.set(false);
        this.modalAbierto.set(false);
        this.grilla.cargar();
        this.toastr.exito(concepto ? 'Concepto actualizado.' : 'Concepto creado.');
      },
      error: () => this.guardando.set(false)
    });
  }

  private async eliminar(concepto: Concepto): Promise<void> {
    const confirmado = await this.confirmacion.confirmar({
      titulo: `¿Eliminar el concepto ${concepto.descripcion}?`,
      mensaje: 'Las facturas ya creadas no cambian.',
      accion: 'Eliminar',
      peligro: true
    });

    if (!confirmado) {
      return;
    }

    this.conceptosService.eliminar(concepto.id).subscribe({
      next: () => {
        this.grilla.cargar();
        this.toastr.exito('Concepto eliminado.');
      }
    });
  }
}
