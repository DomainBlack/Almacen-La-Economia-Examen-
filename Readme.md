# La Economica

**Estudiante:** Abib Adonias Gil Coplin 
**Matrícula:** 2025-2700

## Descripción
Aplicación en C# (Windows Forms) para controlar las entradas y salidas de un producto en el almacén La Económica, calcular el valor del inventario y avisar cuándo reponer según el stock mínimo.

## Entrada, Proceso y Salida
- **Entrada:** Código de 3 dígitos, nombre del producto, costo (decimal mayor que 0), existencia inicial (entero desde 0), stock mínimo (entero mayor que 0), cantidad de movimiento (entero mayor que 0) y tipo de movimiento (Entrada o Salida).
- **Proceso:** Validación de campos con `ErrorProvider` y `MessageBox`, registro y bloqueo de datos del producto, suma o resta del movimiento verificando que una salida no supere la existencia, cálculo del valor del inventario (`existencia * costo`) y alerta cuando la existencia es menor o igual al mínimo.
- **Salida:** Actualización de la existencia, visualización de la existencia actual y el valor del inventario en etiqueta, alertas con `MessageBox` y reinicio para un nuevo producto.

## Capturas de ejecución

![Captura 1](Imagenes/1.png)
![Captura 2](Imagenes/2.png)
![Captura 3](Imagenes/3.png)
![Captura 4](Imagenes/4.png)
![Captura 5](Imagenes/5.png)