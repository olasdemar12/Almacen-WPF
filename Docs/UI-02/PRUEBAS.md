# UI-02 | Pruebas de aceptación y regresión (Windows)

Estado inicial de todos los casos: pendiente de ejecución en Windows. Usar una base de pruebas y registrar evidencia de los casos que fallen. No operar sobre datos reales.

| ID | Acción | Resultado esperado |
|---|---|---|
| P01 | Compilar solución .NET 8 | Sin errores nuevos; registrar advertencias preexistentes por separado. |
| P02 | Autenticarse con una cuenta válida | Se abre StockMasterWindow maximizada con Inicio seleccionado, título Inicio y nombre real de usuario. No abre DesignSystemPreviewWindow. |
| P03 | Pulsar menú repetidamente | 224/64 DIP de ancho; al contraer se ocultan textos, se mantienen iconos y tooltips; el módulo y la selección no cambian. |
| P04 | Navegar los doce módulos en orden visual y luego en orden inverso | Se abre cada vista correspondiente y cambia el título; una sola selección visible; ningún módulo omitido. |
| P05 | Inicio → acceso a Productos | Se abre Productos y se selecciona Productos en el menú. |
| P06 | Inicio → cada uno de los dos accesos a Movimientos | Se abre AcademicMovementsView y se selecciona Movimientos en ambos casos. |
| P07 | Inicio → acceso a Documentos | Se abre Documentos y se selecciona Documentos. |
| P08 | Repetir P04–P07 con menú contraído | Mismos resultados funcionales; no es necesario expandir para navegar. |
| P09 | Usar Tab, flechas y Enter/Espacio según el control; probar Ctrl+clic en selección activa | El foco es visible; la navegación y selección se mantienen coherentes. El botón del menú funciona por teclado. |
| P10 | Restaurar, redimensionar, maximizar y minimizar la ventana | El área de contenido se adapta; los iconos son utilizables; el menú permite scroll vertical si hace falta. El borde nativo funciona. |
| P11 | Probar 1366×768, 1024×600 y escalado Windows 125%/150% si está disponible | No se pierde acceso al menú o barra superior; identificar recortes en páginas antiguas. |
| P12 | Abrir un diálogo existente de Productos o Documentos; cerrarlo/cancelarlo | El diálogo se presenta mediante DialogHost con ID DialogsRoot, bloquea la interacción de fondo y se cierra sin excepción. |
| P13 | Ejecutar una acción válida que produzca notificación | La notificación aparece con mensaje, icono, color y visibilidad correctos bajo la barra superior. |
| P14 | Navegar Movimientos, Conteos, Pedidos, Devoluciones y Configuración con cuentas de prueba | Se conserva la sesión y la identidad de usuario; no se alteran permisos ni validaciones existentes. |
| P15 | Consultar Productos, Proveedores, Inventario, Lotes y Reportes | Cargas, filtros, comandos, consultas y grids existentes funcionan. |
| P16 | En una base de prueba, ejecutar operaciones controladas de movimientos, conteos, pedidos, devoluciones | Los resultados de negocio son iguales a la versión funcional, con usuario y trazabilidad correctos. |
| P17 | Probar recuperación desde login, cambio de credenciales y exportación de respaldo; restaurar solo sobre BD descartable | Sin regresiones de seguridad/respaldo; no se modifica el flujo anterior. |
| P18 | Cambiar a otra aplicación y volver; abrir diálogos nativos | Stock Master no se impone sobre otras aplicaciones; diálogos siguen accesibles. |
| P19 | Inspeccionar Output de Visual Studio (Debug) al ejecutar P02–P14 | Sin errores nuevos de binding, StaticResource, enumeraciones, plantillas o carga de XAML. |
| P20 | Revisar cambios con `git status` y ejecutar Verify-UI02.ps1 | Solo archivos de la lista permitida; rama correcta; sin cambios de SQLite/servicios/paquetes. |

## Correspondencia exacta de módulos

| Grupo | Módulo | ID | Clase de vista |
|---|---|---|---|
| General | Inicio | Home | InicioView |
| Catálogos | Productos | Products | ProductosView |
| Catálogos | Proveedores | Suppliers | SuppliersView |
| Almacén | Inventario | Inventory | InvetarioView |
| Almacén | Lotes | Lots | LotsView |
| Almacén | Movimientos | Movements | AcademicMovementsView |
| Almacén | Conteos | Counts | CountsView |
| Abastecimiento | Pedidos | Orders | OrdersView |
| Abastecimiento | Devoluciones | Returns | ReturnsView |
| Consultas | Reportes | Reports | AcademicReportsView |
| Consultas | Documentos | Documents | DocumentosView |
| Administración | Configuración | Settings | AcademicSettingsView |

Cierre: compilar, probar navegación completa y accesos rápidos, confirmar que los diálogos funcionan, revisar salida de depuración y confirmar alcance Git. Solo entonces publicar y continuar con UI-03.
