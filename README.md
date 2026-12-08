

## Sustentante: EDWARD ALBERTO MOREL RAMIREZ



## Descripción

Aplicación de escritorio desarrollada en C# con Windows Forms para registrar los datos de un cliente de gimnasio y calcular el pago mensual de su inscripción. El formulario permite elegir un plan, agregar servicios y seleccionar una forma de pago. Luego muestra el subtotal, el descuento o recargo aplicado y el total.

## Datos de entrada

- **Nombre del cliente:** texto obligatorio.
- **Teléfono:** texto obligatorio.
- **Edad:** número entre 14 y 80.
- **Plan:** se debe elegir una opción.
  - Básico: RD$ 1,200.00
  - Estándar: RD$ 1,800.00
  - Premium: RD$ 2,500.00
- **Servicios adicionales:** selección opcional; se pueden combinar.
  - Entrenador personal: RD$ 1,000.00
  - Casillero: RD$ 300.00
  - Clases de spinning: RD$ 500.00
- **Forma de pago:** se debe elegir una opción.
  - Efectivo: 5 % de descuento.
  - Tarjeta: 3 % de recargo.
  - Transferencia: sin cambio.

## Proceso

1. La aplicación verifica que el nombre, el teléfono, el plan y la forma de pago estén seleccionados.
2. Suma el precio del plan y los servicios elegidos para obtener el subtotal.
3. Si el pago es en efectivo, calcula un descuento del 5 % del subtotal. Si es con tarjeta, calcula un recargo del 3 %. Con transferencia no aplica ninguno.
4. Calcula el total con la fórmula: **total = subtotal - descuento + recargo**.
5. Muestra los importes con dos decimales.

## Datos de salida

- Subtotal mensual.
- Descuento, si se paga en efectivo.
- Recargo, si se paga con tarjeta.
- Total a pagar.
- Mensajes de validación cuando falten datos requeridos.

