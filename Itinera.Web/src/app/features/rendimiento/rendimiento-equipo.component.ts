import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DecimalPipe, NgTemplateOutlet } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Subscription, merge } from 'rxjs';

import { PeriodoRendimiento, etiquetasPeriodo, rangoDePeriodo } from '../../core/enums/periodo-rendimiento';
import { FiltrosRendimiento, RendimientoAgente, RendimientoEquipo } from '../../core/models/rendimiento';
import { RendimientoService } from '../../core/services/rendimiento.service';
import { ToastrService } from '../../core/services/toastr.service';
import { descargarArchivo, nombreConFecha } from '../../core/utils/descargar-archivo';
import { BotonExportarComponent } from '../../shared/components/boton-exportar/boton-exportar.component';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { SelectorComponent } from '../../shared/components/selector/selector.component';
import { OpcionSelector } from '../../shared/components/selector/opcion-selector';
import { TooltipDirective } from '../../shared/components/tooltip/tooltip.directive';
import { PrecioComponent } from '../../shared/components/precio/precio.component';
import { IconoAyudaComponent } from '../../shared/components/icono-ayuda/icono-ayuda.component';
import { columnasRendimiento, descripcionesIndicadores, etapasEmbudo, segmentosEstado } from './textos-rendimiento';

const todosLosAgentes = 0;

@Component({
  selector: 'app-rendimiento-equipo',
  imports: [
    PrecioComponent,
    ReactiveFormsModule,
    DecimalPipe,
    NgTemplateOutlet,
    MenuPrincipalComponent,
    EncabezadoComponent,
    SelectorComponent,
    BotonExportarComponent,
    TooltipDirective,
    IconoAyudaComponent,
  ],
  templateUrl: './rendimiento-equipo.component.html'
})
export class RendimientoEquipoComponent {
  private readonly servicio = inject(RendimientoService);
  private readonly toastr = inject(ToastrService);
  private consulta?: Subscription;

  protected readonly columnas = columnasRendimiento;
  protected readonly descripciones = descripcionesIndicadores;
  protected readonly etapas = etapasEmbudo;
  protected readonly segmentos = segmentosEstado;

  protected readonly periodo = new FormControl(PeriodoRendimiento.EsteMes, { nonNullable: true });
  protected readonly agente = new FormControl(todosLosAgentes, { nonNullable: true });
  protected readonly opcionesPeriodo: OpcionSelector[] = Object.entries(etiquetasPeriodo)
    .map(([id, nombre]) => ({ id: Number(id), nombre }));

  protected readonly datos = signal<RendimientoEquipo | null>(null);
  protected readonly cargando = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly exportando = signal(false);

  protected readonly opcionesAgentes = computed<OpcionSelector[]>(() => [
    { id: todosLosAgentes, nombre: 'Todos los agentes' },
    ...(this.datos()?.empleados ?? [])
  ]);

  protected readonly mayorCarga = computed(() =>
    Math.max(1, ...(this.datos()?.agentes ?? []).map(agente => this.totalAgente(agente))));

  constructor() {
    merge(this.periodo.valueChanges, this.agente.valueChanges)
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.cargar());

    this.cargar();
  }

  protected totalAgente(agente: RendimientoAgente): number {
    return this.segmentos.reduce((total, segmento) => total + segmento.valor(agente), 0);
  }

  protected porcentaje(valor: number, total: number): number {
    return total ? Math.round((valor / total) * 100) : 0;
  }

  /** Variación contra el período anterior; sin base para comparar no se muestra. */
  protected variacion(actual: number, anterior: number): number | null {
    return anterior ? Math.round(((actual - anterior) / anterior) * 100) : null;
  }

  protected variacionPuntos(actual: number | null, anterior: number | null): number | null {
    return actual === null || anterior === null ? null : Math.round(actual - anterior);
  }

  protected exportar(): void {
    this.exportando.set(true);
    this.servicio.exportar(this.filtros()).subscribe({
      next: contenido => {
        descargarArchivo(contenido, nombreConFecha('rendimiento-equipo', 'xlsx'));
        this.exportando.set(false);
      },
      error: () => {
        this.exportando.set(false);
        this.toastr.error('No se pudo exportar el rendimiento del equipo.');
      }
    });
  }

  private filtros(): FiltrosRendimiento {
    const { desde, hasta } = rangoDePeriodo(this.periodo.value);
    const empleadoId = this.agente.value;

    return {
      desde: desde.toISOString(),
      hasta: hasta.toISOString(),
      ...(empleadoId !== todosLosAgentes ? { empleadoId } : {})
    };
  }

  private cargar(): void {
    this.consulta?.unsubscribe();
    this.cargando.set(true);
    this.consulta = this.servicio.obtener(this.filtros()).subscribe({
      next: datos => {
        this.datos.set(datos);
        this.error.set(null);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudo cargar el rendimiento del equipo.');
        this.cargando.set(false);
      }
    });
  }
}
