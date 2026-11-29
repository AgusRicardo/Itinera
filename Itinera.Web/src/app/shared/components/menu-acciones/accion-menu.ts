export interface AccionMenu {
  texto: string;
  ruta?: string[];
  ejecutar?: () => void;
  peligro?: boolean;
  deshabilitada?: boolean;
}
