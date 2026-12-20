#!/bin/sh
# Resguardo completo de la base: lo genera, comprueba que se pueda leer, lo cifra
# y elimina los que superaron las cuatro semanas.
. /usr/local/lib/resguardo/comun.sh

trap borrar_temporales EXIT
nombre="itinera_$(date '+%Y%m%d_%H%M%S').dump.enc"

registrar "Inicio del resguardo de $BASE."
pg_dump --format=custom --file=/tmp/resguardo/base.dump || fallar "pg_dump no pudo leer la base."
pg_restore --list /tmp/resguardo/base.dump > /dev/null || fallar "El resguardo generado no se puede leer."

openssl enc -aes-256-cbc -pbkdf2 -iter 600000 -salt -pass env:RESGUARDO_CLAVE \
  -in /tmp/resguardo/base.dump -out /backups/en_curso.parcial || fallar "No se pudo cifrar el resguardo."

# El nombre definitivo aparece recién cuando el archivo está completo.
mv /backups/en_curso.parcial "/backups/$nombre"
(cd /backups && sha256sum "$nombre" > "$nombre.sha256")

# TODO: copiar "/backups/$nombre" y su .sha256 al almacenamiento externo. Falta definir el destino.

# Los vencidos se eliminan solo después de tener uno nuevo.
vencidos="$(find /backups -maxdepth 1 -name 'itinera_*.dump.enc' -mtime +27 | wc -l)"
find /backups -maxdepth 1 -name 'itinera_*.dump.enc*' -mtime +27 -exec rm -f {} \; \
  || fallar "El resguardo $nombre es correcto, pero no se pudieron eliminar los vencidos."

registrar "Resguardo correcto: $nombre ($(du -h "/backups/$nombre" | cut -f1)). Vencidos eliminados: $vencidos."
