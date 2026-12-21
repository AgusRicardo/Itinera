import { sinTildes } from './texto';

/** Descarga en el navegador un archivo recibido de la API. */
export function descargarArchivo(contenido: Blob, nombre: string): void {
  const url = URL.createObjectURL(contenido);
  const enlace = document.createElement('a');
  enlace.href = url;
  enlace.download = nombre;
  enlace.click();
  URL.revokeObjectURL(url);
}

/** Convierte un texto libre en una parte válida y legible de un nombre de archivo. */
export function paraNombreDeArchivo(texto: string): string {
  return sinTildes(texto)
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-+|-+$/g, '');
}

export function nombreConFecha(prefijo: string, extension: string): string {
  const hoy = new Date();
  const fecha = [hoy.getFullYear(), hoy.getMonth() + 1, hoy.getDate()]
    .map(parte => String(parte).padStart(2, '0'))
    .join('-');

  return `${prefijo}-${fecha}.${extension}`;
}
