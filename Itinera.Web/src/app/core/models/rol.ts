export interface RolAdministracion {
  id: number;
  nombre: string;
  descripcion: string;
  permisos: string[];
}

export interface PermisoAdministracion {
  id: number;
  codigo: string;
  descripcion: string;
}
