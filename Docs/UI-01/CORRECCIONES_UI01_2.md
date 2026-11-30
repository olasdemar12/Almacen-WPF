# Stock Master — UI-01.2

## Integración
Requiere UI-01 y UI-01.1 previamente integrados. Cierra la aplicación, verifica `git status` y `git branch --show-current` (feature/ui-redesign). Extrae este ZIP en la raíz del proyecto. Reemplaza los cuatro archivos XAML/C# indicados abajo; conserva cualquier edición local adicional revisando git diff. No reemplaza App.xaml ni modifica SQLite, servicios, repositorios o NuGet.

- Resources/Styles/Inputs/InputStyles.xaml: SM.Input.PasswordBox utiliza MaterialDesignOutlinedRevealPasswordBox (v5.3.0), comienza oculto y permite enfocar el botón con Tab. Se conserva PasswordBox; no se añade un segundo mecanismo de credenciales propio.
- Resources/Styles/Tables/WorkspaceDataGridStyles.xaml: SM.Table.Default establece CanUserReorderColumns=False y CanUserSortColumns=False. Conserva FullRow y SM.Table.Cell de UI-01.1. El redimensionamiento de columnas no se deshabilita.
- UI/Window/DesignSystemPreviewWindow.xaml y .xaml.cs: seis filas ficticias al iniciar, columnas proporcionadas con mínimos, botón Mostrar todos, contador de resultados y contraseña ficticia para probar la visibilidad. No utiliza SQLite.

## Verificación
Desde la raíz:
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-01\Verify-UI01.ps1
dotnet build Almacen_Sistema.sln
```
Esperado: 127 claves SM únicas y verificación estática correcta. Abre DesignSystemPreviewWindow mediante el mecanismo temporal de UI-01 (si lo retiraste, vuelve a agregarlo solo para esta prueba).

1. La contraseña ficticia se muestra enmascarada al abrir. Pulsa el ojo: debe mostrar DemoStock2026; vuelve a pulsarlo: debe ocultarse. Escribe otro valor, alterna dos veces y comprueba que conserva el valor. Comprueba Tab y Espacio sobre el botón. No uses una contraseña real en la muestra.
2. Comprueba que se muestran seis filas inicialmente. Intenta arrastrar Lote antes de Producto: el orden no debe cambiar. Pulsa Producto y Saldo varias veces: las filas deben conservar su orden y no aparecer flechas de ordenamiento. Selecciona filas con ratón y teclado: el resaltado debe ser uniforme, sin borde de celda.
3. Busca Leche (2), L31 (1), NoExiste (0). Pulsa Mostrar todos (6). Comprueba el calendario sin escritura manual y el botón de búsqueda con Enter, conservados de UI-01.1.
4. Retira la apertura temporal de la muestra si procede. Compila de nuevo y verifica git diff.

## Commit
```powershell
git add Resources/Styles/Inputs/InputStyles.xaml Resources/Styles/Tables/WorkspaceDataGridStyles.xaml UI/Window/DesignSystemPreviewWindow.xaml UI/Window/DesignSystemPreviewWindow.xaml.cs Docs/UI-01/CORRECCIONES_UI01_2.md
git diff --cached --check
git commit -m "fix(ui): mostrar contraseña y fijar orden de columnas (UI-01.2)"
git push origin feature/ui-redesign
```

## Alcance y limitaciones
La plantilla nativa se verificó en el código fuente de Material Design v5.3.0. Los estilos son explícitos: solo afectan controles que usan SM.Input.PasswordBox y SM.Table.Default. La visibilidad puede mantenerse activada hasta que el usuario vuelva a pulsar el ojo. No se guardan valores de prueba en la base. La verificación de XML, claves SM y lógica equivalente de filtrado se completó; WPF no se compiló ni ejecutó en Windows en el entorno de creación. El comportamiento real requiere prueba local.
