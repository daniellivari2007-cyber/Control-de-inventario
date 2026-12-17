# Caso 4 - Control de Inventario

**Nombre:** Daniel Livari Sanchez
**Matricula:** 2025-367

## Descripcion del programa

Este programa es para el almacen "La Economica". Sirve para controlar las entradas y salidas de un producto y saber cuando hay que reponerlo.

Esta hecho en C# con Windows Forms, en un solo formulario (frmInventario). Use ErrorProvider para mostrar los errores en los campos y MessageBox para los mensajes.

Las reglas que sigue el programa son:
- Una salida no puede ser mayor que la existencia.
- Hay que reponer cuando la existencia es menor o igual al minimo.
- El valor del inventario es existencia x costo.

## Datos de entrada

- **Codigo** (txtCodigo): tiene que tener 3 digitos.
- **Producto** (txtProducto): no puede estar vacio.
- **Costo** (txtCosto): un decimal mayor que 0.
- **Existencia** (txtExistencia): un entero desde 0 en adelante.
- **Minimo** (txtMinimo): un entero mayor que 0.
- **Movimiento** (txtMovimiento): un entero mayor que 0. Si es salida, no puede ser mayor que la existencia.
- **Entrada / Salida** (rbtEntrada y rbtSalida): para escoger el tipo de movimiento.

Si algun campo esta mal, el ErrorProvider muestra el icono de error al lado.

## Proceso

1. **Registrar:** valida los campos, guarda los datos del producto en variables, calcula el valor del inventario y bloquea los campos.
2. **Aplicar:** si es entrada le suma el movimiento a la existencia, y si es salida se lo resta (antes pregunta si esta seguro). Despues actualiza la existencia y el valor.
3. Despues de registrar o aplicar, el programa revisa si la existencia es menor o igual al minimo. Si es asi, muestra una alerta de que hay que reponer.
4. **Nuevo producto:** limpia y desbloquea los campos para poder registrar otro.
5. **Salir:** pregunta si de verdad quiere salir y cierra el programa.

Formula: `valor del inventario = existencia x costo`

## Salida

En pantalla se muestra algo como esto:

`Existencia actual: 8   Valor del inventario: RD$ 4,800.00`

Los mensajes que salen son:
- **Error:** cuando hay campos invalidos o la salida es mayor que la existencia.
- **Warning:** cuando se aplica sin registrar un producto, o cuando el producto hay que reponerlo.
- **Question (Si/No):** para confirmar una salida y para salir del programa.
- **Information:** cuando el producto se registra o el movimiento se aplica.

## Prueba que hice

1. Registre el producto 102, Aceite, costo 600, existencia 10 y minimo 4.
2. Hice una salida de 7: quedaron 3 unidades, valor RD$ 1,800.00 y salio la alerta de reponer.
3. Hice una entrada de 5: quedaron 8 unidades, valor RD$ 4,800.00.
4. Hice una salida de 25: salio el error porque es mas de lo que hay.
