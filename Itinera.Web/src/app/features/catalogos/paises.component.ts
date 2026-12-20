import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';

import { PaisesService } from '../../core/services/paises.service';
import { Pais } from '../../core/models/pais';
import { ConfirmacionService } from '../../core/services/confirmacion.service';
import { ToastrService } from '../../core/services/toastr.service';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { textoRequerido } from '../../core/utils/validadores';
import { ColumnaOrdenableComponent } from '../../shared/components/columna-ordenable/columna-ordenable.component';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { FiltrosGrillaComponent } from '../../shared/components/filtros-grilla/filtros-grilla.component';
import { MenuAccionesComponent } from '../../shared/components/menu-acciones/menu-acciones.component';
import { AccionMenu } from '../../shared/components/menu-acciones/accion-menu';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { ModalComponent } from '../../shared/components/modal/modal.component';
import { TablaComponent } from '../../shared/components/tabla/tabla.component';
import { ConPermisoDirective } from '../../shared/directives/con-permiso.directive';

@Component({
  selector: 'app-paises',
  imports: [
    ConPermisoDirective,
    ReactiveFormsModule,
    ColumnaOrdenableComponent,
    EncabezadoComponent,
    FiltrosGrillaComponent,
    MenuAccionesComponent,
    MenuPrincipalComponent,
    ModalComponent,
    TablaComponent
  ],
  templateUrl: './paises.component.html'
})
export class PaisesComponent {
  private readonly servicio = inject(PaisesService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly toastr = inject(ToastrService);
  private readonly constructorFormulario = inject(FormBuilder);

  protected readonly grilla = new GrillaPaginada<Pais>(
    consulta => this.servicio.obtenerPagina(consulta),
    'No se pudieron cargar los países.');
  protected readonly editando = signal<Pais | null>(null);
  protected readonly modal = signal(false);
  protected readonly guardando = signal(false);

  protected readonly formulario = this.constructorFormulario.nonNullable.group({
    nombre: ['', textoRequerido]
  });

  protected acciones(pais: Pais): AccionMenu[] {
    return [
      { texto: 'Editar', permiso: 'paises.modificar', ejecutar: () => this.abrir(pais) },
      { texto: 'Eliminar', permiso: 'paises.eliminar', peligro: true, ejecutar: () => this.eliminar(pais) }
    ];
  }

  protected abrir(pais?: Pais): void {
    this.editando.set(pais ?? null);
    this.formulario.reset({ nombre: pais?.nombre ?? '' });
    this.modal.set(true);
  }

  protected cerrar(): void {
    if (!this.guardando()) {
      this.modal.set(false);
    }
  }

  protected guardar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    const pais = this.editando();
    const nombre = this.formulario.controls.nombre.value.trim();
    const solicitud = pais
      ? this.servicio.actualizar(pais.id, nombre)
      : this.servicio.crear(nombre);

    solicitud.subscribe({
      next: () => {
        this.guardando.set(false);
        this.modal.set(false);
        this.grilla.cargar();
        this.toastr.exito(pais ? 'País actualizado.' : 'País creado.');
      },
      error: () => this.guardando.set(false)
    });
  }

  private async eliminar(pais: Pais): Promise<void> {
    const confirmado = await this.confirmacion.confirmar({
      titulo: `¿Eliminar ${pais.nombre}?`,
      mensaje: 'También dejan de aparecer sus ciudades, destinos y actividades. Las propuestas que ya lo usan no cambian.',
      accion: 'Eliminar',
      peligro: true
    });

    if (!confirmado) {
      return;
    }

    this.servicio.eliminar(pais.id).subscribe(() => {
      this.grilla.cargar();
      this.toastr.exito('País eliminado.');
    });
  }
}
