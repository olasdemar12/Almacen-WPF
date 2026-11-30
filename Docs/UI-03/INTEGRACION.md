# UI-03 — Inicio de sesión y recuperación de contraseña

## Base de integración

- Repositorio: olasdemar12/Almacen-WPF
- Rama exclusiva: `feature/ui-redesign`
- Base verificada: `a95ff00c689d4cd46636307bd49de8deba0dcfc2` (UI-02).
- .NET 8 / WPF / Material Design 5.3.0.

## Archivos

Reemplazar únicamente estos tres archivos de implementación:

- `MainWindow.xaml`
- `UI/Dialogs/Login/PasswordRecoveryWindow.xaml`
- `UI/Dialogs/Login/ErrorLoginDialog.xaml`

Añadir esta carpeta de documentación `Docs/UI-03`. No cambiar `App.xaml`, `.csproj`, los archivos C#, el Design System, los servicios de autenticación, recuperación, seguridad o SQLite.

## Integrar

1. Cerrar Visual Studio. Abrir PowerShell en la raíz del repositorio.
2. Ejecutar `git switch feature/ui-redesign`, `git status --short` y `git rev-parse HEAD`. El estado debe estar limpio y HEAD debe coincidir con la base indicada. Si no coincide, revisar los cambios antes de sobrescribir.
3. Extraer el ZIP fuera del repositorio. Copiar sus archivos y carpetas a la raíz respetando rutas, aceptando solo los tres reemplazos.
4. Ejecutar `powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-03\Verify-UI03.ps1` antes de hacer commit. El script no escribe archivos ni toca la base.
5. Compilar en Visual Studio o con `dotnet build .\Almacen_Sistema.sln`.
6. Ejecutar las pruebas de `PRUEBAS.md` en una base desechable o copia de pruebas (no en producción).
7. Confirmar que no existen modificaciones fuera del alcance:

```powershell
git status --short
git diff --check
git add MainWindow.xaml UI/Dialogs/Login/PasswordRecoveryWindow.xaml UI/Dialogs/Login/ErrorLoginDialog.xaml Docs/UI-03
git diff --cached --check
git commit -m "feat(ui): redisenar login y recuperacion de contrasena"
git push origin feature/ui-redesign
```

## Decisiones visuales

Login inicial centrado de 1000 × 640 DIP, redimensionable (mínimo 760 × 480). Se elimina el estado maximizado obligatorio, ToolWindow y Topmost. Panel de marca azul marino y formulario blanco con recursos SM existentes. El formulario usa scroll en pantallas bajas. Enter activa el botón de inicio de sesión cuando el foco no consume la tecla. Los bindings pasan a actualización explícita PropertyChanged para no depender de perder el foco; se conserva PasswordHelper. Durante IsBusy se deshabilita el formulario y se muestra un indicador separado. Recuperación modal centrada en el propietario, 520 × 660 DIP, redimensionable, con scroll y botón Cerrar fijo. Las contraseñas nuevas se pueden revelar; la respuesta de seguridad permanece enmascarada. El estado usa color informativo y texto, sin inferir la severidad de mensajes del servicio. El diálogo conserva su comando CloseDialogCommand y sus bindings Titulo/Mensaje.

## Reversión antes del commit

Con la base indicada y sin cambios ajenos, ejecutar:

```powershell
git restore --source=HEAD --staged --worktree -- MainWindow.xaml UI/Dialogs/Login/PasswordRecoveryWindow.xaml UI/Dialogs/Login/ErrorLoginDialog.xaml
```

Retirar manualmente solo `Docs/UI-03` si se desea eliminar la documentación. No ejecutar reset global. Después de publicar, utilizar un revert del commit específico previa revisión.
