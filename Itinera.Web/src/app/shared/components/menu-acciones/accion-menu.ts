export interface AccionMenu {
  texto: string;
  /** Si se indica, la acción solo aparece para quien tiene el permiso. */
  permiso?: string;
  ruta?: string[];
  ejecutar?: () => void;
  peligro?: boolean;
  deshabilitada?: boolean;
}
