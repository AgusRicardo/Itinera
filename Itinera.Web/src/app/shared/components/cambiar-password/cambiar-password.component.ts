import { Component, OnInit, computed, inject, input, output, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Observable } from 'rxjs';

import { AutenticacionService } from '../../../core/services/autenticacion.service';
import { ToastrService } from '../../../core/services/toastr.service';
import { UsuariosService } from '../../../core/services/usuarios.service';
import { ModalComponent } from '../modal/modal.component';
import { UsuarioPassword } from './usuario-password';

const coinciden = (grupo: AbstractControl): ValidationErrors | null =>
  grupo.get('nueva')?.value === grupo.get('confirmacion')?.value ? null : { noCoinciden: true };

/**
 * Sin usuario: el usuario logueado cambia su propia contraseña.
 * Con usuario: el administrador de la plataforma le asigna una nueva.
 */
@Component({
  selector: 'app-cambiar-password',
  imports: [ReactiveFormsModule, ModalComponent],
  templateUrl: './cambiar-password.component.html'
})
export class CambiarPasswordComponent implements OnInit {
  private readonly autenticacion = inject(AutenticacionService);
  private readonly usuariosService = inject(UsuariosService);
  private readonly toastr = inject(ToastrService);

  readonly usuario = input<UsuarioPassword | null>(null);
  readonly cerrar = output<void>();

  protected readonly largoMinimo = 8;
  protected readonly guardando = signal(false);
  protected readonly esPropia = computed(() => !this.usuario());
  protected readonly formulario = inject(FormBuilder).nonNullable.group({
    actual: [''],
    nueva: ['', [Validators.required, Validators.minLength(this.largoMinimo), Validators.maxLength(100)]],
    confirmacion: ['', Validators.required]
  }, { validators: coinciden });

  ngOnInit(): void {
    if (this.esPropia()) {
      this.formulario.controls.actual.addValidators(Validators.required);
      this.formulario.controls.actual.updateValueAndValidity();
    }
  }

  protected guardar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    const { actual, nueva } = this.formulario.getRawValue();
    const usuario = this.usuario();
    const pedido: Observable<void> = usuario
      ? this.usuariosService.restablecerPassword(usuario.id, nueva)
      : this.autenticacion.cambiarPassword(actual, nueva);

    this.guardando.set(true);
    pedido.subscribe({
      next: () => {
        this.guardando.set(false);
        this.toastr.exito(usuario ? `Contraseña de ${usuario.nombre} actualizada.` : 'Tu contraseña se actualizó.');
        this.cerrar.emit();
      },
      error: () => this.guardando.set(false)
    });
  }
}
