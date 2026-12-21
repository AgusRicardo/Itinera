import { Component, OnInit, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { ClienteApi } from '../../core/models/cliente';
import { ClientesService } from '../../core/services/clientes.service';
import { ToastrService } from '../../core/services/toastr.service';
import { telefonoValido, textoRequerido } from '../../core/utils/validadores';
import { ModalComponent } from '../../shared/components/modal/modal.component';

export type DatosCliente = Pick<ClienteApi, 'nombre' | 'apellido' | 'email' | 'telefono'>;

/** Alta y edición de un cliente en un modal; lo usan la pantalla de clientes y la de propuestas. */
@Component({
  selector: 'app-formulario-cliente',
  imports: [ReactiveFormsModule, ModalComponent],
  templateUrl: './formulario-cliente.component.html'
})
export class FormularioClienteComponent implements OnInit {
  private readonly clientesService = inject(ClientesService);
  private readonly toastr = inject(ToastrService);
  private readonly constructorFormulario = inject(FormBuilder);

  /** Sin id es un alta; los datos sirven para precargar el formulario. */
  readonly cliente = input<(Partial<DatosCliente> & { id?: number }) | null>(null);
  readonly guardado = output<ClienteApi>();
  readonly cerrar = output<void>();

  protected readonly guardando = signal(false);
  protected readonly formulario = this.constructorFormulario.nonNullable.group({
    nombre: ['', textoRequerido],
    apellido: ['', textoRequerido],
    email: ['', [Validators.required, Validators.email]],
    telefono: ['', [textoRequerido, telefonoValido]]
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
    this.formulario.reset({
      nombre: cliente?.nombre ?? '',
      apellido: cliente?.apellido ?? '',
      email: cliente?.email ?? '',
      telefono: cliente?.telefono ?? ''
    });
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
      telefono: datos.telefono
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
