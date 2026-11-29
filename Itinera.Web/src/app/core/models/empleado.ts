export interface EmpleadoApi {
  id: number;
  nombre: string;
  apellido: string;
  email: string;
  telefono: string;
  activo: boolean;
  cargoId: number;
  cargoDescripcion: string;
  empresaId: number;
  empresaRazonSocial: string;
}
