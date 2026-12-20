#!/bin/sh
# Reemplaza la base por un resguardo. La base actual no se borra: queda con otro nombre.
# Uso: restaurar <archivo> "<motivo>"
. /usr/local/lib/resguardo/comun.sh

if [ $# -ne 2 ]; then
  echo 'Uso: restaurar <archivo> "<motivo>"' >&2
  exit 2
fi

momento="$(date '+%Y%m%d%H%M%S')"
nueva="${BASE}_restaurada_$momento"
anterior="${BASE}_anterior_$momento"

conexiones="$(psql --dbname=postgres --no-align --tuples-only \
  --command="SELECT count(*) FROM pg_stat_activity WHERE datname = '$BASE'")"
[ "$conexiones" = 0 ] || fallar "Hay $conexiones conexiones a $BASE. Detené la API antes de restaurar."

trap borrar_temporales EXIT
descifrar "$1"
cargar "$nueva"

# Los dos cambios de nombre van juntos: si falla el segundo, se deshace el primero.
psql --dbname=postgres --quiet --set=ON_ERROR_STOP=1 --single-transaction \
  --command="ALTER DATABASE \"$BASE\" RENAME TO \"$anterior\"" \
  --command="ALTER DATABASE \"$nueva\" RENAME TO \"$BASE\"" \
  || fallar "No se pudo reemplazar la base: sigue en uso la original. La restaurada quedó como $nueva."

registrar "Restauración correcta de $(basename "$1"): $(describir "$BASE"). Motivo: $2. La base anterior quedó como $anterior."
