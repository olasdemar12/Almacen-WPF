# UI-02 | Verificación estática realizada

Base: `e4da9472d1a934ff85a3537cf251439e483f9ba2`. La comparación de GitHub confirmó `identical`, 0 commits adelante/atrás y cero archivos de diferencia respecto a `feature/ui-redesign`. La rama está un commit por delante de `release/is-0.75`, sin cambios funcionales de servicios en esa comparación.

| Comprobación | Resultado |
|---|---|
| Árbol de repositorio y archivos base | Revisados por GitHub; ventana, ViewModel, modelo de navegación, App.xaml, UserAccess, Inicio y las vistas de los doce módulos. |
| XML bien formado | 3 archivos: App.xaml, StockMasterWindow.xaml, NavigationStyles.xaml. Correcto mediante parser XML. |
| Recursos | 7 nuevas claves SM.Navigation sin colisión con claves de tema examinadas; 29 claves distintas referenciadas por ventana y diccionario, resueltas contra los recursos revisados del commit base y las nuevas definiciones. |
| Plantillas | Los TargetName de triggers existen en sus plantillas. |
| Navegación | 12 IDs únicos con valores explícitos; 12 fábricas correspondientes a las vistas originales. No hay MenuItems[index] ni switch(TitlePage). |
| Accesos rápidos | 3 callbacks por ID para los 4 botones de Inicio existentes; no se cambian sus comandos ni XAML. |
| Usuario | 5 vistas reciben la misma instancia CurrentUser; encabezado usa NameUser. |
| Material Design | Los 12 valores de PackIconKind utilizados están presentes en el código de la etiqueta v5.3.0 del repositorio MaterialDesignInXAML/MaterialDesignInXamlToolkit. |
| Contratos de ventana | DialogsRoot, ContentPage, TitlePage, SelectedMenuItem y las 4 vinculaciones de notificación preservados. |
| Preview | Eliminada la suscripción Loaded que lo abría; no se entregan reemplazos de los archivos preview. |
| Alcance | 6 archivos de implementación (5 reemplazos y 1 nuevo), 4 archivos de documentación/pruebas. No incluye código de negocio, migraciones, SQLite, csproj ni paquetes. |

## Límites

No fue posible clonar el repositorio en el contenedor Linux por falta de resolución de red; se leyeron los archivos directamente mediante el conector GitHub. No se dispone de dotnet, PowerShell ni del runtime gráfico WPF de Windows en este entorno. El parser XML no sustituye la compilación XAML, ni verifica el comportamiento en ejecución de los bindings o los templates. El script Verify-UI02.ps1 se entrega para ejecutar en Windows antes del commit, no se afirma que haya sido ejecutado aquí.

Quedan pendientes la compilación, las pruebas de navegación y selección agrupada, el foco, el comportamiento ante escalado, la carga de recursos en ejecución, los diálogos y la regresión funcional. Ver PRUEBAS.md. La búsqueda de usos de MenuNavItem mediante índice GitHub corresponde a la rama predeterminada; el análisis de la rama objetivo se hizo con archivos base directos y comparación con la referencia funcional, no con una búsqueda local exhaustiva de todas las fuentes.

Fuente de enumeraciones: https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/blob/v5.3.0/src/MaterialDesignThemes.Wpf/PackIconKind.cs
