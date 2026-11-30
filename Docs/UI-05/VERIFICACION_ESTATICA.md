# Verificación estática UI-05

Base consultada en GitHub: `40270be420414f9de86b4c752f0680c77310e3b3`.

- 5 archivos XAML analizados con parser XML; sintaxis XML válida y sin nombres x:Name duplicados por archivo.
- 26 claves de recursos referenciadas cotejadas con los recursos existentes (incluidos recursos Material Design ya utilizados) o el estilo local definido en el formulario.
- 74 comprobaciones textuales de contratos (bindings, comandos, nombres, parámetros y eventos) frente a las interfaces consultadas.
- Se comprobaron los tres nuevos eventos de interfaz en sus code-behind y la invocación de SearchProductsCommand con la condición de búsqueda no vacía.
- Solo siete archivos de implementación, todos bajo UI; ningún cambio en servicios, modelos, ViewModels, repositorios, paquetes o SQLite.

## Límites
No se pudo clonar el repositorio completo en el contenedor (sin resolución de red); se leyeron archivos directamente mediante GitHub. No se dispone de .NET/WPF Windows ni PowerShell en el entorno de preparación. La validez XML y las comprobaciones de texto no prueban compilación XAML, binding en ejecución, diseño ni regresión funcional. El script incluido debe ejecutarse en Windows. No se modifican los servicios que absorben errores ni el ciclo de vida de suscripciones de ProductViewModel; quedan para auditoría funcional. Los diálogos de eliminación compartidos y el tamaño interno del control monetario se mantienen.
