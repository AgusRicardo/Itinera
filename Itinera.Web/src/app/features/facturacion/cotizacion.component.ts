import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { Cotizacion } from '../../core/models/cotizacion';
import { CotizacionesService } from '../../core/services/cotizaciones.service';
import { CotizacionActualService } from '../../core/services/cotizacion-actual.service';
import { ToastrService } from '../../core/services/toastr.service';
import { fechaLocalIso } from '../../core/utils/fechas';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { ColumnaOrdenableComponent } from '../../shared/components/columna-ordenable/columna-ordenable.component';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { InputMonedaComponent } from '../../shared/components/input-moneda/input-moneda.component';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { SelectorFechaComponent } from '../../shared/components/selector-fecha/selector-fecha.component';
import { TablaComponent } from '../../shared/components/tabla/tabla.component';
import { ConPermisoDirective } from '../../shared/directives/con-permiso.directive';
import { MonedaPipe } from '../../shared/pipes/moneda.pipe';

@Component({
  selector: 'app-cotizacion',
  imports: [
    ReactiveFormsModule,
    DatePipe,
    ColumnaOrdenableComponent,
    ConPermisoDirective,
    EncabezadoComponent,
    InputMonedaComponent,
    MenuPrincipalComponent,
    MonedaPipe,
    SelectorFechaComponent,
    TablaComponent
  ],
  templateUrl: './cotizacion.component.html'
})
export class CotizacionComponent {
  private readonly cotizacionesService = inject(CotizacionesService);
  private readonly cotizacionActual = inject(CotizacionActualService);
  private readonly toastr = inject(ToastrService);

  protected readonly hoy = fechaLocalIso(new Date());
  protected readonly grilla = new GrillaPaginada<Cotizacion>(
    consulta => this.cotizacionesService.obtenerPagina(consulta),
    'No se pudieron cargar las cotizaciones.');
  protected readonly vigente = signal<Cotizacion | null>(null);
  protected readonly cargada = signal(false);
  protected readonly guardando = signal(false);

  protected readonly formulario = inject(FormBuilder).group({
    fecha: [this.hoy, Validators.required],
    valor: [null as number | null, [Validators.required, Validators.min(0.01)]]
  });

  constructor() {
    this.cargarVigente();
  }

  protected guardar(): void {
    const { fecha, valor } = this.formulario.getRawValue();
    if (this.formulario.invalid || !fecha || !valor) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.cotizacionesService.registrar(fecha, valor).subscribe({
      next: () => {
        this.guardando.set(false);
        this.formulario.reset({ fecha: this.hoy, valor: null });
        this.grilla.cargar();
        this.cargarVigente();
        this.cotizacionActual.recargar();
        this.toastr.exito('Cotización guardada.');
      },
      error: () => this.guardando.set(false)
    });
  }

  private cargarVigente(): void {
    this.cotizacionesService.obtenerVigente(this.hoy).subscribe(cotizacion => {
      this.vigente.set(cotizacion);
      this.cargada.set(true);
    });
  }
}
