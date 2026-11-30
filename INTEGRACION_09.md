# Incremento 09 — Devoluciones, incidencias y reposiciones

## Antes de ejecutar la aplicación
1. Cierra Stock Master. Comprueba `git status` y conserva tus cambios.
2. Comprueba `sqlite3 -readonly StockMaster.academic.db "PRAGMA user_version;"` (debe ser 2).
3. Copia preventiva: `sqlite3 -readonly StockMaster.academic.db ".backup StockMaster.pre-returns.db"`. No subas la base ni respaldos a GitHub.
4. Descomprime este ZIP en la raíz. Los cuatro archivos de historial/reportes reemplazan versiones previas; revisa `git diff` para preservar cambios propios.
5. Ajusta los tres controles de versión descritos abajo, antes de iniciar la aplicación.
6. Ejecuta `sqlite3 -bail StockMaster.academic.db ".read DataBase/Migrations/003_returns.sql"`. No repitas la migración si ya tiene versión 3. Si falla, no fuerces user_version; revisa el error y conserva el respaldo.
7. Integra la navegación, compila y ejecuta.

## Compatibilidad con versión 3
- `Services/Data/Suppliers/SupplierRepository.cs`: cambia `if (version is not (1 or 2))` a `if (version is not (1 or 2 or 3))`.
- `Services/Security/AccountSecurityService.cs`: cambia únicamente `if(version==2) return;` a `if(version is 2 or 3) return;`. No cambies `PRAGMA user_version=2` de la migración 002.
- `Services/Backup/AcademicBackupService.cs`: dentro de Validate cambia `!=2` a `!=3` en la comprobación de `PRAGMA user_version;`, y el mensaje a `(versión 3)`. Conserva la comparación de esquema, integridad, claves y credenciales. Los respaldos v2 no se restauran sobre v3; conserva la copia preventiva para regresar también al código anterior si fuera necesario.

## Navegación
En `MVVM/ViewModels/Window/StockMasterViewModel.cs`, agrega al final de MenuItems (con la coma en el elemento anterior):
```csharp
new MenuNavItem("Devoluciones", PackIconKind.PackageVariant, new ReturnsView(accessEnabled))
```
En el switch:
```csharp
case "Devoluciones":
    ContentPage = new ReturnsView(this.userAccess);
    break;
```

## Uso y verificación
- Registrar caducidad de un lote vencido (fecha anterior al día de registro), o incidencia de daño/merma/otro. Para piso se documenta lote de etiqueta y, para caducidad, fecha. El proveedor debe estar asociado al producto; esa asociación por sí sola no demuestra origen: verifica físicamente el proveedor.
- Seleccionar incidencia, crear devolución pendiente. El saldo no cambia.
- Enviar devolución de almacén. Si previamente se descontó esa mercancía, escribe su folio exacto. No elijas una salida de abastecimiento a piso. Una salida no se puede reutilizar para otra devolución. No dupliques incidencias físicas.
- Para piso, el envío no cambia el inventario.
- Reposición: elige lote vigente no migrado con política de caducidad compatible. Se registra una entrada vinculada; la devolución queda enviada hasta recibir toda la cantidad. No se permiten excedentes. Rechazo solo para enviada sin reposición; no reincorpora mercancía automáticamente.
- Adjunta una foto JPEG/PNG de hasta 10 MiB, exporta un respaldo v3 y restaura en una copia de prueba; guarda la foto desde la interfaz y comprueba que abre.
- En Reportes: Caducados registrados y Devoluciones a proveedores, filtros de texto/periodo, CSV; en Historial, Devolución tiene variación cero porque el descuento físico ya está en Salida, y la reposición aparece como Entrada con motivo y folio relacionado.
- `sqlite3 -readonly StockMaster.academic.db ".read DataBase/Verification/verify_009_returns.sql"`: versión 3, integridad ok, sin claves foráneas inválidas, MismatchedStock/InvalidReturnExit/InvalidReplacement/InvalidReplacementState = 0.
- Ejecuta también las verificaciones 005, 007 y 008. La versión esperada ahora es 3.

## Limitaciones
Un producto/incidencia por folio de devolución. El vínculo de salida existente se realiza manualmente por folio; no hay detección automática de duplicidad física entre incidencias distintas. No hay edición de incidencias ni devolución multilínea. Reposición a almacén exclusivamente. La fotografía se consulta guardando el archivo, no con un visor integrado. La política de rechazo y reposición parcial es provisional. El historial académico y reportes incluyen eventos documentales; el módulo Documentos anterior conserva sus consultas de movimientos físicos. El código C# y WPF no se compiló en el entorno de creación; requiere auditoría local. Las pruebas SQL simulan las operaciones, no ejecutan el servicio C#.
