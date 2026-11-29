export enum Tema {
  Claro = 'claro',
  Oscuro = 'oscuro',
  Sistema = 'sistema'
}

export const etiquetasTema: Record<Tema, string> = {
  [Tema.Claro]: 'Claro',
  [Tema.Oscuro]: 'Oscuro',
  [Tema.Sistema]: 'Sistema'
};
