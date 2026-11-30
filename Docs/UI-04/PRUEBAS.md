# UI-04 — Pruebas de aceptación

Todas pendientes de ejecución en Windows. Usa una copia de pruebas; comprueba los valores contra las pantallas funcionales o los datos de referencia, sin modificar consultas.

| ID | Procedimiento | Resultado esperado |
|---|---|---|
| T01 | Ejecutar Verify-UI04.ps1 desde la raíz antes del commit | Sin archivos fuera del alcance; contratos presentes |
| T02 | Compilar solución | Sin errores nuevos |
| T03 | Iniciar sesión | Abre Inicio sin preview automático |
| T04 | Observar inicio de carga | Indicador visible; no se muestran ceros provisionales |
| T05 | Comparar cantidad de productos con versión anterior | Mismo conteo |
| T06 | Comparar valor inventario con versión anterior | Misma cifra y formato monetario |
| T07 | Probar Bajo, Normal y Agotado | Solo Bajo entra al indicador correspondiente |
| T08 | Registrar una entrada y una salida confirmadas en copia de pruebas; volver a Inicio | Gráfica suma registros, no unidades; historial refleja ambos |
| T09 | Probar más de siete fechas con registros | Gráfica presenta las siete fechas de actividad más recientes |
| T10 | Probar fechas separadas por días sin actividad | No se presentan como últimos siete días naturales |
| T11 | Probar base vacía | Indicadores cero según servicios; gráfica e historial muestran estados vacíos independientes |
| T12 | Inventario existente sin entradas/salidas confirmadas (si existe fixture) | No se muestra una gráfica vacía como si tuviera actividad |
| T13 | Historial con ajuste y/o registro pendiente, sin entradas/salidas confirmadas | Historial visible; gráfica sin actividad |
| T14 | Historial con registros confirmados y pendientes | Etiquetas corresponden a Confirmed; sin exclusión de filas |
| T15 | Historial con fechas desordenadas o empatadas | Fecha descendente; ID descendente para empate |
| T16 | Tabla con nombres extensos y muchos registros | Desplazamiento horizontal/vertical, fila completa y nombre consultable |
| T17 | Clic en Nuevo producto | Abre Productos y actualiza selección del menú |
| T18 | Clic en Registrar entrada | Abre Movimientos; usuario selecciona operación |
| T19 | Clic en Registrar salida | Abre Movimientos; usuario selecciona operación |
| T20 | Clic en Generar documento | Abre Documentos |
| T21 | Expandir/contraer menú varias veces | Distribución se adapta sin recargar ni perder módulo |
| T22 | Reducir ventana a su tamaño mínimo, maximizar y probar 125% de escalado | Tarjetas/acciones se reordenan; scroll mantiene acceso |
| T23 | Usar Tab, Espacio y Enter sobre accesos rápidos | Foco y activación correctos; sin operaciones de negocio automáticas |
| T24 | Salir y regresar a Inicio después de operación de prueba | Se vuelven a consultar los indicadores |
| T25 | Simular excepción propagada de lectura en entorno aislado de desarrollo | Error visible, sin indicadores parciales, Reintentar recupera si se resuelve la causa |
| T26 | Navegar fuera durante la carga y regresar | Sin excepciones de UI; Inicio vuelve a cargar |
| T27 | Verificar login, recuperación, diálogos y notificaciones | Sin regresiones respecto a UI-03/UI-02 |

Nota: T12, T13 y T25 pueden requerir fixtures o diagnóstico de desarrollo. No alteres datos reales ni servicios de producción para forzarlas. Si una consulta captura internamente la excepción, T25 no es aplicable a esa consulta y no implica que la lectura haya sido exitosa.
