# UI-01 · Registro de pruebas

Fecha de preparación: 30/11/2026. Completar resultados en Windows antes de publicar.

| ID | Escenario | Resultado esperado | Estado |
|---|---|---|---|
| DS-01 | Comprobar XML de los 11 XAML | Todos bien formados | Aprobado en revisión estática |
| DS-02 | Comprobar claves SM y referencias | 125 claves únicas, referencias existentes | Aprobado en revisión estática |
| DS-03 | Revisar diccionarios base de MD 5.3.0 | Estilos base existen en la etiqueta v5.3.0 | Aprobado en revisión estática |
| DS-04 | Compilar el proyecto | Sin errores nuevos de XAML o C# | Pendiente |
| DS-05 | Iniciar sesión normal | Login y ventana principal abren sin excepciones | Pendiente |
| DS-06 | Abrir muestra modal | Carga todos los estilos, sin excepción de recursos | Pendiente |
| DS-07 | Botones | Primario, secundario, peligro y texto distinguibles; hover, pulsado, deshabilitado y foco visibles | Pendiente |
| DS-08 | Captura | Escritura, contraseña enmascarada, ComboBox, calendario, observaciones y CheckBox operables | Pendiente |
| DS-09 | Tabla | Encabezados legibles, selección visible, desplazamiento correcto, filas sin cortes | Pendiente |
| DS-10 | Estados | Texto visible y colores diferenciados | Pendiente |
| DS-11 | Teclado y escalado | Tab/Esc y escalado 100/125%; redimensionar y verificar desplazamiento sin pérdida de controles | Pendiente |
| DS-12 | Regresión de navegación | Los 12 módulos abren; estilos originales siguen cargando | Pendiente |
| DS-13 | Regresión de operaciones | En copia de prueba, una consulta y una operación de inventario válida conservan resultado y trazabilidad | Pendiente |
| DS-14 | Retirar apertura temporal y recompilar | Inicio normal, ningún acceso automático a la muestra | Pendiente |
| DS-15 | Revisar diff y publicar | Solo App.xaml, nuevos estilos, ventana de muestra y documentos; sin cambios en datos ni dependencias | Pendiente |

Para probar datos, utiliza una copia de prueba y no la base de producción. Verifica que los scripts de conciliación existentes continúen dando los mismos resultados esperados. Este incremento no sustituye una auditoría integral.
