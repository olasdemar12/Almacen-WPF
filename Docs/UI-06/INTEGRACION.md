# UI-06 — Inventario y lotes

Base remota consultada: `40270be420414f9de86b4c752f0680c77310e3b3` (UI-04). El usuario confirmó UI-05; al consultar GitHub aún no aparecía su commit. Los cinco archivos de este incremento no se cruzan con el ZIP de UI-05. Se admiten commits posteriores si los cinco blobs base son idénticos.

## Integrar
1. En la raíz del repositorio, `git switch feature/ui-redesign`. Revisar `git status --short`. Si UI-05 todavía no está publicado, confirmar sus cambios por separado antes de UI-06. No perder trabajo local.
2. Extraer este ZIP a una carpeta temporal. Desde la raíz del repositorio ejecutar `powershell -NoProfile -ExecutionPolicy Bypass -File "RUTA_TEMPORAL\Docs\UI-06\Verify-UI06.ps1" -Preflight`. Si falla, no reemplazar los archivos; revisar las diferencias.
3. Cerrar Visual Studio y copiar las carpetas UI, MVVM y Docs a la raíz, respetando la estructura. Reemplazar exclusivamente los cinco archivos listados en el script.
4. Ejecutar `powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-06\Verify-UI06.ps1` desde la raíz.
5. Compilar `dotnet build .\Almacen_Sistema.sln`. Realizar PRUEBAS.md en Windows con datos de prueba. Revisar `git diff --check` y `git status --short`.
6. Publicar solo los archivos de UI-06:

```powershell
git add UI/Views/InvetarioView.xaml UI/Views/LotsView.xaml UI/Views/LotsView.xaml.cs UI/Panels/Inventory/InventoryInformationControl.xaml MVVM/ViewModels/Pages/Inventory/InventoryViewModel.Methods.cs Docs/UI-06
git diff --cached --check
git commit -m "feat(ui): redisenar inventario y lotes"
git push origin feature/ui-redesign
```

## Alcance
Se mantienen la búsqueda automática de inventario (300 ms), las fechas de último movimiento y la selección de fila que abre DialogsRoot. El stock mínimo conserva el control especializado, el mínimo de 5 y el guardado automático existente. Se añade únicamente una notificación de Categories en el ViewModel. Lotes conserva el servicio, los comandos y el saldo inicial cero. No hay edición de caducidad de lotes existentes en la vista base: no se incorpora como funcionalidad nueva. La política de caducidad y la fecha de alta sí están disponibles. FEFO se presenta como recomendación, no como obligación. El diseño de PanelControl compartido se conserva hasta UI-11.

## Reversión
Antes de confirmar UI-06, restaurar exclusivamente los cinco archivos a HEAD si no contienen otros cambios propios (git restore --worktree -- rutas); retirar Docs/UI-06. Si ya se confirmó el incremento, usar git revert sobre ese commit si corresponde. No restaurar toda la rama.
