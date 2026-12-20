import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';

import { FiltrosGrilla } from '../../core/models/pagina';
import { RegistroAuditoria } from '../../core/models/registro-auditoria';
import { AuditoriaService } from '../../core/services/auditoria.service';
import { ToastrService } from '../../core/services/toastr.service';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { BotonExportarComponent } from '../../shared/components/boton-exportar/boton-exportar.component';
import { OpcionBuscable } from '../../shared/components/buscador-opciones/opcion-buscable';
import { ColumnaOrdenableComponent } from '../../shared/components/columna-ordenable/columna-ordenable.component';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { FiltrosGrillaComponent } from '../../shared/components/filtros-grilla/filtros-grilla.component';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { TablaComponent } from '../../shared/components/tabla/tabla.component';

@Component({
  selector: 'app-auditoria',
  imports: [
    DatePipe,
    BotonExportarComponent,
    ColumnaOrdenableComponent,
    EncabezadoComponent,
    FiltrosGrillaComponent,
    MenuPrincipalComponent,
    TablaComponent
  ],
  templateUrl: './auditoria.component.html'
})
export class AuditoriaComponent {
  private readonly auditoriaService = inject(AuditoriaService);
  private readonly toastr = inject(ToastrService);
  private filtros: FiltrosGrilla = {};

  protected readonly grilla = new GrillaPaginada<RegistroAuditoria>(
    consulta => this.auditoriaService.obtenerPagina(consulta),
    'No se pudo cargar la auditoría.');
  protected readonly usuarios = signal<OpcionBuscable[]>([]);
  protected readonly elemento = signal<RegistroAuditoria | null>(null);

  protected readonly tipos = [
    { id: 1, descripcion: 'Altas' },
    { id: 2, descripcion: 'Modificaciones' },
    { id: 3, descripcion: 'Bajas' },
    { id: 4, descripcion: 'Propuestas' },
    { id: 5, descripcion: 'Facturación' },
    { id: 6, descripcion: 'Sesiones' }
  ];

  constructor() {
    this.auditoriaService.obtenerUsuarios().subscribe(usuarios => this.usuarios.set(usuarios));
  }

  protected filtrar(filtros: FiltrosGrilla): void {
    this.filtros = {
      texto: filtros['texto'],
      tipos: filtros['estadoIds'],
      usuarioId: filtros['clienteId'],
      desde: filtros['desde'],
      hasta: filtros['hasta']
    };
    this.elemento.set(null);
    this.aplicar();
  }

  /** Muestra todo lo que pasó con un elemento desde que se creó, sin los demás filtros. */
  protected verHistoria(registro: RegistroAuditoria | null): void {
    this.elemento.set(registro);
    this.aplicar();
  }

  protected tieneHistoria(registro: RegistroAuditoria): boolean {
    return registro.entidad !== 'Sesion';
  }

  protected cambios(registro: RegistroAuditoria): string[] {
    return registro.detalle ? registro.detalle.split('; ') : [];
  }

  protected exportar(): void {
    this.grilla.exportar(filtros => this.auditoriaService.exportar(filtros), 'auditoria').subscribe({
      error: () => this.toastr.error('No se pudo exportar la auditoría.')
    });
  }

  private aplicar(): void {
    const elemento = this.elemento();

    this.grilla.filtrar(elemento
      ? { entidad: elemento.entidad, entidadId: elemento.entidadId }
      : this.filtros);
  }
}
