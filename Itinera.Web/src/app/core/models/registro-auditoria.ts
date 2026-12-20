export interface RegistroAuditoria {
  id: number;
  fecha: string;
  usuario: string;
  accion: string;
  entidad: string;
  entidadId: string;
  elemento: string;
  detalle: string;
}

export interface UsuarioAuditoria {
  id: string;
  nombre: string;
}
