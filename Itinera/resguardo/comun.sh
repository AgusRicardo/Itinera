#!/bin/sh
# Configuración y funciones que comparten los comandos de resguardo.
# La conexión sale de PGHOST, PGUSER, PGPASSWORD y PGDATABASE.
# Las carpetas son fijas a propósito: ningún borrado depende de una variable.
#   /backups        resguardos cifrados, en el servidor
#   /tmp/resguardo  copia sin cifrar, solo mientras se trabaja
set -eu
umask 077

BASE="${PGDATABASE:?Falta PGDATABASE}"

registrar() {
  echo "$(date '+%d/%m/%Y %H:%M:%S') $*" | tee -a /backups/resguardos.log
}

fallar() {
  registrar "ERROR: $*"
  exit 1
}

[ -n "${RESGUARDO_CLAVE:-}" ] || fallar "Falta RESGUARDO_CLAVE: sin ella no se puede cifrar ni restaurar."

borrar_temporales() {
  rm -f /tmp/resguardo/base.dump /backups/en_curso.parcial
}

ultimo_resguardo() {
  ls -1 /backups/itinera_*.dump.enc 2>/dev/null | sort | tail -n 1
}

# Comprueba que el resguardo esté intacto y lo descifra en /tmp/resguardo/base.dump.
descifrar() {
  [ -f "$1" ] || fallar "No existe el resguardo $1."
  [ -f "$1.sha256" ] || fallar "Falta $1.sha256: no se puede comprobar el resguardo."
  (cd "$(dirname "$1")" && sha256sum -c "$(basename "$1").sha256" > /dev/null 2>&1) \
    || fallar "El resguardo $1 está dañado o fue modificado."
  openssl enc -d -aes-256-cbc -pbkdf2 -iter 600000 -pass env:RESGUARDO_CLAVE \
    -in "$1" -out /tmp/resguardo/base.dump 2> /dev/null \
    || fallar "No se pudo descifrar $1: la clave no es la que se usó al crearlo."
}

# Crea la base indicada y carga el resguardo descifrado, todo o nada.
cargar() {
  createdb --maintenance-db=postgres "$1" || fallar "No se pudo crear la base $1."
  pg_restore --exit-on-error --single-transaction --no-owner --no-privileges \
    --dbname="$1" /tmp/resguardo/base.dump \
    || fallar "No se pudo cargar el resguardo. Quedó vacía la base $1."
}

describir() {
  psql --dbname="$1" --no-align --tuples-only --command='
    SELECT format(
      $$%s empresas, %s propuestas, %s facturas, %s pagos y %s registros de auditoría$$,
      (SELECT count(*) FROM "Empresas"), (SELECT count(*) FROM "Propuestas"),
      (SELECT count(*) FROM "Facturas"), (SELECT count(*) FROM "Pagos"),
      (SELECT count(*) FROM "RegistrosAuditoria"))'
}
