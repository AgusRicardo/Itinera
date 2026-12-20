import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';

import { AutenticacionService } from '../../core/services/autenticacion.service';
import { RolesService } from '../../core/services/roles.service';
import { PermisoAdministracion, RolAdministracion } from '../../core/models/rol';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { ToastrService } from '../../core/services/toastr.service';
import { textoRequerido } from '../../core/utils/validadores';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { CasillaComponent } from '../../shared/components/casilla/casilla.component';
import { ConPermisoDirective } from '../../shared/directives/con-permiso.directive';

@Component({
  selector: 'app-roles',
  imports: [
    ConPermisoDirective,
    ReactiveFormsModule,
    MenuPrincipalComponent,
    EncabezadoComponent,
    CasillaComponent
  ],
  templateUrl: './roles.component.html'
})
export class RolesComponent {
  private readonly toastr = inject(ToastrService);
  private readonly rolesService = inject(RolesService);
  private readonly constructorFormulario = inject(FormBuilder);

  protected readonly roles = signal<RolAdministracion[]>([]);
  protected readonly permisos = signal<PermisoAdministracion[]>([]);
  protected readonly cargando = signal(true);
  protected readonly modalAbierto = signal(false);
  protected readonly guardando = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly permisosSeleccionados = signal<string[]>([]);
  protected readonly rolEditando = signal<RolAdministracion | null>(null);
  protected readonly permisoEnCurso = signal<string | null>(null);

  protected readonly puedeEditarPermisos = ['plataforma.roles.asignar-permiso', 'plataforma.roles.quitar-permiso']
    .every(permiso => inject(AutenticacionService).tienePermiso(permiso));

  protected readonly formulario = this.constructorFormulario.nonNullable.group({
    nombre: ['', textoRequerido],
    descripcion: ['', textoRequerido]
  });

  protected readonly permisosAgrupados = computed(() => {
    const grupos = new Map<string, PermisoAdministracion[]>();
    for (const permiso of this.permisos()) {
      const modulo = this.recursoDe(permiso.codigo);
      grupos.set(modulo, [...(grupos.get(modulo) ?? []), permiso]);
    }
    return Array.from(grupos.entries());
  });

  constructor() {
    this.cargarDatos();
  }

  protected abrirModal(): void {
    this.formulario.reset();
    this.permisosSeleccionados.set([]);
    this.modalAbierto.set(true);
  }

  protected cerrarModal(): void {
    this.modalAbierto.set(false);
  }

  protected alternarPermiso(codigo: string): void {
    this.permisosSeleccionados.update(permisos =>
      permisos.includes(codigo)
        ? permisos.filter(permiso => permiso !== codigo)
        : [...permisos, codigo]
    );
  }

  protected tienePermiso(codigo: string): boolean {
    return this.permisosSeleccionados().includes(codigo);
  }

  /** Los permisos de un rol agrupados por recurso: «clientes» → «ver, crear, modificar». */
  protected resumen(rol: RolAdministracion): { recurso: string; acciones: string }[] {
    const grupos = new Map<string, string[]>();
    for (const codigo of rol.permisos) {
      const recurso = this.recursoDe(codigo);
      grupos.set(recurso, [...(grupos.get(recurso) ?? []), codigo.slice(codigo.lastIndexOf('.') + 1)]);
    }

    return Array.from(grupos, ([recurso, acciones]) => ({ recurso, acciones: acciones.join(', ') }))
      .sort((uno, otro) => uno.recurso.localeCompare(otro.recurso));
  }

  /** Al administrador de la plataforma no se le editan: es quien administra la seguridad. */
  protected esEditable(rol: RolAdministracion): boolean {
    return this.puedeEditarPermisos && rol.nombre !== 'AdministradorItinera';
  }

  protected alternarPermisoDelRol(permiso: PermisoAdministracion): void {
    const rol = this.rolEditando();
    if (!rol || this.permisoEnCurso()) {
      return;
    }

    const tenia = rol.permisos.includes(permiso.codigo);
    const solicitud = tenia
      ? this.rolesService.quitarPermiso(rol.id, permiso.id)
      : this.rolesService.asignarPermiso(rol.id, permiso.id);

    this.permisoEnCurso.set(permiso.codigo);
    solicitud.subscribe({
      next: () => {
        const actualizado = {
          ...rol,
          permisos: tenia
            ? rol.permisos.filter(codigo => codigo !== permiso.codigo)
            : [...rol.permisos, permiso.codigo]
        };
        this.roles.update(roles => roles.map(item => item.id === rol.id ? actualizado : item));
        this.rolEditando.update(actual => actual ? actualizado : null);
        this.permisoEnCurso.set(null);
        this.toastr.exito(tenia ? 'Permiso quitado.' : 'Permiso asignado.');
      },
      error: () => this.permisoEnCurso.set(null)
    });
  }

  protected crear(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.guardando.set(true);

    this.rolesService.crear({
      ...this.formulario.getRawValue(),
      permisos: this.permisosSeleccionados()
    }).subscribe({
      next: () => {
        this.guardando.set(false);
        this.cerrarModal();
        this.cargarDatos();
        this.toastr.exito('Rol creado.');
      },
      error: () => this.guardando.set(false)
    });
  }

  private recursoDe(codigo: string): string {
    return codigo.slice(0, codigo.lastIndexOf('.')).replace('.', ' · ');
  }

  private cargarDatos(): void {
    this.rolesService.obtenerTodos().subscribe({
      next: roles => {
        this.roles.set(roles);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudieron cargar los roles.');
        this.cargando.set(false);
      }
    });

    this.rolesService.obtenerPermisos().subscribe({
      next: permisos => this.permisos.set(permisos),
      error: () => this.error.set('No se pudieron cargar los permisos.')
    });
  }
}
