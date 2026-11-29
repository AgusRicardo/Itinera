export interface UsuarioAdministracion {
  id: string;
  nombre: string;
  email: string;
  activo: boolean;
  roles: string[];
  empresaId?: number;
  empresaRazonSocial?: string;
  empresaActiva?: boolean;
  cargoId?: number;
}

export interface CrearUsuarioEmpresaRequest {
  empresaId: number;
  nombre: string;
  apellido: string;
  email: string;
  telefono: string;
  password: string;
  cargoId: number;
  rolId: number;
}
