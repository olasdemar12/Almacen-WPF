# Stock Master · UI-01 — Design System

## Alcance y referencia
- Rama: `feature/ui-redesign`; línea base conocida `6b682d1`.
- WPF / .NET 8, MaterialDesignThemes y MaterialDesignColors 5.3.0.
- Se conservan `BundledTheme` Light/Blue/LightBlue y `MaterialDesign3.Defaults.xaml`.
- Se conservan los tres diccionarios heredados y sus claves. `WorkspaceDataGridStyles.xaml` es un diccionario adicional, no reemplaza `DataGridStyles.xaml`.
- Todas las claves nuevas empiezan con `SM.` y se aplican explícitamente. Los módulos anteriores todavía no adoptan el diseño. Los estilos de foco, validación y plantillas proceden de Material Design; se comprobarán visualmente en Windows. No se modifica la paleta global del toolkit para evitar regresiones.
- No hay migración, cambios de NuGet, lógica de negocio, repositorios ni operaciones sobre SQLite.

## 1. Preparar el repositorio
Desde la raíz del proyecto, cierra la aplicación y revisa:

```powershell
git status
git fetch origin
git switch feature/ui-redesign
git pull --ff-only origin feature/ui-redesign
git branch --show-current
git log -1 --oneline
dotnet build Almacen_Sistema.sln
```

Si hay cambios locales, guárdalos antes de sustituir archivos. El build anterior permite distinguir defectos preexistentes.

## 2. Integrar el ZIP
Descomprime el archivo `StockMaster_UI01_DesignSystem.zip` en la raíz (donde está App.xaml). No crees una carpeta intermedia. Solo `App.xaml` se reemplaza; los demás archivos son nuevos. Si tu `App.xaml` tiene cambios adicionales, conserva esos cambios y agrega las ocho referencias nuevas al final de MergedDictionaries en el mismo orden del archivo incluido. `Brushes.xaml` importa `Colors.xaml` por ruta relativa, no hace falta volver a importarlo.

```powershell
# Si lo descargaste en Descargas, desde la raíz del proyecto:
Expand-Archive -LiteralPath "$HOME\Downloads\StockMaster_UI01_DesignSystem.zip" -DestinationPath . -Force
git diff -- App.xaml
git status
```

No se requiere editar el .csproj: el SDK WPF incorpora por defecto los nuevos archivos XAML de tipo Page y los .cs. Si tu proyecto fue personalizado, verifica esas acciones de compilación en Visual Studio.

## 3. Verificar archivos y compilar

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-01\Verify-UI01.ps1
dotnet build Almacen_Sistema.sln
git diff --check
```

La verificación XML no sustituye el compilador WPF. Si aparece un error de recursos, conserva el mensaje y el archivo/línea exactos.

## 4. Abrir la muestra visual (solo temporalmente)
La ventana `DesignSystemPreviewWindow` contiene únicamente datos ficticios en memoria. No está conectada al menú ni al inicio de sesión. Para verla, abre `UI/Window/StockMasterWindow.xaml.cs` e inserta temporalmente **después de** `this.DataContext = vm;` esta línea:

```csharp
Loaded += (_, _) => new DesignSystemPreviewWindow { Owner = this }.ShowDialog();
```

La clase se encuentra en el mismo namespace de la ventana principal. Compila y ejecuta Stock Master; inicia sesión normalmente. Aparecerá la muestra modal. Comprueba botones, campos, calendario, tabla, selección y estados. Cierra la muestra con el botón inferior o Esc. Los botones de demostración no guardan ni eliminan nada. No escribas credenciales reales en el campo de prueba. Retira esa línea antes de publicar y vuelve a compilar. La ventana de muestra puede quedar en el repositorio como herramienta de pruebas manuales sin ruta de navegación.

## 5. Uso de estilos en incrementos futuros

```xml
<TextBlock Text="Catálogo de productos" Style="{StaticResource SM.Text.Title}"/>
<Button Content="Guardar" Style="{StaticResource SM.Button.Primary}" Command="{Binding SaveCommand}"/>
<TextBox Style="{StaticResource SM.Input.TextBox}" Text="{Binding ProductName, UpdateSourceTrigger=PropertyChanged}"/>
<DataGrid Style="{StaticResource SM.Table.Default}" ItemsSource="{Binding Products}" AutoGenerateColumns="False" IsReadOnly="True"/>
<Border Style="{StaticResource SM.Status.Warning}">
    <TextBlock Style="{StaticResource SM.Status.WarningText}" Text="Stock bajo"/>
</Border>
```

Los bindings de ejemplo son ilustrativos, no sustituyen los de una vista real. Conserva `x:Name`, comandos, eventos, validaciones, restricciones y propiedades funcionales locales. No apliques el nuevo DatePicker a controles que usan `CustomMaterialDatePickerStyle` sin conservar sus propiedades funcionales (por ejemplo, deshabilitar escritura manual y `Language=es-MX`). No cambies estilos locales masivamente. La tabla nueva no impone IsReadOnly, selección ni autogeneración: cada vista conserva esos atributos.

Los estilos de estado son visuales, no calculan el estado del inventario. El estado debe proceder del dato ya calculado por el módulo.

## 6. Publicar cuando las pruebas hayan pasado
Retira la línea temporal del paso 4. Revisa que no se hayan agregado archivos .db, backups, bin u obj.

```powershell
git add App.xaml Resources/Styles/Theme Resources/Styles/Buttons Resources/Styles/Inputs Resources/Styles/Tables/WorkspaceDataGridStyles.xaml Resources/Styles/Panels Resources/Styles/Feedback UI/Window/DesignSystemPreviewWindow.xaml UI/Window/DesignSystemPreviewWindow.xaml.cs Docs/UI-01
git diff --cached --stat
git diff --cached --check
git status
git commit -m "style: incorporar design system base de Stock Master (UI-01)"
git push origin feature/ui-redesign
```

No hagas merge a release/is-0.75 en este incremento. Si necesitas revertir un commit ya publicado, utiliza `git revert` en la rama de rediseño en vez de forzar el historial.

## 7. Catálogo de claves
- `SM.Color.*` / `SM.Brush.*`: paleta, estados y colores de interacción.
- `SM.Size.*`, `SM.Space.*`, `SM.Radius.*`: dimensiones DIP y espaciados.
- `SM.Font.Family`; `SM.Text.Title`, `Section`, `Subsection`, `Body`, `Label`, `Caption`.
- `SM.Button.Primary`, `Secondary`, `Danger`, `Text`.
- `SM.Input.TextBox`, `PasswordBox`, `ComboBox`, `DatePicker`, `TextArea`, `Search`, `CheckBox`.
- `SM.Table.Default`, `Header`, `Row`.
- `SM.Panel.Card`, `Subtle`.
- `SM.Status.Success`, `Warning`, `Danger`, `Info`, `Adjustment`, `Neutral` y respectivas variantes `...Text`.

## Referencias de compatibilidad
- Proyecto: https://github.com/olasdemar12/Almacen-WPF/tree/feature/ui-redesign
- Material Design 5.3.0 (código fuente): https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/tree/v5.3.0/src/MaterialDesignThemes.Wpf/Themes
- Configuración MD3: https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/blob/v5.3.0/src/MaterialDesignThemes.Wpf/Themes/MaterialDesign3.Defaults.xaml

## Límites
Se validó XML, claves y referencias propias de forma estática; se revisaron las claves base en el código fuente etiquetado v5.3.0. No se ha compilado ni renderizado WPF en Windows. No se garantiza apariencia exacta de los estados hasta probarlos con el toolkit. UI-02 introducirá navegación y ventana principal; UI-03 y siguientes aplicarán los estilos a las páginas existentes. No se modificó GitHub directamente.
