import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

import { TipoDocumento } from '../enums/tipo-documento';

const pesosCuit = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];

export function soloNumeros(valor: string | null | undefined): string {
  return (valor ?? '').replace(/\D/g, '');
}

/** Misma regla que DocumentoFiscal del backend: DNI de 7 u 8 números; CUIT de 11 con dígito verificador. */
export function documentoValido(tipo: TipoDocumento): ValidatorFn {
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const digitos = soloNumeros(control.value);
    if (!digitos) {
      return { required: true };
    }

    const valido = tipo === TipoDocumento.Dni
      ? digitos.length === 7 || digitos.length === 8
      : digitos.length === 11 && digitoVerificadorValido(digitos);

    return valido ? null : { documento: true };
  };
}

/** CUIT como 20-12345678-6 y DNI como 30.111.222. */
export function formatearDocumento(tipo: TipoDocumento | null | undefined, numero: string | null | undefined): string {
  const digitos = soloNumeros(numero);
  if (!digitos || !tipo) {
    return digitos;
  }

  return tipo === TipoDocumento.Cuit && digitos.length === 11
    ? `${digitos.slice(0, 2)}-${digitos.slice(2, 10)}-${digitos.slice(10)}`
    : Number(digitos).toLocaleString('es-AR');
}

function digitoVerificadorValido(cuit: string): boolean {
  const suma = pesosCuit.reduce((total, peso, posicion) => total + peso * Number(cuit[posicion]), 0);
  const digito = 11 - suma % 11;

  return digito === 11 ? cuit[10] === '0' : digito !== 10 && Number(cuit[10]) === digito;
}
