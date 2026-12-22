import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DatePipe, DecimalPipe } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';

import { Cobranzas, CobroMensual, TramoDeuda } from '../../core/models/cobranzas';
import { CobranzasService } from '../../core/services/cobranzas.service';
import { ToastrService } from '../../core/services/toastr.service';
import { descargarArchivo, nombreConFecha } from '../../core/utils/descargar-archivo';
import { BotonExportarComponent } from '../../shared/components/boton-exportar/boton-exportar.component';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { IconoAyudaComponent } from '../../shared/components/icono-ayuda/icono-ayuda.component';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { OpcionSelector } from '../../shared/components/selector/opcion-selector';
import { SelectorComponent } from '../../shared/components/selector/selector.component';
import { TooltipDirective } from '../../shared/components/tooltip/tooltip.directive';
import { MonedaPipe } from '../../shared/pipes/moneda.pipe';
import { PrecioComponent } from '../../shared/components/precio/precio.component';

const todosLosAgentes = 0;

@Component({
  selector: 'app-cobranzas',
  imports: [
    PrecioComponent,
    ReactiveFormsModule,
    DatePipe,
    DecimalPipe,
    BotonExportarComponent,
    EncabezadoComponent,
    IconoAyudaComponent,
    MenuPrincipalComponent,
    SelectorComponent,
    TooltipDirective
  ],
  templateUrl: './cobranzas.component.html'
})
export class CobranzasComponent {
  private readonly servicio = inject(CobranzasService);
  private readonly toastr = inject(ToastrService);
  private readonly moneda = new MonedaPipe();
  private consulta?: Subscription;

  protected readonly agente = new FormControl(todosLosAgentes, { nonNullable: true });
  protected readonly datos = signal<Cobranzas | null>(null);
  protected readonly cargando = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly exportando = signal(false);

  protected readonly opcionesAgentes = computed<OpcionSelector[]>(() => [
    { id: todosLosAgentes, nombre: 'Todos los agentes' },
    ...(this.datos()?.empleados ?? [])
  ]);

  private readonly mayorTramo = computed(() =>
    Math.max(0, ...(this.datos()?.antiguedad ?? []).map(tramo => tramo.importe)));

  private readonly mayorMes = computed(() =>
    Math.max(0, ...(this.datos()?.meses ?? []).map(mes => this.totalMes(mes))));

  constructor() {
    this.agente.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => this.cargar());
    this.cargar();
  }

  protected anchoTramo(tramo: TramoDeuda): number {
    return this.porcentaje(tramo.importe, this.mayorTramo());
  }

  protected altoMes(importe: number): number {
    return this.porcentaje(importe, this.mayorMes());
  }

  protected totalMes(mes: CobroMensual): number {
    return mes.enDolares + mes.enPesos;
  }

  protected porcentajeVencido(cobranzas: Cobranzas): number {
    return Math.round(this.porcentaje(cobranzas.vencido, cobranzas.porCobrar));
  }

  protected enMiles(importe: number): string {
    return Math.round(importe).toLocaleString('es-AR');
  }

  protected describirTramo(tramo: TramoDeuda, cobranzas: Cobranzas): string {
    const facturas = `${tramo.facturas} ${tramo.facturas === 1 ? 'factura' : 'facturas'}`;

    return `${facturas}, ${Math.round(this.porcentaje(tramo.importe, cobranzas.porCobrar))}% de la deuda`;
  }

  protected describirMes(mes: CobroMensual): string {
    return `Dólares: ${this.moneda.transform(mes.enDolares)}. Pesos: ${this.moneda.transform(mes.enPesos)}`
      + (mes.pesosRecibidos ? ` (${this.moneda.transform(mes.pesosRecibidos, 0, 'ARS')})` : '');
  }

  protected exportar(): void {
    this.exportando.set(true);
    this.servicio.exportar(this.agente.value).subscribe({
      next: contenido => {
        descargarArchivo(contenido, nombreConFecha('cobranzas', 'xlsx'));
        this.exportando.set(false);
      },
      error: () => {
        this.exportando.set(false);
        this.toastr.error('No se pudieron exportar las cobranzas.');
      }
    });
  }

  protected nombreMes(mes: string): string {
    return new Date(`${mes}T00:00:00`).toLocaleDateString('es-AR', { month: 'short' }).replace('.', '');
  }

  private porcentaje(valor: number, total: number): number {
    return total ? valor / total * 100 : 0;
  }

  private cargar(): void {
    this.consulta?.unsubscribe();
    this.cargando.set(true);
    this.consulta = this.servicio.obtener(this.agente.value).subscribe({
      next: datos => {
        this.datos.set(datos);
        this.error.set(null);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudieron cargar las cobranzas.');
        this.cargando.set(false);
      }
    });
  }
}
