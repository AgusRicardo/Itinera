import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'moneda' })
export class MonedaPipe implements PipeTransform {
  transform(valor: number | null | undefined, decimales?: number, moneda = 'USD'): string {
    if (valor === null || valor === undefined) {
      return '';
    }

    decimales ??= Number.isInteger(Math.round(valor * 100) / 100) ? 0 : 2;

    return `${moneda} ${valor.toLocaleString('es-AR', {
      minimumFractionDigits: decimales,
      maximumFractionDigits: decimales
    })}`;
  }
}
