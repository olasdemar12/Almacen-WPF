# UI-04 — Verificación estática

Referencia GitHub: rama feature/ui-redesign, commit `79eb7da218453a60b77d1ab02991f5a9c700f2fd`. Se consultaron directamente los archivos originales de Inicio, los ViewModels, el host UI-02, los estilos UI-01 y las fuentes de lectura del dashboard.

Comprobaciones efectuadas en el entorno de preparación:

- XML de InicioView.xaml analizado correctamente con lxml.
- 35 claves distintas referenciadas: 6 locales y 29 externas; contrastadas con las claves de los diccionarios existentes y el estilo MaterialDesignCircularProgressBar ya utilizado en la aplicación.
- 11 nombres XAML distintos, sin duplicados. Los dos handlers XAML están presentes en el code-behind.
- 18 rutas de binding contrastadas con las propiedades de InicioViewModel, TransactionHistory y TextBlock; los tres comandos corresponden a los RelayCommand ya existentes.
- Cuatro accesos rápidos (Productos, dos a Movimientos, Documentos), mismo constructor público de la página. Los ocho nombres de iconos ya se emplean en archivos del repositorio.
- Las cinco llamadas de datos, cálculo de Bajo y selección de siete fechas se conservan; el historial solo cambia de orden de presentación. No se agregan llamadas de escritura.
- Los únicos archivos de implementación incluidos son los tres de Inicio. No se incluyen cambios a App.xaml, UI-01 a UI-03, paquetes, repositorios, servicios, migraciones ni SQLite.

Limitaciones: no se ha compilado WPF ni ejecutado el script PowerShell o la aplicación en Windows. El XML correcto no garantiza que WPF resuelva todos los recursos y bindings en ejecución. Verificar especialmente el comportamiento de LiveCharts, la distribución a diferentes tamaños, el desplazamiento de la tabla y el reintento. Los servicios que devuelven resultados por defecto en vez de propagar errores no se corrigen aquí; pueden seguir presentando ceros o listas vacías. Las pruebas de aceptación siguen pendientes.
