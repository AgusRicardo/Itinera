import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { catchError, merge, of, startWith, switchMap } from 'rxjs';

import { Moneda } from '../../core/enums/moneda';
import { Cotizacion } from '../../core/models/cotizacion';
import { DetalleFactura, Factura, PagoFactura } from '../../core/models/factura';
import { MediosPagoService } from '../../core/services/medios-pago.service';
import { OpcionSelector } from '../../shared/components/selector/opcion-selector';
import { SelectorComponent } from '../../shared/components/selector/selector.component';
import { AutenticacionService } from '../../core/services/autenticacion.service';
import { CotizacionesService } from '../../core/services/cotizaciones.service';
import { FacturasService } from '../../core/services/facturas.service';
import { ToastrService } from '../../core/services/toastr.service';
import { fechaLocalIso } from '../../core/utils/fechas';
import { InputMonedaComponent } from '../../shared/components/input-moneda/input-moneda.component';
import { MonedaPipe } from '../../shared/pipes/moneda.pipe';
import { MenuPrincipalComponent } from '../../shared/components/menu-principal/menu-principal.component';
import { ConfirmacionService } from '../../core/services/confirmacion.service';
import { EstadoComponent } from '../../shared/components/estado/estado.component';
import { descargarArchivo } from '../../core/utils/descargar-archivo';
import { SelectorFechaComponent } from '../../shared/components/selector-fecha/selector-fecha.component';
import { EstadoFactura, estadosConSaldo } from '../../core/enums/estado-factura';
import { PrecioComponent } from '../../shared/components/precio/precio.component';

@Component({
  selector: 'app-detalle-factura',
  imports: [
    PrecioComponent,
    ReactiveFormsModule,
    InputMonedaComponent,
    MonedaPipe,
    DatePipe,
    MenuPrincipalComponent,
    EstadoComponent,
    SelectorFechaComponent,
    SelectorComponent
  ],
  templateUrl: './detalle-factura.component.html'
})
export class DetalleFacturaComponent {
  protected readonly EstadoFactura = EstadoFactura;
  protected readonly Moneda = Moneda;
  private readonly ruta = inject(ActivatedRoute);
  private readonly facturasService = inject(FacturasService);
  private readonly cotizacionesService = inject(CotizacionesService);
  private readonly autenticacion = inject(AutenticacionService);
  private readonly formularioConstructor = inject(FormBuilder);
  private readonly confirmacion = inject(ConfirmacionService);
  private readonly toastr = inject(ToastrService);
  private readonly mediosPagoService = inject(MediosPagoService);

  protected readonly factura = signal<Factura | null>(null);
  protected readonly cargando = signal(true);
  protected readonly modalPagoAbierto = signal(false);
  protected readonly procesando = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly mediosPago = signal<OpcionSelector[]>([]);
  /** El pago que se corrige; null cuando el modal registra uno nuevo. */
  protected readonly pagoEnEdicion = signal<PagoFactura | null>(null);

  protected readonly formularioPago = this.formularioConstructor.nonNullable.group({
    moneda: [Moneda.USD],
    importe: [0, [Validators.required, Validators.min(0.01)]],
    fecha: [this.fechaHoy(), Validators.required],
    medioPagoId: [0, Validators.min(1)],
    referencia: ['', Validators.maxLength(200)]
  });

  private readonly pago = toSignal(
    this.formularioPago.valueChanges.pipe(startWith(null)),
    { initialValue: null });
  protected readonly cotizacion = signal<Cotizacion | null>(null);
  protected readonly cotizacionCargada = signal(false);
  protected readonly enPesos = computed(() => this.pago()?.moneda === Moneda.ARS);

  /** Lo que se va a descontar del saldo, en dólares. */
  protected readonly equivalente = computed(() => {
    const importe = this.pago()?.importe ?? 0;

    return this.enPesos() ? this.redondear(importe / (this.cotizacion()?.valor ?? Infinity)) : importe;
  });

  /** Al corregir un pago, lo que ya descontaba vuelve a estar disponible. */
  private readonly saldoDisponible = computed(() =>
    (this.factura()?.saldoPendiente ?? 0) + (this.pagoEnEdicion()?.importe ?? 0));

  protected readonly superaElSaldo = computed(() => this.equivalente() > this.saldoDisponible());

  /** El saldo en la moneda elegida. */
  protected readonly saldoEnMoneda = computed(() => {
    const saldo = this.saldoDisponible();

    return this.enPesos() ? this.redondear(saldo * (this.cotizacion()?.valor ?? 0)) : saldo;
  });

  /** Actividades agrupadas por destino y, al final, los conceptos. */
  protected readonly grupos = computed(() => {
    const grupos = new Map<string, DetalleFactura[]>();
    for (const detalle of this.factura()?.detalles ?? []) {
      const nombre = detalle.grupo ?? (detalle.esDescuento ? 'Descuentos' : 'Conceptos');
      grupos.set(nombre, [...(grupos.get(nombre) ?? []), detalle]);
    }

    return Array.from(grupos, ([nombre, detalles]) => ({
      nombre,
      detalles,
      subtotal: detalles.reduce((suma, detalle) => suma + detalle.subTotal, 0)
    }));
  });

  constructor() {
    this.cargarFactura();
    this.mediosPagoService.obtenerTodos().subscribe(medios =>
      this.mediosPago.set(medios.map(medio => ({ id: medio.id, nombre: medio.descripcion }))));

    const { moneda, fecha } = this.formularioPago.controls;
    merge(moneda.valueChanges, fecha.valueChanges).pipe(
      switchMap(() => {
        this.cotizacion.set(null);
        this.cotizacionCargada.set(false);
        const enEdicion = this.pagoEnEdicion();

        if (enEdicion) {
          return of(enEdicion.cotizacionAplicada
            ? { id: 0, fecha: enEdicion.fecha.slice(0, 10), valor: enEdicion.cotizacionAplicada, fechaRegistro: enEdicion.fecha, registradoPor: null }
            : null);
        }

        return moneda.value === Moneda.ARS && fecha.value
          ? this.cotizacionesService.obtenerVigente(fecha.value).pipe(catchError(() => of(null)))
          : of(null);
      }),
      takeUntilDestroyed()
    ).subscribe(cotizacion => {
      this.cotizacion.set(cotizacion);
      this.cotizacionCargada.set(true);
    });

    moneda.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => {
      if (!this.pagoEnEdicion()) {
        this.formularioPago.controls.importe.setValue(0);
      }
    });
  }

  protected usarSaldoCompleto(): void {
    this.formularioPago.controls.importe.setValue(this.saldoEnMoneda());
  }

  protected puedeGuardarPago(): boolean {
    return this.formularioPago.valid
      && !this.procesando()
      && !this.superaElSaldo()
      && this.equivalente() > 0;
  }

  protected puedeRegistrarPago(): boolean {
    return this.autenticacion.tienePermiso('facturacion.registrar-pago');
  }

  protected puedeModificarPago(): boolean {
    return this.autenticacion.tienePermiso('facturacion.modificar-pago')
      && this.factura()?.estado !== EstadoFactura.Anulada;
  }

  protected puedeAnular(): boolean {
    return this.autenticacion.tienePermiso('facturacion.anular');
  }

  protected puedePagar(): boolean {
    const estado = this.factura()?.estado;
    return estadosConSaldo.includes(estado ?? '');
  }

  protected abrirModalPago(): void {
    this.pagoEnEdicion.set(null);
    this.formularioPago.controls.moneda.enable();
    this.formularioPago.reset({
      moneda: Moneda.USD,
      importe: 0,
      fecha: this.fechaHoy(),
      medioPagoId: 0,
      referencia: ''
    });
    this.modalPagoAbierto.set(true);
  }

  protected abrirEdicionPago(pago: PagoFactura): void {
    this.pagoEnEdicion.set(pago);
    this.formularioPago.reset({
      moneda: pago.moneda,
      importe: pago.importeRecibido,
      fecha: pago.fecha.slice(0, 10),
      medioPagoId: pago.medioPagoId,
      referencia: pago.referencia ?? ''
    });
    this.formularioPago.controls.importe.setValue(pago.importeRecibido);
    this.formularioPago.controls.moneda.disable();
    this.modalPagoAbierto.set(true);
  }

  protected cerrarModalPago(): void {
    if (!this.procesando()) {
      this.modalPagoAbierto.set(false);
    }
  }

  protected registrarPago(): void {
    const actual = this.factura();
    if (!actual || !this.puedeGuardarPago()) {
      this.formularioPago.markAllAsTouched();
      return;
    }

    this.procesando.set(true);
    const { moneda, importe, fecha, medioPagoId, referencia } = this.formularioPago.getRawValue();
    const datos = { importe, fecha, medioPagoId, referencia: referencia.trim() || null };
    const enEdicion = this.pagoEnEdicion();
    const guardado$ = enEdicion
      ? this.facturasService.modificarPago(actual.id, enEdicion.id, datos)
      : this.facturasService.registrarPago(actual.id, { ...datos, moneda, cotizacion: this.cotizacion()?.valor ?? null });

    guardado$.subscribe({
      next: factura => {
        this.factura.set(factura);
        this.procesando.set(false);
        this.modalPagoAbierto.set(false);
        this.toastr.exito(enEdicion ? 'Pago modificado.' : 'Pago registrado.');
      },
      error: () => this.procesando.set(false)
    });
  }

  protected async anular(): Promise<void> {
    const actual = this.factura();
    if (!actual) {
      return;
    }

    const confirmado = await this.confirmacion.confirmar({
      titulo: `¿Anular la factura ${actual.numero}?`,
      mensaje: 'No se puede deshacer.',
      accion: 'Anular',
      peligro: true
    });

    if (!confirmado) {
      return;
    }

    this.procesando.set(true);
    this.facturasService.anular(actual.id).subscribe({
      next: () => {
        this.factura.set({ ...actual, estado: EstadoFactura.Anulada });
        this.procesando.set(false);
        this.toastr.exito('Factura anulada.');
      },
      error: () => this.procesando.set(false)
    });
  }

  protected descargarPdf(): void {
    const actual = this.factura();
    if (!actual) {
      return;
    }

    this.facturasService.descargarPdf(actual.id).subscribe({
      next: contenido => descargarArchivo(contenido, `${actual.numero}.pdf`),
      error: () => this.toastr.error('No se pudo descargar el PDF.')
    });
  }

  private cargarFactura(): void {
    const id = Number(this.ruta.snapshot.paramMap.get('id'));
    this.facturasService.obtenerPorId(id).subscribe({
      next: factura => {
        this.factura.set(factura);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudo cargar la factura.');
        this.cargando.set(false);
      }
    });
  }

  private redondear(importe: number): number {
    return Math.round((importe + Number.EPSILON) * 100) / 100;
  }

  protected fechaHoy(): string {
    return fechaLocalIso(new Date());
  }
}
