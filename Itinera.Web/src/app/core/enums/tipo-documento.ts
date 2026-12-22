/** Coincide con TipoDocumento del backend. */
export enum TipoDocumento {
  Dni = 'Dni',
  Cuit = 'Cuit'
}

export const nombresTipoDocumento: Record<TipoDocumento, string> = {
  [TipoDocumento.Dni]: 'DNI',
  [TipoDocumento.Cuit]: 'CUIT'
};
