import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { AutenticacionService } from '../../core/services/autenticacion.service';
import { ConfirmacionService } from '../../core/services/confirmacion.service';
import { ToastrService } from '../../core/services/toastr.service';
import { CategoriasIvaService } from '../../core/services/categorias-iva.service';
import { CategoriaIva, letrasComprobante } from '../../core/models/categoria-iva';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { TipoDocumento, nombresTipoDocumento } from '../../core/enums/tipo-documento';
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
  selector: 'app-categorias-iva',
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
  templateUrl: './categorias-iva.component.html'
})
export class CategoriasIvaComponent {
  private readonly servicio = inject(CategoriasIvaService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly toastr = inject(ToastrService);
  private readonly formularioConstructor = inject(FormBuilder);

  protected readonly grilla = new GrillaPaginada<CategoriaIva>(
    consulta => this.servicio.obtenerPagina(consulta),
    'No se pudieron cargar las categorías de IVA.');
  protected readonly editando = signal<CategoriaIva | null>(null);
  protected readonly modalAbierto = signal(false);
  protected readonly guardando = signal(false);
  protected readonly tieneAcciones = ['categorias-iva.modificar', 'categorias-iva.eliminar']
    .some(permiso => this.autenticacion.tienePermiso(permiso));
  protected readonly letras = letrasComprobante;
  protected readonly tiposDocumento = [TipoDocumento.Cuit, TipoDocumento.Dni];
  protected readonly nombresTipoDocumento = nombresTipoDocumento;

  protected readonly formulario = this.formularioConstructor.nonNullable.group({
    codigoArca: this.formularioConstructor.control<number | null>(null, [Validators.required, Validators.min(1), Validators.max(999)]),
    nombre: ['', [textoRequerido, Validators.maxLength(100)]],
    abreviatura: ['', [textoRequerido, Validators.maxLength(20)]],
    letraComprobante: ['B', Validators.required],
    tipoDocumento: [TipoDocumento.Cuit, Validators.required]
  });

  protected acciones(elemento: CategoriaIva): AccionMenu[] {
    return [
      { texto: 'Editar', permiso: 'categorias-iva.modificar', ejecutar: () => this.abrir(elemento) },
      { texto: 'Eliminar', permiso: 'categorias-iva.eliminar', peligro: true, ejecutar: () => this.eliminar(elemento) }
    ];
  }

  protected abrir(elemento?: CategoriaIva): void {
    this.editando.set(elemento ?? null);
    this.formulario.reset({
      codigoArca: elemento?.codigoArca ?? null,
      nombre: elemento?.nombre ?? '',
      abreviatura: elemento?.abreviatura ?? '',
      letraComprobante: elemento?.letraComprobante ?? 'B',
      tipoDocumento: elemento?.tipoDocumento ?? TipoDocumento.Cuit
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
      codigoArca: Number(valores.codigoArca),
      nombre: valores.nombre.trim(),
      abreviatura: valores.abreviatura.trim(),
      letraComprobante: valores.letraComprobante,
      tipoDocumento: valores.tipoDocumento
    };
    const guardado$ = actual
      ? this.servicio.actualizar(actual.id, request)
      : this.servicio.crear(request);

    guardado$.subscribe({
      next: () => {
        this.guardando.set(false);
        this.modalAbierto.set(false);
        this.grilla.cargar();
        this.toastr.exito(actual ? 'Categoría actualizada.' : 'Categoría creada.');
      },
      error: () => this.guardando.set(false)
    });
  }

  private async eliminar(elemento: CategoriaIva): Promise<void> {
    const confirmado = await this.confirmacion.confirmar({
      titulo: `¿Eliminar la categoría ${elemento.nombre}?`,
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
        this.toastr.exito('Categoría eliminada.');
      }
    });
  }
}
