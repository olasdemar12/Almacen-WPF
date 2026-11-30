# Verificación estática UI-03

Base comprobada en GitHub: `a95ff00c689d4cd46636307bd49de8deba0dcfc2`, rama `feature/ui-redesign`. Se revisaron las tres vistas originales, sus code-behind, LoginViewModel, PasswordHelper, App.xaml, estilos UI-01 y las reglas relevantes del servicio de seguridad.

| Comprobación | Resultado |
|---|---|
| XML de los tres XAML | Correcto (parser XML) |
| x:Class de cada vista | Conservado |
| Nombres y tipos de controles de recuperación | 7 de 7 conservados |
| TxtPassword, PasswordHelper, Username, Passworduser, AuthenticationCommand, IsBusy | Conservados |
| RootDialog, RecoverPassword_Click y eventos de recuperación | Conservados |
| Titulo, Mensaje y CloseDialogCommand | Conservados |
| MaxLength de los cuatro campos de recuperación | Conservado |
| Referencias de recursos | 35 claves distintas contrastadas con los diccionarios existentes y los estilos Material Design; MaterialDesignCircularProgressBar ya estaba en MainWindow y MaterialDesignOutlinedPasswordBox se confirmó en v5.3.0 |
| Archivos C#, servicios, base de datos, App.xaml, NuGet | No incluidos en el paquete |

No se dispone de compilador WPF, Windows ni PowerShell en el entorno local. El script Verify-UI03.ps1 se entrega para ejecutar antes del commit; no se ejecutó aquí. El análisis XML no verifica semántica BAML, bindings en tiempo de ejecución, comportamiento del ojo, foco, escalado ni interacción modal. Es indispensable compilar y ejecutar PRUEBAS.md. No se realizaron cambios remotos.
