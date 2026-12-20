#!/bin/sh
# Prueba mensual: restaura un resguardo en una base temporal, cuenta sus datos y la elimina.
# Uso: verificar [archivo]   (sin archivo, usa el último resguardo)
. /usr/local/lib/resguardo/comun.sh

limpiar() {
  borrar_temporales
  dropdb --maintenance-db=postgres --if-exists itinera_verificacion 2> /dev/null
}

resguardo="${1:-$(ultimo_resguardo)}"
[ -n "$resguardo" ] || fallar "Todavía no hay resguardos en /backups."

limpiar
trap limpiar EXIT
descifrar "$resguardo"
cargar itinera_verificacion

registrar "Verificación correcta de $(basename "$resguardo"): $(describir itinera_verificacion)."
