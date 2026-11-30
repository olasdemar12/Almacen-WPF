# UI-03 — Matriz de pruebas de aceptación

Todos los casos requieren ejecución en Windows; no están marcados como aprobados. Usar una base de pruebas con cuentas controladas y recuperación configurada. No registrar contraseñas ni respuestas en capturas, reportes o Git.

| ID | Acción | Resultado esperado | Estado |
|---|---|---|---|
| 01 | Compilar solución | Sin errores nuevos de XAML o C# | Pendiente |
| 02 | Abrir aplicación | Login centrado, marca y formulario visibles | Pendiente |
| 03 | Minimizar, maximizar, restaurar y redimensionar | Ventana normal, no siempre encima; formulario accesible | Pendiente |
| 04 | Probar tamaño mínimo y escala Windows 125%/150% | Campos y acciones alcanzables con scroll; revisar si el panel de marca se recorta | Pendiente |
| 05 | Tab y Shift+Tab | Foco visible y orden lógico de controles | Pendiente |
| 06 | Intentar iniciar con campos vacíos o demasiado cortos | Validación existente, sin acceso | Pendiente |
| 07 | Escribir credenciales incorrectas válidas en longitud | Diálogo de error; sin ingreso | Pendiente |
| 08 | Cerrar diálogo mediante Aceptar | Vuelve al login; no abre otro módulo | Pendiente |
| 09 | Escribir contraseña, alternar ojo y volver a ocultar | Mismo valor, sin perder caracteres | Pendiente |
| 10 | Autenticar con contraseña oculta y luego revelada | Ambas permiten acceso válido | Pendiente |
| 11 | Iniciar sesión mediante Enter desde los campos | Se usa AuthenticationCommand y el valor escrito más reciente | Pendiente |
| 12 | Observar operación en curso (si es perceptible) | Indicador de carga; no se editan campos ni se abre recuperación mientras IsBusy | Pendiente |
| 13 | Iniciar con usuario válido | Abre StockMasterWindow y cierra login; se conserva UI-02 | Pendiente |
| 14 | Pulsar recuperación | Modal centrado sobre login; campos de paso 2 deshabilitados | Pendiente |
| 15 | Consultar cuenta inexistente o sin recuperación | Mensaje existente; paso 2 no habilitado | Pendiente |
| 16 | Consultar cuenta configurada | Pregunta y campos habilitados | Pendiente |
| 17 | Cambiar usuario después de consultar | Se invalida consulta y se limpian pregunta, respuesta y contraseñas | Pendiente |
| 18 | Alternar ojo de nueva contraseña y confirmación | Valor intacto; respuesta de seguridad sigue enmascarada | Pendiente |
| 19 | Introducir contraseñas distintas | Mensaje de no coincidencia, sin cambio de credencial | Pendiente |
| 20 | Introducir contraseña nueva de longitud inválida o espacios extremos | Servicio rechaza según reglas vigentes | Pendiente |
| 21 | Introducir respuesta incorrecta | Mensaje de error y limpieza de respuesta según código existente | Pendiente |
| 22 | Probar bloqueo por intentos fallidos en cuenta desechable | Se mantiene política de bloqueo preexistente | Pendiente |
| 23 | Restablecer con datos válidos | Mensaje de éxito, modal se cierra, contraseña anterior rechazada y nueva aceptada | Pendiente |
| 24 | Cerrar con botón o Escape sin restablecer | Regresa al login sin modificar contraseña | Pendiente |
| 25 | Redimensionar recuperación y consultar pregunta larga | Texto legible, scroll funcional, botón Cerrar accesible | Pendiente |
| 26 | Ejecutar Verify-UI03.ps1 | Rama, base, alcance y contratos XAML correctos | Pendiente |

**Observación:** el servicio de recuperación puede registrar intentos fallidos aun si no cambia la contraseña. No utilizar cuentas reales para pruebas de bloqueo. La prueba de redimensionamiento y DPI es especialmente importante por las dimensiones mínimas aprobadas como propuesta de implementación.
