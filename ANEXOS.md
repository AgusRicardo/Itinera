# Textos para actualizar los anexos

## Anexo b) Seguridad

**Reemplazar** «Cada funcionalidad tiene un permiso, por ejemplo “Ver propuestas”, “Crear facturas” o “Gestionar clientes”.» **por:**

> Cada permiso habilita una sola acción sobre un solo recurso, por ejemplo `clientes.crear`, `clientes.modificar` o `facturacion.anular`. Los permisos se agrupan en roles.

**Agregar** después de «…y restablecer la contraseña de un usuario que la haya olvidado»:

> También puede asignar o quitar permisos a un rol ya creado. El cambio llega a cada usuario en su próximo inicio de sesión.

**En la tabla de roles:**

| Rol | Alcance |
| --- | --- |
| Administrador (supervisor de la agencia) | Opera toda la agencia: activa y desactiva clientes, elimina propuestas, anula facturas, administra los conceptos de facturación, consulta el rendimiento del equipo y la auditoría. |
| Agente | Registra y modifica clientes, y gestiona propuestas, itinerarios y facturación diaria. |

## Anexo g) Reportes

**Reemplazar** la fila «Historial de auditoría y accesos» **por:**

| Reporte | Objetivo | Usuario | Formato | Filtros |
| --- | --- | --- | --- | --- |
| Auditoría | Rastrear cambios e ingresos al sistema | Administrador (supervisor) | Pantalla y Excel | Tipo de acción, usuario, fechas, elemento y texto |

## Anexo h) Auditoría

**Reemplazar** el punto «Acciones de negocio: las registran sus propios servicios.» **por:**

> Acciones de negocio: las registran sus propios servicios, que comparan los datos antes y después de la operación. Un pago, por ejemplo, guarda el importe, el medio de pago y cómo cambiaron el saldo y el estado de la factura.

**Agregar** a continuación:

> El cambio y su registro de auditoría se guardan en una misma transacción. Si no se puede registrar, el cambio tampoco se guarda, así que no puede haber modificaciones sin auditar.

**Reemplazar** toda la sección «Reporte de auditoría» **por:**

> ### Reporte de auditoría
>
> El administrador de la agencia consulta la auditoría desde Gestión → Auditoría. Solo ve los registros de su agencia. Cada fila muestra la fecha y hora, el usuario, la acción, el elemento afectado y el detalle, con el valor anterior y el nuevo.
>
> Se puede filtrar por tipo de acción (altas, modificaciones, bajas, propuestas, facturación y sesiones), por usuario y por fechas, y buscar por texto o por número de factura. El resultado se exporta a Excel.
>
> Al elegir un elemento, por ejemplo una factura, la pantalla muestra su historia completa desde que se creó. Con el filtro «Sesiones» se obtienen los inicios, los intentos fallidos y los cierres de sesión.

Capturas sugeridas: la grilla general, la historia de una factura con pagos y el filtro de sesiones.

## Anexo i) Resguardo y restauración

**En «Política de resguardo», reemplazar** «El resguardo se ejecuta de forma automática, mediante una tarea programada en el servidor.» **por:**

> El resguardo se ejecuta de forma automática: un contenedor dedicado tiene programada la tarea. Cada copia se comprueba, se cifra con AES-256 y se acompaña de un código de verificación (SHA-256) que permite detectar si el archivo se dañó o fue modificado.

> **Pendiente:** el párrafo sobre la copia en la nube se ajusta cuando se defina el destino.

**Reemplazar** «Instructivo de resguardo» **por:**

> El resguardo se genera solo, con `pg_dump`. Para hacer una copia fuera de la programación habitual, por ejemplo antes de actualizar el sistema, el administrador ejecuta:
>
> `docker compose exec resguardo resguardar`
>
> El comando genera la copia, comprueba que se pueda leer, la cifra y elimina las de más de cuatro semanas. Cada ejecución queda en una bitácora con la fecha, el resultado y el tamaño.

**Reemplazar** «Instructivo de restauración» **por:**

> Ante una pérdida o un daño en los datos, el administrador de la plataforma sigue estos pasos:
>
> 1. Detiene la API: `docker compose stop api`.
> 2. Elige el resguardo: `docker compose exec resguardo ls /backups`.
> 3. Restaura: `docker compose exec resguardo restaurar /backups/<archivo> "<motivo>"`.
> 4. Inicia la API: `docker compose start api`.
> 5. Comprueba que se pueda ingresar y que las últimas propuestas y facturas estén presentes.
>
> El sistema comprueba la integridad del archivo y que la API esté detenida antes de empezar. La base reemplazada no se borra: queda con otro nombre, por si hay que volver atrás. La fecha, el resguardo utilizado y el motivo quedan en la bitácora.

**Agregar:**

> ### Verificación del resguardo
>
> Una vez por mes el administrador ejecuta `docker compose exec resguardo verificar`. El comando restaura la última copia en una base temporal, cuenta sus datos y la elimina, sin tocar la base en uso.
>
> El procedimiento se probó el 16/12/2026 con los datos de demostración, sobre PostgreSQL 18.7:
>
> | Prueba | Resultado |
> | --- | --- |
> | Resguardo y verificación | 2 empresas, 60 propuestas, 27 facturas, 38 pagos y 616 registros de auditoría |
> | Pérdida simulada: se borraron los pagos y la auditoría | 0 pagos |
> | Restauración | 38 pagos por USD 23.964,50, recuperados |
> | Clave incorrecta | Rechazado |
> | Archivo modificado | Rechazado |
> | Restaurar con la API en uso | Rechazado |
> | Copia de más de cuatro semanas | Eliminada |

# Segunda iteración: bimonetario, desglose y cobranzas

## Punto 8) Requerimientos funcionales

**Agregar** (RF16 completa el número que faltaba):

> - RF16. El sistema deberá permitir generar la factura de una propuesta aceptada, detallando las actividades de cada destino y los conceptos adicionales.
> - RF19. El sistema deberá permitir registrar pagos en dólares o en pesos, convirtiendo los pesos con la cotización cargada por la agencia.
> - RF20. El sistema deberá permitir al administrador de la agencia cargar la cotización del dólar de cada día y consultar su historial.
> - RF21. El sistema deberá informar la deuda de los clientes según su antigüedad y lo cobrado por mes y por moneda.
> - RF22. El sistema deberá permitir aplicar descuentos a una factura, por importe fijo o por porcentaje.
> - RF23. El sistema deberá generar un PDF de la propuesta para entregarle al cliente.

## CU-002 Propuesta en PDF

**Agregar** como curso alternativo, una vez completos los itinerarios:

> El empleado descarga la propuesta en PDF para entregársela al cliente. El documento incluye los datos de la agencia y del agente, los destinos con sus fechas, el itinerario día por día y el precio total y por viajero. No muestra datos internos, como el presupuesto o las etiquetas. Si la propuesta está en borrador, el documento lo aclara.

## CU-005 Generar factura

**Reemplazar** los pasos 6 a 8 **por:**

> 6. El sistema incluye las actividades del viaje, agrupadas por destino, con la cantidad de viajeros y el precio por persona.
> 7. El empleado agrega, si corresponde, cargos o descuentos del catálogo. En los cargos de precio fijo indica la cantidad.
> 8. El sistema calcula el subtotal (viaje más cargos), le resta los descuentos e informa el importe total.

**Agregar** a los cursos alternativos:

> - 7.1 El descuento ya fue aplicado → El sistema informa que se puede aplicar una sola vez.
> - 8.1 Los descuentos cubren el total → El sistema no permite generar la factura.

**Agregar** como regla de negocio: «Los descuentos por porcentaje se calculan sobre el subtotal de la factura. Si hay varios, todos usan el mismo subtotal. Solo el administrador de la agencia define qué descuentos existen; el agente elige entre ellos.»

**En la postcondición, agregar:** «Si la agencia tiene una cotización cargada, la factura guarda la vigente para informar el total equivalente en pesos.»

## CU-007 Registrar pago

**Precondición, corregir:** «La factura debe estar en estado Pendiente o Parcialmente pagada.»

**Reemplazar** los pasos 5 y 6 **por:**

> 5. El empleado elige la moneda del pago (dólares o pesos) e ingresa el importe, la fecha y el medio de pago.
> 6. Si el pago es en pesos, el sistema muestra la cotización vigente en esa fecha y el importe equivalente en dólares.
> 7. El sistema valida que el importe en dólares sea mayor a cero y no supere el saldo pendiente.

Renumerar los pasos siguientes.

**Agregar** a los cursos alternativos:

> - 6.1 No hay una cotización cargada para esa fecha → El sistema informa que no se puede cobrar en pesos.
> - 8.1 La cotización cambió mientras el empleado completaba el pago → El sistema rechaza el pago y pide revisar el importe.

**En la postcondición, agregar:** «Un pago en pesos conserva el importe recibido y la cotización aplicada. Si después se corrige la cotización, los pagos ya registrados no cambian.»

## CU-009 Cargar cotización (nuevo)

| Campo | Contenido |
| --- | --- |
| Descripción | Permite al administrador de la agencia informar cuántos pesos vale un dólar en un día. |
| Actores | Administrador (supervisor de la agencia) |
| Precondición | El usuario está autenticado y tiene el permiso `cotizaciones.registrar`. |
| Curso básico | 1. El administrador ingresa a Facturación → Cotización. 2. El sistema muestra la cotización vigente y el historial. 3. El administrador ingresa la fecha y el valor. 4. El sistema valida que la fecha no sea futura y que el valor sea mayor a cero. 5. El sistema guarda la cotización y registra la operación en la auditoría. |
| Curso alternativo | 5.1 Ya había una cotización para esa fecha → El sistema la corrige y guarda en la auditoría el valor anterior y el nuevo. |
| Postcondición | La cotización rige desde su fecha hasta que se cargue otra. |

## Diagramas a actualizar (10.b.ii, 10.c y 10.g)

| Elemento | Cambio |
| --- | --- |
| Cotizacion (nueva) | Id, EmpresaId, Fecha, Valor. Una empresa tiene muchas cotizaciones y una sola por fecha. Métodos: Actualizar, ConvertirADolares |
| Moneda (nueva) | USD, ARS |
| Pago | + Moneda, ImporteRecibido, CotizacionAplicada. Método: EnPesos |
| ConceptoFactura | + EsDescuento |
| DetalleFactura | + Grupo, Orden, EsDescuento (calculado, no se guarda en la base). Métodos: DeActividad, DeDescuento |
| Factura | + CotizacionEmision. Método: InformarCotizacion |
| ConstructorFactura | + ConCotizacion |

Pago no se relaciona con Cotizacion: guarda una copia del valor, para que una corrección posterior no altere lo ya cobrado.

## Anexo f) Patrones: Builder

**Reemplazar** el código **por:**

```csharp
var factura = ConstructorFactura
    .Para(propuesta, numero, fechaVencimiento)
    .ConCotizacion(cotizacion)          // opcional
    .ConCostoDelViaje()                 // una línea por actividad, agrupadas por destino
    .ConConcepto(concepto, cantidad)    // un cargo o un descuento
    .Construir();                       // aplica los descuentos y valida el total
```

**Agregar:** «Los descuentos dependen del subtotal, así que el Builder los guarda y los calcula recién en `Construir()`. El resultado es el mismo sin importar en qué orden se agreguen los conceptos.»

## Anexo g) Reportes: Cobranzas (nuevo)

**Agregar** a la tabla de reportes:

| Reporte | Objetivo | Usuario | Formato | Filtros |
| --- | --- | --- | --- | --- |
| Cobranzas | Saber cuánto se debe, hace cuánto y a quién reclamar primero | Administrador (supervisor) | Pantalla y Excel | Agente |

**Agregar** la sección:

> ### Cobranzas
>
> El reporte cruza facturas, pagos, clientes y agentes para ayudar al supervisor a decidir a quién llamar primero y a ver cómo evoluciona la cobranza. Todos los importes están en dólares; los pagos en pesos se convierten con la cotización de cada pago.
>
> - **Indicadores:** total por cobrar, vencido, cobrado en el mes y días promedio que tardan en pagar los clientes.
> - **Antigüedad de la deuda (gráfico):** el saldo separado en por vencer, 1 a 30, 31 a 60, 61 a 90 y más de 90 días de atraso.
> - **Cobrado por mes y moneda (gráfico):** los últimos seis meses, separando lo cobrado en dólares y en pesos.
> - **Tabla de clientes:** ordenada por deuda vencida, con los datos de contacto, los días de atraso y el último pago. Se exporta a Excel.
>
> Decisiones que apoya: a quién reclamar primero, cuándo pedir un anticipo a un cliente que suele atrasarse y en qué moneda conviene cobrar.

Capturas sugeridas: la pantalla de Cobranzas, el pago en pesos con su equivalente y el PDF con el desglose.
