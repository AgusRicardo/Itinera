#!/bin/sh
# Deja el contenedor ejecutando las tareas programadas.
. /usr/local/lib/resguardo/comun.sh

registrar "Resguardo programado: domingos a las 3:00 ($TZ)."
exec crond -f -l 8
