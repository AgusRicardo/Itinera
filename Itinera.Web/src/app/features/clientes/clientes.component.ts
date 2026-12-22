import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { map } from 'rxjs';

import { ClientesService } from '../../core/services/clientes.service';
import { ClienteApi, ResumenClientes } from '../../core/models/cliente';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { ColumnaOrdenableComponent } from '../../shared/components/columna-ordenable/columna-ordenable.component';
import { MenuAccionesComponent } from '../../shared/components/menu-acciones/menu-acciones.component';
import { AccionMenu } from '../../shared/components/menu-acciones/accion-menu';
import { EstadoComponent } from '../../shared/components/estado/estado.component';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { AutenticacionService } from '../../core/services/autenticacion.service';

import { ConfirmacionService } from '../../core/services/confirmacion.service';
import { ToastrService } from '../../core/services/toastr.service';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { FiltrosGrillaComponent } from '../../shared/components/filtros-grilla/filtros-grilla.component';
import { TablaComponent } from '../../shared/components/tabla/tabla.component';
import { FiltrosGrilla } from '../../core/models/pagina';
import { ClienteVista } from './cliente-vista';
import { EstadoRegistro } from '../../core/enums/estados-vista';
import { ConPermisoDirective } from '../../shared/directives/con-permiso.directive';
import { FormularioClienteComponent } from './formulario-cliente.component';
import { nombresTipoDocumento } from '../../core/enums/tipo-documento';
import { formatearDocumento } from '../../core/utils/documento';

@Component({
  selector: 'app-clientes',
  imports: [
    ConPermisoDirective,
    FormularioClienteComponent,
    DatePipe,
    ColumnaOrdenableComponent,
    MenuAccionesComponent,
    EstadoComponent,
    MenuPrincipalComponent,
    EncabezadoComponent,
    FiltrosGrillaComponent,
    TablaComponent
  ],
  templateUrl: './clientes.component.html'
})
export class ClientesComponent {
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly toastr = inject(ToastrService);
  private readonly clientesService = inject(ClientesService);
  private readonly autenticacion = inject(AutenticacionService);

  protected readonly grilla = new GrillaPaginada<ClienteVista>(
    consulta => this.clientesService.obtenerPagina(consulta).pipe(map(pagina => ({
      ...pagina,
      elementos: pagina.elementos.map(cliente => this.convertirCliente(cliente))
    }))),
    'No se pudieron cargar los clientes.');
  protected readonly resumen = signal<ResumenClientes>({
    total: 0,
    activos: 0,
    conPropuestas: 0,
    nuevosEsteMes: 0
  });
  protected readonly editor = signal<ClienteVista | 'nuevo' | null>(null);
  protected readonly clienteEnEdicion = computed(() => {
    const editor = this.editor();

    return editor && editor !== 'nuevo'
      ? {
        id: editor.id,
        nombre: editor.nombrePrincipal,
        apellido: editor.apellido,
        email: editor.email,
        telefono: editor.telefono,
        categoriaIvaId: editor.categoriaIvaId,
        tipoDocumento: editor.tipoDocumento,
        numeroDocumento: editor.numeroDocumento
      }
      : null;
  });

  protected readonly estados = [
    { id: 1, descripcion: EstadoRegistro.Activo },
    { id: 2, descripcion: EstadoRegistro.Inactivo }
  ];

  protected filtrar(filtros: FiltrosGrilla): void {
    const estados = filtros['estadoIds'] as number[];

    this.grilla.filtrar({
      texto: filtros['texto'],
      activo: estados.length === 1 ? estados[0] === 1 : ''
    });
  }

  protected readonly tieneAcciones = ['clientes.modificar', 'clientes.cambiar-estado']
    .some(permiso => this.autenticacion.tienePermiso(permiso));

  protected acciones(cliente: ClienteVista): AccionMenu[] {
    return [
      { texto: 'Editar', permiso: 'clientes.modificar', ejecutar: () => this.abrirEdicion(cliente) },
      cliente.estado === EstadoRegistro.Activo
        ? { texto: 'Desactivar', permiso: 'clientes.cambiar-estado', peligro: true, ejecutar: () => this.desactivar(cliente) }
        : { texto: 'Activar', permiso: 'clientes.cambiar-estado', ejecutar: () => this.activar(cliente) }
    ];
  }

  constructor() {
    this.cargarResumen();
  }

  protected abrirNuevo(): void {
    this.editor.set('nuevo');
  }

  protected abrirEdicion(cliente: ClienteVista): void {
    this.editor.set(cliente);
  }

  protected cerrarEditor(): void {
    this.editor.set(null);
  }

  protected alGuardar(): void {
    this.cerrarEditor();
    this.recargar();
  }

  private async desactivar(cliente: ClienteVista): Promise<void> {
    const confirmado = await this.confirmacion.confirmar({
      titulo: `¿Desactivar a ${cliente.nombre}?`,
      mensaje: 'Va a seguir en la grilla como inactivo, pero no se podrá elegir en propuestas nuevas.',
      accion: 'Desactivar',
      peligro: true
    });

    if (!confirmado) {
      return;
    }

    this.clientesService.desactivar(cliente.id).subscribe(() => {
      this.recargar();
      this.toastr.exito('Cliente desactivado.');
    });
  }

  private activar(cliente: ClienteVista): void {
    this.clientesService.actualizar(cliente.id, {
      nombre: cliente.nombrePrincipal,
      apellido: cliente.apellido,
      email: cliente.email,
      telefono: cliente.telefono,
      activo: true
    }).subscribe({
      next: () => {
        this.recargar();
        this.toastr.exito('Cliente activado.');
      }
    });
  }

  private recargar(): void {
    this.grilla.cargar();
    this.cargarResumen();
  }

  private cargarResumen(): void {
    this.clientesService.obtenerResumen().subscribe(resumen => this.resumen.set(resumen));
  }

  private convertirCliente(cliente: ClienteApi): ClienteVista {
    return {
      id: cliente.id,
      nombre: `${cliente.nombre} ${cliente.apellido ?? ''}`.trim(),
      nombrePrincipal: cliente.nombre,
      apellido: cliente.apellido ?? '',
      email: cliente.email,
      telefono: cliente.telefono,
      categoriaIvaId: cliente.categoriaIvaId ?? null,
      categoriaIva: cliente.categoriaIva ?? null,
      tipoDocumento: cliente.tipoDocumento ?? null,
      numeroDocumento: cliente.numeroDocumento ?? null,
      documento: cliente.tipoDocumento && cliente.numeroDocumento
        ? `${nombresTipoDocumento[cliente.tipoDocumento]} ${formatearDocumento(cliente.tipoDocumento, cliente.numeroDocumento)}`
        : '',
      propuestas: cliente.cantidadPropuestas ?? 0,
      ultimaGestion: cliente.ultimaGestion ?? null,
      estado: cliente.activo === false ? EstadoRegistro.Inactivo : EstadoRegistro.Activo
    };
  }
}
