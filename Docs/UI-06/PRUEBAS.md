# Pruebas de aceptación UI-06

Ejecutar en una base de prueba. Registrar resultado y evidencia.

| ID | Caso | Resultado esperado | Estado |
|---|---|---|---|
| 01 | Compilación | Sin errores nuevos; revisar Output por errores de binding. | Pendiente |
| 02 | Inventario vacío | Estado vacío sin ocultar filtros. | Pendiente |
| 03 | Carga inicial | Overlay desaparece y categorías disponibles al completar la carga. | Pendiente |
| 04 | Búsqueda parcial | Escribir parte del nombre; esperar el debounce existente. | Pendiente |
| 05 | Limpiar búsqueda | Recuperar filas compatibles con filtros restantes. | Pendiente |
| 06 | Categoría | Filtrar y limpiar; incluir Sin Asignar. | Pendiente |
| 07 | Estado normal | Filtrar Normal. | Pendiente |
| 08 | Estado bajo | Filtrar Bajo. | Pendiente |
| 09 | Estado agotado | Filtrar Agotado. | Pendiente |
| 10 | Fecha desde | Incluye el día indicado. | Pendiente |
| 11 | Fecha hasta | Incluye el día indicado. | Pendiente |
| 12 | Calendario | Seleccionar fecha por calendario; no edición manual. | Pendiente |
| 13 | Filtros combinados | Resultados correctos y estado vacío si no coinciden. | Pendiente |
| 14 | Selección de fila | Abre el panel de detalle original y permite abrir otra fila al cerrar. | Pendiente |
| 15 | Detalle | Nombre, stock actual e historial coinciden con datos fuente. | Pendiente |
| 16 | Stock mínimo válido | Cambiar en base de prueba; esperar guardado y revisar persistencia al reabrir. | Pendiente |
| 17 | Stock mínimo inválido | Conservar validación existente, mínimo 5. | Pendiente |
| 18 | Lotes: búsqueda | Filtrar productos por nombre. | Pendiente |
| 19 | Lotes: sin producto | Formularios de escritura deshabilitados. | Pendiente |
| 20 | Producto inactivo | CanEdit mantiene acciones deshabilitadas. | Pendiente |
| 21 | Estado de lotes | Validar etiquetas Vigente, Próximo a caducar, Caducado, Sin existencias, Sin fecha y Migrado: verificar fecha. | Pendiente |
| 22 | Alertas | Comprobar umbral de 7 días y fechas sin verificar. | Pendiente |
| 23 | FEFO | Comparar lote sugerido con fecha y saldo; no sugerir caducado o saldo cero. | Pendiente |
| 24 | Política | Probar ambas políticas y restricciones del servicio con datos de prueba. | Pendiente |
| 25 | Registro de lote | Crear código y fecha válidos; saldo inicial cero. | Pendiente |
| 26 | Limpiar fecha | La fecha seleccionada se elimina. | Pendiente |
| 27 | Errores de lote | Código duplicado o fecha inválida conserva mensaje del servicio. | Pendiente |
| 28 | Reorganización | Expandir/contraer menú y redimensionar; verificar persistencia del formulario al cambiar de distribución. | Pendiente |
| 29 | Tabla | Desplazar horizontalmente y verticalmente; no editar ni reordenar columnas. | Pendiente |
| 30 | DPI | Probar 100%, 125% y ventana mínima; poder llegar a los campos mediante desplazamiento. | Pendiente |
| 31 | Regresión | Volver a Inicio, Productos, Proveedores y Movimientos; comprobar que UI-05 sigue intacto. | Pendiente |
