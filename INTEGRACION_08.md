# Stock Master — Incremento 08

1. Cerrar la aplicación. Crear respaldo mediante sqlite3 -readonly StockMaster.academic.db ".backup StockMaster.pre-orders.db".
2. Descomprimir el ZIP en la raíz del proyecto. No sustituye archivos de código existentes; no requiere migración. La base debe estar en versión 2.
3. En MVVM/ViewModels/Window/StockMasterViewModel.cs agregar al final de MenuItems (coma después del elemento anterior):

```csharp
new MenuNavItem("Pedidos", PackIconKind.PackageVariant, new OrdersView(accessEnabled))
```

En el switch de navegación:

```csharp
case "Pedidos":
    ContentPage = new OrdersView(this.userAccess);
    break;
```

4. Compilar y ejecutar. Crear un proveedor asociado a un producto activo, definir política de caducidad y registrar un lote nuevo apto desde Lotes.
5. Crear un pedido de 12 unidades a Almacen y 8 a Piso del mismo producto. Confirmar que inventario no cambia. En Historial seleccionar pedido y renglón de almacén, agregar 10 al lote. Seleccionar renglón de piso y agregar 8. Confirmar conjuntamente. El acumulado debe ser 10/12 y 8/8; inventario aumenta 10. Recepcionar las 2 restantes después. Verificar historial y filtro.
6. Ejecutar `sqlite3 -readonly StockMaster.academic.db ".read DataBase/Verification/verify_008_orders.sql"`. Cuatro indicadores deben ser cero y la versión debe seguir en 2.
7. Probar excedente con observación obligatoria, folios y cancelación. Las recepciones de pedidos se registran desde Pedidos, no desde Movimientos (que registra recepciones sin pedido).

Limitaciones: sin edición/cancelación de pedidos confirmados, sin gestión comercial de excedentes, sin devolución/reposición. La interfaz usa code-behind para eventos y servicio independiente para reglas y persistencia. El vínculo de movimiento con la línea se identifica por cabecera, producto, lote y folio compuesto con ID de detalle; no se añade una FK específica. No se han compilado C# y WPF en Windows. Las pruebas SQL usaron una copia en memoria del esquema de inventario versión 1; las tablas de pedidos no cambian en versión 2.
