# Pruebas de aceptación UI-05

Pendientes de ejecutar en Windows. Usar una base de pruebas con datos representativos.

| ID | Caso | Resultado esperado | Estado |
|---|---|---|---|
| T01 | Compilación | Compilar solución .NET 8 WPF sin errores nuevos. | Pendiente |
| T02 | Navegación | Abrir Productos, Proveedores, Inicio y volver; los módulos cargan. | Pendiente |
| T03 | Carga | La pantalla de carga de Productos se oculta al terminar. | Pendiente |
| T04 | Búsqueda exacta nombre | Con lupa, abrir el producto de nombre exacto. | Pendiente |
| T05 | Búsqueda exacta código | Con Enter, abrir el producto de código de barras exacto. | Pendiente |
| T06 | Búsqueda vacía | Lupa y Enter no abren diálogo ni ejecutan búsqueda. | Pendiente |
| T07 | Búsqueda sin coincidencia | Ver diálogo de error y cerrarlo. | Pendiente |
| T08 | Categoría | Filtrar por categoría y limpiar con X. | Pendiente |
| T09 | Tipo de venta | Filtrar por tipo de venta y limpiar con X. | Pendiente |
| T10 | Filtros combinados | Seleccionar ambos filtros y observar intersección. | Pendiente |
| T11 | Estado vacío | Sin productos o sin coincidencias, ver mensaje; al regresar registros se oculta. | Pendiente |
| T12 | Nuevo producto | Registrar con todos los campos y precios válidos. | Pendiente |
| T13 | Validación | Probar nombres/códigos vacíos o inválidos, categoría, tipo y precios; conservar validaciones. | Pendiente |
| T14 | Edición | Cambiar datos válidos y verificar tabla y persistencia. | Pendiente |
| T15 | Captura monetaria | Probar dígitos, retroceso y decimales en compra/venta. | Pendiente |
| T16 | Cancelar | Cerrar alta/edición sin efectuar guardado. | Pendiente |
| T17 | Consulta encontrada | Comprobar Guardar Cambios, Cerrar y Eliminar en modo búsqueda. | Pendiente |
| T18 | Eliminar producto | Probar cancelación y confirmación con registro de prueba según reglas existentes. | Pendiente |
| T19 | Categorías | Abrir gestión, registrar y editar categoría; verificar tabla. | Pendiente |
| T20 | Eliminar categoría | Probar cancelación y confirmación con datos de prueba. | Pendiente |
| T21 | Volver de categoría | Cancelar formulario y comprobar retorno a gestión. | Pendiente |
| T22 | Proveedor nuevo | Registrar nombre, contacto, teléfono, observaciones y activo. | Pendiente |
| T23 | Proveedor edición | Seleccionar fila, editar y guardar; verificar datos. | Pendiente |
| T24 | Proveedor filtro | Filtrar por nombre, contacto y teléfono; limpiar texto. | Pendiente |
| T25 | Actualizar lista | Ejecutar y comprobar mensaje de estado. | Pendiente |
| T26 | Asociar | Elegir producto disponible y asociarlo a proveedor guardado. | Pendiente |
| T27 | Retirar | Retirar asociación; producto e historial se conservan. | Pendiente |
| T28 | Sin selección | Asociar/retirar sin datos y confirmar mensaje existente. | Pendiente |
| T29 | Responsive | Expandir/contraer menú y cruzar 800 DIP; conservar ficha y selección. | Pendiente |
| T30 | Desplazamiento | Comprobar scroll en tabla, proveedor y formulario de producto. | Pendiente |
| T31 | Accesibilidad | Tab, Enter, foco y tooltips de editar/eliminar. | Pendiente |
| T32 | Escala | Probar 100% y 125% de DPI y ventana reducida. | Pendiente |
| T33 | Regresión | Probar navegación y diálogos anteriores; comprobar Verify-UI05.ps1. | Pendiente |
