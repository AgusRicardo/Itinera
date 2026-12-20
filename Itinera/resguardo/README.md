# Resguardo y restauración

El servicio `resguardo` de `docker-compose.yml` hace una copia completa de la base todos los
domingos a las 3:00 (hora de Argentina), la cifra y la guarda en `Itinera/backups`.
Conserva cuatro semanas y deja constancia de todo en `backups/resguardos.log`.

## Antes de usarlo

Agregá en `.env` la clave con la que se cifran las copias:

```
RESGUARDO_CLAVE=<una frase larga>
```

Guardala también fuera del servidor: **sin esa clave, las copias no se pueden restaurar.**

## Comandos

Se ejecutan desde la carpeta `Itinera`.

| Para | Comando |
| --- | --- |
| Iniciar el resguardo programado | `docker compose up -d resguardo` |
| Hacer una copia ahora | `docker compose exec resguardo resguardar` |
| Probar la última copia | `docker compose exec resguardo verificar` |
| Ver la bitácora | `docker compose exec resguardo cat /backups/resguardos.log` |

`verificar` restaura la copia en una base temporal, cuenta sus datos y la elimina. No toca la base en uso.

## Restaurar

1. Detener la API: `docker compose stop api`
2. Elegir la copia: `docker compose exec resguardo ls /backups`
3. Restaurar: `docker compose exec resguardo restaurar /backups/<archivo>.dump.enc "<motivo>"`
4. Iniciar la API: `docker compose start api`
5. Ingresar al sistema y revisar las últimas propuestas y facturas.

El comando se niega a trabajar si la API sigue conectada o si la copia está dañada. La base que
se reemplaza no se borra: queda como `itinera_anterior_<fecha>`, por si hay que volver atrás.

## Pendiente

- Definir el almacenamiento externo. El lugar donde va está marcado con `TODO` en `resguardar.sh`.
- Definir cómo se resguarda la base de Render. Este servicio resguarda la base de Docker. Para
  Render, la imagen se construye con `VERSION_POSTGRES=18`, porque esa es la versión de su servidor.
