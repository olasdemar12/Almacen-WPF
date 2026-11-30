# Verificación estática UI-06

- Base remota: `40270be420414f9de86b4c752f0680c77310e3b3`. No se realizó commit remoto.
- Tres XAML analizados con parser XML; 38 claves distintas de recursos referenciadas (incluidas 6 locales) cotejadas con los diccionarios consultados directamente de la rama.
- 44 rutas de binding comprobadas textualmente contra contratos conocidos de las vistas, ViewModels y modelos; 9 nombres XAML sin duplicados dentro de su archivo.
- Cinco archivos de implementación sin intersección con el ZIP UI-05.
- Se comprobó mediante SHA-1 de objeto Git que, al retirar las dos líneas agregadas a InventoryViewModel.Methods.cs (comentario y notificación), el contenido coincide exactamente con el blob original, incluyendo BOM.
- Se mantienen el constructor de LotsView y la composición de servicios, el evento SizeChanged se declara y tiene implementación.
- No se han editado servicios, repositorios, migraciones, SQLite, NuGet, App.xaml ni controles compartidos.
- El script PowerShell compara los blobs base y hashes SHA-256 del paquete, pero no se ejecutó aquí. El parser XML no sustituye el compilador XAML ni comprueba la resolución de todos los tipos WPF en ejecución.
- Pendiente: compilación y pruebas de Windows, incluyendo selección de fila, edición automática del mínimo, borrado de filtros, calendario, FEFO, tamaños pequeños y DPI.
- Hallazgos funcionales no intervenidos: el panel original puede programar una actualización del mínimo al inicializarlo; los repositorios tienen su tratamiento actual de errores. Revisar en auditoría posterior. No se incorpora una función de edición de fecha de lotes existentes porque no aparece en el ViewModel base.
