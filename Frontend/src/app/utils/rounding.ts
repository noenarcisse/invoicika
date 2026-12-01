// Arrondi mathématique (0,5 vers le haut) sur 2 décimales.
// Math.round corrige l'erreur de représentation binaire avant de tronquer.
export function roundAmount(value: number): number {
  return Math.round((value + Number.EPSILON) * 100) / 100;
}
