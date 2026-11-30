# UI-01.1 — Correcciones de búsqueda, fecha y selección

## Integración
Sobre UI-01 ya instalado, en feature/ui-redesign, copiar los cuatro archivos del ZIP manteniendo sus rutas. No sustituye App.xaml ni modifica la base de datos. El auxiliar existente `Resources/Helpers/DataPicker - Control/DatePickerHelper.cs` debe permanecer en el proyecto. Si existen cambios locales, comparar antes de reemplazar.

## Búsqueda reutilizable
`SM.Input.Search` reserva espacio a la izquierda; ya no dibuja una lupa decorativa. En cada vista que lo adopte, añadir el botón real como segundo hijo del Grid. Ejemplo para un ViewModel con un comando de búsqueda (adaptar nombres a cada módulo):

```xml
<Grid>
    <TextBox Style="{StaticResource SM.Input.Search}"
             Text="{Binding Search, UpdateSourceTrigger=PropertyChanged}">
        <TextBox.InputBindings>
            <KeyBinding Key="Enter" Command="{Binding SearchCommand}"/>
        </TextBox.InputBindings>
    </TextBox>
    <Button Style="{StaticResource SM.Input.SearchButton}"
            Command="{Binding SearchCommand}"/>
</Grid>
```
No se introduce un comando ficticio en los módulos existentes. Para módulos con filtro automático, conectar el botón al comando de filtrado que corresponda al rediseñarlos. En la muestra, Click y Enter llaman al mismo método y filtran cuatro registros en memoria por producto, lote, cantidad o estado; vacío muestra todos.

## Fecha
`SM.Input.DatePicker` utiliza `helpers:DatePickerHelper.DisableManualInput=True`, auxiliar existente que marca el PART_TextBox como solo lectura, impide escritura y pegado, y conserva el botón del calendario. Se fija formato Short y Language es-MX; el binding de SelectedDate permanece a cargo de la vista. No se cambia el formato de persistencia SQLite. Verificar con el calendario, teclado y pegado, incluyendo reabrir el control tras cambiar de pestaña.

## Tabla
`SM.Table.Default` adopta `SM.Table.Cell`: fondo transparente en celdas seleccionadas, sin borde de foco; la fila dibuja el fondo azul seleccionado. SelectionUnit=FullRow (una vista puede sobrescribirlo si necesita otro comportamiento). No modifica IsReadOnly, SelectionMode ni AutoGenerateColumns. El foco y la navegación por teclado siguen operativos; solo se retira el indicador individual de celda. Si una columna define CellStyle local, revisar que no reintroduzca el borde.

## Pruebas en Windows
1. Ejecutar `powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-01\Verify-UI01.ps1` desde raíz. Se esperan 127 claves SM (dos más que UI-01).
2. Ejecutar `dotnet build Almacen_Sistema.sln` y abrir DesignSystemPreviewWindow con el procedimiento anterior.
3. Buscar `Leche` por clic y Enter: 2 registros. `L31`: 1. Texto inexistente: 0. Vacío: 4. Verificar cursor y reacción de la lupa.
4. Intentar escribir letras, números, símbolos y pegar texto en fecha. Abrir calendario, seleccionar fecha y verificar que se refleja. Repetir después de cambiar foco. Comprobar acceso al calendario por teclado.
5. Clic en diferentes celdas de una fila, flechas arriba/abajo y pérdida de foco: comprobar que la fila se resalta uniformemente, sin cuadro individual ni fondo gris sobre cada celda.
6. Confirmar que Observaciones mantiene el texto de ejemplo (no se modificó) y que las vistas heredadas siguen funcionando.
7. Eliminar la apertura temporal de la muestra si sigue en StockMasterWindow.xaml.cs; no incluirla en el commit.

## Alcance de verificación
Se validó XML, unicidad de 127 claves, referencias SM y correspondencia de eventos de búsqueda. Las claves base Material Design se consultaron en v5.3.0. No se ejecutó WPF ni se compiló C# en Windows. Los resultados de ejecución deben comprobarse localmente. No se hicieron cambios remotos.
