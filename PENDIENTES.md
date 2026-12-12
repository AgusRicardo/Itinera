# Mejoras pendientes

## Facturación

### 1. Desglosar el costo del viaje en la factura

Hoy la factura muestra una sola línea, «Costo del viaje», con la suma de todos los itinerarios.
La idea es desglosarlo por destino y, dentro de cada destino, mostrar sus actividades:

```
Bariloche (12/03 al 16/03)                                 USD 1.520,00
    Circuito Chico y Cerro Campanario      2 × USD 45,00   USD    90,00
    Navegación a Isla Victoria             2 × USD 70,00   USD   140,00
    ...
Mendoza (16/03 al 20/03)                                   USD 2.940,00
    ...
```

- **Qué cambia:**
  - `ConstructorFactura.ConCostoDelViaje()` arma una línea por actividad, agrupada por destino
    y ordenada por fecha. Cantidad: los viajeros. Precio: el precio por persona.
  - Cada línea de detalle necesita saber a qué destino pertenece, para agrupar y mostrar el
    subtotal del destino. Se agrega un campo de agrupación en `DetallesFactura`, con su migración.
  - El repositorio carga el nombre de cada actividad y de su ciudad.
  - El PDF y la pantalla de detalle muestran el encabezado de cada destino con su subtotal y las
    actividades debajo, con sangría.
  - Se ajustan los tests del Builder y se agrega uno que verifica que la suma de las actividades
    sea igual al costo del viaje.
- **Lo que no cambia:** el total y los conceptos con porcentaje, que se siguen calculando sobre el
  costo del viaje. Las facturas ya emitidas conservan su línea única.
- **Esfuerzo estimado:** de 3 a 4 horas, por la agrupación y los cambios en el PDF y la pantalla
  de detalle.

### 2. Conceptos de descuento

Hoy todos los conceptos suman al total. Hacen falta conceptos que lo disminuyan, por ejemplo
«Pago en efectivo −10 %» o «Promoción luna de miel −USD 200».

- **Decisión pendiente: la base del porcentaje.**
  - Sobre el costo del viaje, como los demás conceptos.
  - Sobre el subtotal de la factura, aplicado al final. **Recomendado**, porque es lo que el
    cliente espera de «10 % en efectivo».
- **Qué cambia:**
  - **Backend:** el concepto pasa a tener un tipo, Cargo o Descuento (columna nueva y migración).
    Las líneas de factura admiten subtotales negativos solo para descuentos. El Builder aplica
    los descuentos al final y sigue exigiendo un total mayor a cero.
  - **Front:** un selector de tipo en Conceptos. La vista previa de «Nueva factura» resta los
    descuentos, y el detalle y el PDF los muestran con signo negativo.
  - **Tests:** del concepto, del Builder y del cálculo.
- **Lo que no cambia:** los pagos, el saldo, Rendimiento y el Excel usan el total de la factura.
  Las facturas ya emitidas no se modifican.
- **Limitación:** el descuento se elige al crear la factura. No se aplica solo al registrar un pago
  en efectivo, porque eso implicaría modificar una factura ya emitida.
- **Esfuerzo estimado:** de 3 a 4 horas.
