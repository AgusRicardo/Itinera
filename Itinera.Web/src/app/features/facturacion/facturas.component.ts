import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, distinctUntilChanged, of, switchMap } from 'rxjs';
import { PuntosVentaService } from '../../core/services/puntos-venta.service';
import { LetraFactura } from '../../core/models/factura';

import { Propuesta } from '../../core/models/propuesta';
import { Factura } from '../../core/models/factura';
import { ConceptosService } from '../../core/services/conceptos.service';
import { Concepto } from '../../core/models/concepto';
import { EstadosFacturasService } from '../../core/services/estados-facturas.service';
import { EstadoFacturaCatalogo } from '../../core/models/estados';
import { FacturasService } from '../../core/services/facturas.service';
import { PropuestasService } from '../../core/services/propuestas.service';
import { AutenticacionService } from '../../core/services/autenticacion.service';
import { fechaLocalIso } from '../../core/utils/fechas';
import { BuscadorOpcionesComponent } from '../../shared/components/buscador-opciones/buscador-opciones.component';
import { OpcionBuscable } from '../../shared/components/buscador-opciones/opcion-buscable';
import { GrillaPaginada } from '../../core/utils/grilla-paginada';
import { ColumnaOrdenableComponent } from '../../shared/components/columna-ordenable/columna-ordenable.component';
import { FiltrosGrillaComponent } from '../../shared/components/filtros-grilla/filtros-grilla.component';
import { MenuAccionesComponent } from '../../shared/components/menu-acciones/menu-acciones.component';
import { AccionMenu } from '../../shared/components/menu-acciones/accion-menu';
import { EstadoComponent } from '../../shared/components/estado/estado.component';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { TooltipDirective } from '../../shared/components/tooltip/tooltip.directive';
import { BotonExportarComponent } from '../../shared/components/boton-exportar/boton-exportar.component';
import { ToastrService } from '../../core/services/toastr.service';
import { EncabezadoComponent } from '../../shared/components/encabezado/encabezado.component';
import { TablaComponent } from '../../shared/components/tabla/tabla.component';
import { SelectorComponent } from '../../shared/components/selector/selector.component';
import { OpcionSelector } from '../../shared/components/selector/opcion-selector';
import { SelectorFechaComponent } from '../../shared/components/selector-fecha/selector-fecha.component';
import { InputMonedaComponent } from '../../shared/components/input-moneda/input-moneda.component';
import { EstadoPropuesta } from '../../core/enums/estado-propuesta';
import { PrecioComponent } from '../../shared/components/precio/precio.component';

@Component({
  selector: 'app-facturas',
  imports: [
    PrecioComponent,
    BotonExportarComponent,
    ReactiveFormsModule,
    BuscadorOpcionesComponent,
    RouterLink,
    DatePipe,
    ColumnaOrdenableComponent,
    FiltrosGrillaComponent,
    MenuAccionesComponent,
    EstadoComponent,
    MenuPrincipalComponent,
    EncabezadoComponent,
    TablaComponent,
    SelectorComponent,
    SelectorFechaComponent,
    InputMonedaComponent
  ],
  templateUrl: './facturas.component.html'
})
export class FacturasComponent {
  private readonly toastr = inject(ToastrService);
  private readonly facturasService = inject(FacturasService);
  private readonly propuestasService = inject(PropuestasService);
  private readonly conceptosService = inject(ConceptosService);
  private readonly estadosService = inject(EstadosFacturasService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly formularioConstructor = inject(FormBuilder);
  private readonly ruta = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly puntosVentaService = inject(PuntosVentaService);

  protected readonly grilla = new GrillaPaginada<Factura>(
    consulta => this.facturasService.obtenerPagina(consulta),
    'No se pudieron cargar las facturas.');
  protected readonly propuestasAceptadas = signal<Propuesta[]>([]);
  protected readonly conceptos = signal<Concepto[]>([]);
  protected readonly estados = signal<EstadoFacturaCatalogo[]>([]);
  protected readonly modalAbierto = signal(false);
  protected readonly guardando = signal(false);
  protected readonly puntosVenta = signal<OpcionSelector[]>([]);
  protected readonly puntosVentaCargados = signal(false);
  /** La letra que corresponde a la propuesta elegida, o el motivo por el que no se puede facturar. */
  protected readonly letra = signal<LetraFactura | null>(null);
  protected readonly errorLetra = signal<string | null>(null);
  protected readonly buscandoLetra = signal(false);

  protected readonly formulario = this.formularioConstructor.nonNullable.group({
    propuestaId: [0, [Validators.required, Validators.min(1)]],
    puntoVentaId: [0, [Validators.required, Validators.min(1)]],
    fechaVencimiento: [this.fechaMinima(), Validators.required],
    detalles: this.formularioConstructor.array([this.crearDetalle()])
  });

  protected readonly opcionesPropuestas = computed<OpcionSelector[]>(() =>
    this.propuestasAceptadas().map(propuesta => ({
      id: propuesta.id,
      nombre: `#${propuesta.id} — ${propuesta.clienteNombre}`
    })));

  constructor() {
    this.estadosService.obtenerTodos().subscribe(estados => this.estados.set(estados));
    this.cargarPropuestasAceptadas();
    this.formulario.controls.propuestaId.valueChanges.pipe(
      distinctUntilChanged(),
      switchMap(propuestaId => {
        this.letra.set(null);
        this.errorLetra.set(null);
        this.buscandoLetra.set(propuestaId > 0);

        return propuestaId > 0
          ? this.facturasService.obtenerLetra(propuestaId).pipe(
            catchError((error: HttpErrorResponse) => {
              this.errorLetra.set(error.error?.detail ?? 'No se pudo determinar la letra de la factura.');
              return of(null);
            }))
          : of(null);
      }),
      takeUntilDestroyed()
    ).subscribe(letra => {
      this.letra.set(letra);
      this.buscandoLetra.set(false);
    });
  }

  protected puedeCrear(): boolean {
    return this.autenticacion.tienePermiso('facturacion.crear');
  }

  protected puedeCrearConceptos(): boolean {
    return this.autenticacion.tienePermiso('conceptos.crear');
  }

  protected acciones(factura: Factura): AccionMenu[] {
    return [{ texto: 'Ver detalle', ruta: ['/facturacion', factura.id.toString()] }];
  }

  protected opcionesConceptos(): OpcionBuscable[] {
    const elegidos = this.obtenerDetalles().getRawValue().map(detalle => detalle.conceptoId);

    return this.conceptos()
      .filter(concepto => !elegidos.includes(concepto.id))
      .map(concepto => ({ id: concepto.id.toString(), nombre: concepto.esDescuento ? `${concepto.descripcion} (descuento)` : concepto.descripcion }));
  }

  protected agregarConcepto(opcion: OpcionBuscable): void {
    const concepto = this.conceptos().find(item => item.id === Number(opcion.id));

    if (concepto) {
      const detalle = this.crearDetalle();
      detalle.patchValue({ conceptoId: concepto.id });
      this.obtenerDetalles().push(detalle);
    }
  }

  protected total(): number {
    return this.costoDelViaje() + this.totalCargos() - this.totalDescuentos();
  }

  protected conceptoDe(indice: number): Concepto | undefined {
    const { conceptoId } = this.obtenerDetalles().at(indice).value;

    return this.conceptos().find(item => item.id === conceptoId);
  }

  protected costoDelViaje(): number {
    const { propuestaId } = this.formulario.getRawValue();

    return this.propuestasAceptadas().find(item => item.id === propuestaId)?.presupuestoUsado ?? 0;
  }

  protected subtotal(indice: number): number {
    const concepto = this.conceptoDe(indice);

    if (concepto?.porcentaje != null) {
      const base = this.costoDelViaje() + (concepto.esDescuento ? this.totalCargos() : 0);

      return Math.round(base * concepto.porcentaje) / 100;
    }

    return (this.obtenerDetalles().at(indice).value.cantidad ?? 0) * (concepto?.precio ?? 0);
  }

  protected totalCargos(): number {
    return this.sumar(concepto => !concepto.esDescuento);
  }

  protected totalDescuentos(): number {
    return this.sumar(concepto => concepto.esDescuento);
  }

  private sumar(incluir: (concepto: Concepto) => boolean): number {
    return this.obtenerDetalles().controls.reduce((suma, _, indice) => {
      const concepto = this.conceptoDe(indice);

      return concepto && incluir(concepto) ? suma + this.subtotal(indice) : suma;
    }, 0);
  }

  protected obtenerDetalles() {
    return this.formulario.controls.detalles;
  }

  protected exportar(): void {
    this.grilla.exportar(filtros => this.facturasService.exportar(filtros), 'facturas').subscribe({
      error: () => this.toastr.error('No se pudieron exportar las facturas.')
    });
  }

  protected abrirModal(propuestaId = 0): void {
    this.formulario.reset({
      propuestaId,
      puntoVentaId: this.puntosVenta().length === 1 ? this.puntosVenta()[0].id : 0,
      fechaVencimiento: this.fechaMinima()
    });
    this.puntosVentaService.obtenerTodos().subscribe({
      next: puntosVenta => {
        this.puntosVenta.set(puntosVenta.map(puntoVenta => ({
          id: puntoVenta.id,
          nombre: [puntoVenta.numero.toString().padStart(5, '0'), puntoVenta.nombreFantasia ?? puntoVenta.domicilio].join(' — ')
        })));
        this.puntosVentaCargados.set(true);
        if (puntosVenta.length === 1) {
          this.formulario.controls.puntoVentaId.setValue(puntosVenta[0].id);
        }
      },
      error: () => this.toastr.error('No se pudieron cargar los puntos de venta.')
    });
    this.obtenerDetalles().clear();
    this.modalAbierto.set(true);
    this.conceptosService.obtenerTodos().subscribe({
      next: conceptos => this.conceptos.set(conceptos),
      error: () => this.toastr.error('No se pudieron cargar los conceptos.')
    });
  }

  protected cerrarModal(): void {
    if (!this.guardando()) {
      this.modalAbierto.set(false);
    }
  }

  protected quitarDetalle(indice: number): void {
    this.obtenerDetalles().removeAt(indice);
  }

  protected guardar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      this.toastr.advertencia('Completá la propuesta y el vencimiento.');
      return;
    }

    this.guardando.set(true);
    const request = this.formulario.getRawValue();

    this.facturasService.crear(request).subscribe({
      next: factura => {
        this.guardando.set(false);
        this.modalAbierto.set(false);
        this.toastr.exito('Factura creada.');
        void this.router.navigate(['/facturacion', factura.id]);
      },
      error: () => this.guardando.set(false)
    });
  }

  private crearDetalle() {
    return this.formularioConstructor.nonNullable.group({
      conceptoId: [0, [Validators.required, Validators.min(1)]],
      cantidad: [1, [Validators.required, Validators.min(0.01)]]
    });
  }

  private cargarPropuestasAceptadas(): void {
    this.propuestasService.obtenerTodas().subscribe({
      next: propuestas => {
        const aceptadas = propuestas.filter(propuesta =>
          propuesta.estado === EstadoPropuesta.Aceptada && !propuesta.facturaActivaId);
        this.propuestasAceptadas.set(aceptadas);
        const propuestaId = Number(this.ruta.snapshot.queryParamMap.get('propuestaId'));
        if (propuestaId && aceptadas.some(propuesta => propuesta.id === propuestaId)) {
          this.abrirModal(propuestaId);
        }
      }
    });
  }

  protected fechaMinima(): string {
    return fechaLocalIso(new Date());
  }
}
