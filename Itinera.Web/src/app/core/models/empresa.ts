export interface Empresa {
  id: number;
  razonSocial: string;
  cuit: string;
  telefono: string;
  activo: boolean;
}

export interface RegistrarEmpresaRequest {
  razonSocial: string;
  cuit: string;
  telefono: string;
  administradorNombre: string;
  administradorApellido: string;
  administradorEmail: string;
  administradorPassword: string;
}
