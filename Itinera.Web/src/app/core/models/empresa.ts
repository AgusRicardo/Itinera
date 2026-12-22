export interface Empresa {
  id: number;
  razonSocial: string;
  cuit: string;
  telefono: string;
  condicionIva: string;
  activo: boolean;
}

export interface RegistrarEmpresaRequest {
  razonSocial: string;
  cuit: string;
  telefono: string;
  condicionIva: string;
  administradorNombre: string;
  administradorApellido: string;
  administradorEmail: string;
  administradorPassword: string;
}
