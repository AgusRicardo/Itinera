import { Pipe, PipeTransform } from '@angular/core';

/** Muestra minutos como horas y minutos: 90 → «1 h 30 min», 45 → «45 min», 120 → «2 h». */
@Pipe({ name: 'duracion' })
export class DuracionPipe implements PipeTransform {
  transform(minutos: number | null | undefined): string {
    if (minutos === null || minutos === undefined || Number.isNaN(minutos)) {
      return '';
    }

    const total = Math.max(0, Math.round(minutos));
    const horas = Math.floor(total / 60);
    const resto = total % 60;

    if (!horas) {
      return `${resto} min`;
    }

    return resto ? `${horas} h ${resto} min` : `${horas} h`;
  }
}
