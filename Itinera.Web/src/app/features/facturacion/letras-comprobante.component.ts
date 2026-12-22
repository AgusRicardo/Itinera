import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { AutenticacionService } from '../../core/services/autenticacion.service';
import { ConfirmacionService } from '../../core/services/confirmacion.service';
import { ToastrService } from '../../core/services/toastr.service';
import { LetrasComprobanteService } from '../../core/services/letras-comprobante.service';
import { ReglaLetraComprobante, categoriasReceptor, condicionesEmisor, letrasPorEmisorYReceptor } from '../../core/models/regla-letra-comprobante';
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
  selector: 'app-letras-comprobante',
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
  templateUrl: './letras-comprobante.component.html'
})
export class LetrasComprobanteComponent {
  private readonly servicio = inject(LetrasComprobanteService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly toastr = inject(ToastrService);
  private readonly formularioConstructor = inject(FormBuilder);

  protected readonly grilla = new GrillaPaginada<ReglaLetraComprobante>(
    consulta => this.servicio.obtenerPagina(consulta),
    'No se pudieron cargar las letras por emisor y receptor.');
  protected readonly editando = signal<ReglaLetraComprobante | null>(null);
  protected readonly modalAbierto = signal(false);
  protected readonly guardando = signal(false);
  protected readonly tieneAcciones = ['letras-comprobante.modificar', 'letras-comprobante.eliminar']
    .some(permiso => this.autenticacion.tienePermiso(permiso));
  protected readonly letras = letrasPorEmisorYReceptor;
  protected readonly condicionesEmisor = condicionesEmisor;
  protected readonly categoriasReceptor = categoriasReceptor;

  protected readonly formulario = this.formularioConstructor.nonNullable.group({
    emisor: ['', [textoRequerido, Validators.maxLength(150)]],
    receptor: ['', [textoRequerido, Validators.maxLength(150)]],
    letra: ['B', Validators.required]
  });

  protected acciones(elemento: ReglaLetraComprobante): AccionMenu[] {
    return [
      { texto: 'Editar', permiso: 'letras-comprobante.modificar', ejecutar: () => this.abrir(elemento) },
      { texto: 'Eliminar', permiso: 'letras-comprobante.eliminar', peligro: true, ejecutar: () => this.eliminar(elemento) }
    ];
  }

  protected abrir(elemento?: ReglaLetraComprobante): void {
    this.editando.set(elemento ?? null);
    this.formulario.reset({
      emisor: elemento?.emisor ?? '',
      receptor: elemento?.receptor ?? '',
      letra: elemento?.letra ?? 'B'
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
      emisor: valores.emisor.trim(),
      receptor: valores.receptor.trim(),
      letra: valores.letra
    };
    const guardado$ = actual
      ? this.servicio.actualizar(actual.id, request)
      : this.servicio.crear(request);

    guardado$.subscribe({
      next: () => {
        this.guardando.set(false);
        this.modalAbierto.set(false);
        this.grilla.cargar();
        this.toastr.exito(actual ? 'Letra actualizada.' : 'Letra creada.');
      },
      error: () => this.guardando.set(false)
    });
  }

  private async eliminar(elemento: ReglaLetraComprobante): Promise<void> {
    const confirmado = await this.confirmacion.confirmar({
      titulo: `¿Eliminar la letra de ${elemento.emisor} a ${elemento.receptor}?`,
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
        this.toastr.exito('Letra eliminada.');
      }
    });
  }
}
