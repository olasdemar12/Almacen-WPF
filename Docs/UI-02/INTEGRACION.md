# Stock Master | UI-02 — Integración

Base comprobada en GitHub: `e4da9472d1a934ff85a3537cf251439e483f9ba2` (`feature/ui-redesign`). Referencia funcional: `release/is-0.75`. Entrega local, sin commits ni escrituras remotas.

## 1. Preparación

Cerrar Stock Master y Visual Studio antes de copiar. En PowerShell, ubicado en la raíz del repositorio (donde está `Almacen_Sistema.sln`):

```powershell
git switch feature/ui-redesign
git status --short
git rev-parse HEAD
```

El estado debe estar limpio y el HEAD debe coincidir con la base arriba indicada. Si no coincide, no sobrescribir los archivos: revisar el diff y reconciliar primero. Si faltan los cambios UI-01, actualizar la rama mediante `git pull --ff-only` únicamente con el árbol limpio y verificar el HEAD de nuevo.

## 2. Copia

Extraer el ZIP en una carpeta temporal. Copiar el contenido de su raíz a la raíz del repositorio, preservando las rutas. Se sustituyen cinco archivos y se añade un diccionario XAML; la documentación se añade en `Docs/UI-02`.

| Operación | Ruta |
|---|---|
| Sustituir | `App.xaml` |
| Sustituir | `UI/Window/StockMasterWindow.xaml` |
| Sustituir | `UI/Window/StockMasterWindow.xaml.cs` |
| Sustituir | `MVVM/ViewModels/Window/StockMasterViewModel.cs` |
| Sustituir | `Resources/Funcionamiento/NavItem/MenuNavItem.cs` |
| Nuevo | `Resources/Styles/Navigation/NavigationStyles.xaml` |
| Nuevos | `Docs/UI-02/INTEGRACION.md`, `PRUEBAS.md`, `Verify-UI02.ps1`, `VERIFICACION_ESTATICA.md` |

No copiar un proyecto completo ni una base de datos. El proyecto SDK WPF ya incorpora automáticamente los archivos XAML y C# nuevos; no editar el `.csproj`. Conservar los dos archivos de `DesignSystemPreviewWindow`. No cambiar `MainWindow` (login).

## 3. Verificación antes de compilar

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-02\Verify-UI02.ps1
git status --short
git diff --check HEAD
git diff --stat HEAD
```

El script es local, de solo lectura; no restaura, modifica ni envía archivos. Se ejecuta antes del commit y exige la rama y base exactas. Revisar los cambios en Visual Studio / Git Changes, incluidos los archivos nuevos.

Abrir la solución, compilar y ejecutar con F5. También se puede compilar en Windows desde la raíz:

```powershell
dotnet build .\Almacen_Sistema.sln
```

Si aparece un error, conservar el diagnóstico completo (código, archivo y línea). No actualizar paquetes automáticamente. Ejecutar todos los casos de `PRUEBAS.md` sobre una base de pruebas; en especial no ejecutar restauraciones o operaciones destructivas contra datos reales.

## 4. Publicación únicamente después de validar

```powershell
git add App.xaml UI/Window/StockMasterWindow.xaml UI/Window/StockMasterWindow.xaml.cs MVVM/ViewModels/Window/StockMasterViewModel.cs Resources/Funcionamiento/NavItem/MenuNavItem.cs Resources/Styles/Navigation/NavigationStyles.xaml Docs/UI-02
git diff --cached --stat
git diff --cached --check
git commit -m "feat(ui): redisenar ventana principal y navegacion lateral"
git push origin feature/ui-redesign
```

No fusionar con `release/is-0.75`, `develop` o `main` como parte de este incremento.

## 5. Decisiones técnicas

- Se conserva `ContentPage` como contenido de un `Frame`, así como `SelectedMenuItem`, `TitlePage` y `MenuItems`. `MenuItemsView` presenta la colección agrupada. `CurrentUser.NameUser` muestra la sesión auténtica, no un nombre fijo.
- `ModuleId` es un enum con valores explícitos. El elemento contiene una fábrica de `Page` y no una instancia: al seleccionar un módulo diferente se crea una nueva vista, igual que en la navegación funcional anterior. Se evita construir las doce vistas al inicio. No se introduce caché ni persistencia del estado de formularios al navegar.
- Los tres callbacks de Inicio navegan por ID y asignan la misma propiedad seleccionada del menú. Los cuatro botones existentes mantienen su XAML y sus comandos (dos usan Movimientos).
- Se preserva la instancia de `UserAccess` para Movimientos, Conteos, Pedidos, Devoluciones y Configuración. El nombre de usuario se lee desde esa misma instancia; no se muestra la contraseña.
- Menú expandido por defecto, 224 DIP; compacto, 64 DIP; barra superior de 60 DIP. El menú tiene desplazamiento vertical y los iconos tienen tooltip. Las agrupaciones son de presentación, no de autorización.
- Se cambia a borde nativo de Windows, sin `Topmost`, con maximización inicial y tamaño mínimo 760 × 480 DIP. La ventana no añade un botón de cerrar sesión, no existente en el alcance actual.
- No se envuelve el Frame en otro ScrollViewer para evitar medición infinita de DataGrid y páginas existentes. Los módulos con anchos rígidos pueden requerir refinamiento en UI-04 a UI-10. El menú compacto permite ganar 160 DIP de ancho.
- Se conserva `DialogsRoot` y las cuatro vinculaciones originales de NotificationControl, desplazando visualmente las notificaciones bajo la barra superior. El Design System preview se conserva sin apertura automática.
- No se cambian `Services`, `DataBase`, `BaseDirectory`, `Composition`, vistas de módulos, login, paquetes ni reglas de negocio.
