import { Component, OnInit, computed, inject, input, output, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { ClienteApi } from '../../core/models/cliente';
import { ClientesService } from '../../core/services/clientes.service';
import { ToastrService } from '../../core/services/toastr.service';
import { telefonoValido, textoRequerido } from '../../core/utils/validadores';
import { ModalComponent } from '../../shared/components/modal/modal.component';
import { SelectorComponent } from '../../shared/components/selector/selector.component';
import { CategoriaIva } from '../../core/models/categoria-iva';
import { CategoriasIvaService } from '../../core/services/categorias-iva.service';
import { TipoDocumento, nombresTipoDocumento } from '../../core/enums/tipo-documento';
import { documentoValido, formatearDocumento, soloNumeros } from '../../core/utils/documento';

export type DatosCliente = Pick<ClienteApi, 'nombre' | 'apellido' | 'email' | 'telefono' | 'categoriaIvaId' | 'tipoDocumento' | 'numeroDocumento'>;

/** Alta y edición de un cliente en un modal; lo usan la pantalla de clientes y la de propuestas. */
@Component({
  selector: 'app-formulario-cliente',
  imports: [ReactiveFormsModule, ModalComponent, SelectorComponent],
  templateUrl: './formulario-cliente.component.html'
})
export class FormularioClienteComponent implements OnInit {
  private readonly clientesService = inject(ClientesService);
  private readonly toastr = inject(ToastrService);
  private readonly constructorFormulario = inject(FormBuilder);
  private readonly categoriasIvaService = inject(CategoriasIvaService);

  /** Sin id es un alta; los datos sirven para precargar el formulario. */
  readonly cliente = input<(Partial<DatosCliente> & { id?: number }) | null>(null);
  readonly guardado = output<ClienteApi>();
  readonly cerrar = output<void>();

  protected readonly guardando = signal(false);
  protected readonly formulario = this.constructorFormulario.nonNullable.group({
    nombre: ['', textoRequerido],
    apellido: ['', textoRequerido],
    email: ['', [Validators.required, Validators.email]],
    telefono: ['', [textoRequerido, telefonoValido]],
    categoriaIvaId: [0, Validators.min(1)],
    numeroDocumento: ['']
  });

  protected readonly categorias = signal<CategoriaIva[]>([]);
  protected readonly opcionesCategorias = computed(() =>
    this.categorias().map(categoria => ({ id: categoria.id, nombre: categoria.nombre })));
  private readonly categoriaIvaId = toSignal(this.formulario.controls.categoriaIvaId.valueChanges, { initialValue: 0 });

  /** La categoría elegida define si se pide CUIT o DNI. */
  protected readonly tipoDocumento = computed(() =>
    this.categorias().find(categoria => categoria.id === this.categoriaIvaId())?.tipoDocumento ?? null);
  private ultimoTipoDocumento: TipoDocumento | null = null;
  protected readonly nombreDocumento = computed(() => {
    const tipo = this.tipoDocumento();
    return tipo ? nombresTipoDocumento[tipo] : 'Documento';
  });

  protected readonly campos = [
    { id: 'nombre', etiqueta: 'Nombre', tipo: 'text', largo: 100 },
    { id: 'apellido', etiqueta: 'Apellido', tipo: 'text', largo: 100 },
    { id: 'email', etiqueta: 'Correo electrónico', tipo: 'email', largo: 200 },
    { id: 'telefono', etiqueta: 'Teléfono', tipo: 'tel', largo: 30 }
  ];

  protected esAlta(): boolean {
    return !this.cliente()?.id;
  }

  ngOnInit(): void {
    const cliente = this.cliente();
    this.formulario.controls.categoriaIvaId.valueChanges.subscribe(() => this.actualizarValidacionDocumento());
    this.formulario.reset({
      nombre: cliente?.nombre ?? '',
      apellido: cliente?.apellido ?? '',
      email: cliente?.email ?? '',
      telefono: cliente?.telefono ?? '',
      categoriaIvaId: cliente?.categoriaIvaId ?? 0,
      numeroDocumento: formatearDocumento(cliente?.tipoDocumento, cliente?.numeroDocumento)
    });
    this.categoriasIvaService.obtenerTodas().subscribe({
      next: categorias => {
        this.categorias.set(categorias);
        this.actualizarValidacionDocumento();
      },
      error: () => this.toastr.error('No se pudieron cargar las categorías de IVA.')
    });
  }

  protected formatearDocumentoEscrito(): void {
    const control = this.formulario.controls.numeroDocumento;
    control.setValue(formatearDocumento(this.tipoDocumento(), control.value));
  }

  private actualizarValidacionDocumento(): void {
    const control = this.formulario.controls.numeroDocumento;
    const tipo = this.tipoDocumento();

    // Un CUIT no sirve como DNI ni al revés: al cambiar de tipo se vuelve a escribir.
    if (this.ultimoTipoDocumento && tipo && tipo !== this.ultimoTipoDocumento) {
      control.setValue('');
      control.markAsUntouched();
    }

    this.ultimoTipoDocumento = tipo ?? this.ultimoTipoDocumento;
    control.setValidators(tipo ? documentoValido(tipo) : null);
    control.updateValueAndValidity();
  }

  protected campoInvalido(nombre: string): boolean {
    const control = this.formulario.get(nombre);
    return Boolean(control?.touched && control.invalid);
  }

  protected guardar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    const datos = this.formulario.getRawValue();
    const datosApi = {
      nombre: datos.nombre.trim(),
      apellido: datos.apellido.trim(),
      email: datos.email,
      telefono: datos.telefono,
      categoriaIvaId: datos.categoriaIvaId,
      numeroDocumento: soloNumeros(datos.numeroDocumento)
    };
    const id = this.cliente()?.id;
    const peticion = id
      ? this.clientesService.actualizar(id, datosApi)
      : this.clientesService.crear(datosApi);

    peticion.subscribe({
      next: cliente => {
        this.guardando.set(false);
        this.toastr.exito(id ? 'Cliente actualizado.' : 'Cliente creado.');
        this.guardado.emit(cliente);
      },
      error: () => this.guardando.set(false)
    });
  }
}
