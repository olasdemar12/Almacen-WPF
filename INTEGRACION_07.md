# Incremento 07 — seguridad y respaldo

1. Cerrar Stock Master y crear una copia privada de StockMaster.academic.db mediante `.backup`.
2. Extraer en la raíz del proyecto. Se sustituyen App.xaml.cs, MainWindow.xaml.cs, los dos UserAccessRepository.cs y DatabaseAuthenticationService.cs. Si tienes ediciones locales, compáralas primero.
3. En MainWindow.xaml, justo después del botón Ingresar y antes del cierre del StackPanel que contiene el formulario, insertar:

```xml
<Button Content="¿Olvidaste tu contraseña?"
        Click="RecoverPassword_Click"
        Margin="30,5,30,10" Height="36"/>
```

4. En MVVM/ViewModels/Window/StockMasterViewModel.cs, sustituir `new ConfiguracionView(accessEnabled)` por `new AcademicSettingsView(accessEnabled)` en MenuItems. En el caso Configuración del switch, sustituir la asignación por `ContentPage = new AcademicSettingsView(this.userAccess);`.
5. Agregar a .gitignore, si aún no están, `*.db-wal`, `*.db-shm`, `*.db-journal`, `*.db.tmp` y `*.db.*.tmp`. No subir la base ni sus respaldos.
6. Compilar antes de ejecutar. El primer arranque migra automáticamente la base académica de versión 1 a 2. No ejecutar la migración 001 nuevamente. La migración usa PBKDF2 y VACUUM; no modifica el archivo StockMaster.db original.
7. Probar inicio de sesión previo, cambio de contraseña, recuperación con pregunta configurada, respuestas incorrectas, exportación y restauración sobre datos de prueba. La restauración cierra la aplicación.
8. Ejecutar `sqlite3 -readonly StockMaster.academic.db ".read Database/Verification/verify_007_security.sql"` (user_version=2; integrity_check=ok; UnprotectedPasswords=0; UnprotectedAnswers=0; MismatchedStock=0).

Limitaciones: el respaldo es compatible con el mismo esquema versión 2. No existen evidencias fotográficas en la versión actual; no incluye archivos externos. Las preguntas de seguridad son menos robustas que otros métodos de recuperación; los intentos fallidos de recuperación se bloquean temporalmente. Las cuentas existentes no tienen pregunta hasta configurarla. La vista nueva reemplaza el acceso a configuración heredada; los reportes CSV siguen disponibles desde Reportes. El cambio de nombre de usuario no se ofrece en esta versión. Se conserva la arquitectura de servicios, con eventos de code-behind para los PasswordBox y diálogos de archivo. No se ha compilado WPF en Windows.
