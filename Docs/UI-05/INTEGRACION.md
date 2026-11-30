# UI-05 — Catálogos de productos y proveedores

Base: `40270be420414f9de86b4c752f0680c77310e3b3` (`feature/ui-redesign`).

## Integración
1. Cierra Visual Studio. Ejecuta `git switch feature/ui-redesign`, `git status --short` y `git rev-parse HEAD`. El árbol debe estar limpio y coincidir con la base indicada. Si no coincide, revisa las diferencias antes de reemplazar archivos.
2. Copia el contenido del ZIP en la raíz del repositorio; se sustituyen únicamente los archivos listados a continuación y se agrega `Docs/UI-05/`.
3. Ejecuta `powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-05\Verify-UI05.ps1` antes de crear el commit.
4. Ejecuta `dotnet build .\Almacen_Sistema.sln`. Usa una base de datos de pruebas para las operaciones de escritura. Sigue `PRUEBAS.md` y revisa la ventana de salida de Visual Studio en busca de errores de binding.
5. Si todo funciona, agrega solamente los archivos del incremento y publica la rama. No hay cambios en App.xaml, NuGet, servicios, repositorios, migraciones ni esquemas de SQLite.

## Archivos de implementación
- `UI/Forms/Category/CategoryFormView.xaml`
- `UI/Forms/Product/ProductFormView.xaml`
- `UI/Panels/Products/CategorysManagementControl.xaml`
- `UI/Views/ProductosView.xaml`
- `UI/Views/ProductosView.xaml.cs`
- `UI/Views/SuppliersView.xaml`
- `UI/Views/SuppliersView.xaml.cs`

## Decisiones
- Productos: búsqueda exacta por nombre/código, con lupa o Enter, y filtros por categoría/tipo de venta independientes; el estado vacío depende de HasItems del DataGrid.
- Proveedores: filtrado dinámico tal como existía; dos columnas a partir de 800 DIP de ancho útil y una columna por debajo. La redistribución no reconstruye el editor ni recarga datos. El catálogo tiene altura acotada y la página admite desplazamiento vertical.
- Formularios: cabeceras locales, sin cambiar el PanelControl compartido; se mantiene el cierre mediante DialogHost y los comandos originales. El formulario de producto tiene desplazamiento interno para ventanas pequeñas. El modo Producto Encontrado conserva Eliminar y Cerrar; los demás modos conservan Cancelar.
- Se conserva TextBoxPrecieControl, LoadingButtonControl y LoadingViewControl sin modificar sus implementaciones. Los campos monetarios mantienen su formato, tamaño interno y comportamiento anterior.
- Los diálogos de confirmación de eliminación y el control compartido de paneles se mantienen para UI-11.
- La edición de proveedores, los mensajes del servicio y las validaciones conservan su comportamiento original; no se introducen restricciones nuevas.

## Publicación
```powershell
git add UI/Views/ProductosView.xaml UI/Views/ProductosView.xaml.cs UI/Views/SuppliersView.xaml UI/Views/SuppliersView.xaml.cs UI/Forms/Product/ProductFormView.xaml UI/Forms/Category/CategoryFormView.xaml UI/Panels/Products/CategorysManagementControl.xaml Docs/UI-05
git diff --cached --check
git commit -m "feat(ui): redisenar catalogos de productos y proveedores"
git push origin feature/ui-redesign
```
