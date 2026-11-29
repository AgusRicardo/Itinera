export interface MiembroGrupo {
  id: string;
  nombre: string;
}

export interface GrupoAdministracion {
  id: string;
  nombre: string;
  miembros: MiembroGrupo[];
  roles: string[];
}
