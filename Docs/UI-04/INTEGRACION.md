# UI-04 — Dashboard de inicio

Base verificada: `79eb7da218453a60b77d1ab02991f5a9c700f2fd` (`feature/ui-redesign`).

## Integración

1. Cierra Visual Studio. Desde la raíz del repositorio ejecuta `git switch feature/ui-redesign`, `git status --short` y `git rev-parse HEAD`. El árbol debe estar limpio y el commit debe coincidir con la base. Si existen cambios posteriores, revisa las diferencias antes de reemplazar archivos.
2. Descomprime el ZIP y copia su contenido a la raíz. Se reemplazan exclusivamente:
   - `UI/Views/InicioView.xaml`
   - `UI/Views/InicioView.xaml.cs`
   - `MVVM/ViewModels/Pages/Home/InicioViewModel.Methods.cs`
   - Se agrega la carpeta `Docs/UI-04/` con cuatro archivos.
3. Ejecuta `powershell -NoProfile -ExecutionPolicy Bypass -File .\Docs\UI-04\Verify-UI04.ps1`.
4. Compila `dotnet build .\Almacen_Sistema.sln` o desde Visual Studio Community 2026.
5. Ejecuta las pruebas de PRUEBAS.md con una base de pruebas. No borres ni restaures la base real para verificar estados vacíos.
6. Publica después de validar:

```powershell
git add UI/Views/InicioView.xaml UI/Views/InicioView.xaml.cs MVVM/ViewModels/Pages/Home/InicioViewModel.Methods.cs Docs/UI-04
git diff --cached --check
git commit -m "feat(ui): redisenar dashboard de inicio"
git push origin feature/ui-redesign
```

## Alcance y decisiones

- Se conservan el constructor de InicioView, los tres comandos y las cuatro acciones de acceso rápido, todas las fuentes y cálculos de indicadores, y el historial completo. Entradas y salidas de acceso rápido abren el mismo módulo Movimientos (no preseleccionan una operación).
- Los estilos `SM.Dashboard.*` son locales de la página; no se cambia App.xaml, ni estilos globales, ni NuGet, ni servicios, ni esquema o reglas de negocio.
- Distribución según ancho de la vista: tres tarjetas desde 750 DIP útiles, dos desde 500; cuatro accesos desde 920, dos desde 460; gráfica e historial en paralelo desde 1260. Debajo, se apilan. Ancho útil estimado = ancho del ScrollViewer menos 52 DIP. La tabla tiene altura acotada y desplazamiento horizontal propio; conserva virtualización y la selección por fila del Design System.
- Historial ordenado por fecha descendente y por ID descendente en empates; sin filtros ni truncamiento. Estado Confirmed visible. Cantidades sin redondeo adicional.
- Gráfica: conteo de registros confirmados Entrada/Salida, no suma de cantidades, hasta siete fechas con actividad, en orden ascendente; no es una ventana de siete días naturales. La paleta de SkiaSharp replica Primary/Navy. Estado vacío vinculado a MovementSeries.Length (o null), no al inventario.
- Stock bajo mantiene el criterio exacto Bajo, excluye Agotado. Valor del inventario mantiene la fórmula y formato monetario C2 previos; no se impone moneda nueva.
- Carga inicial sin mostrar ceros provisionales; error y reintento solo cuando una excepción llega a la vista. Algunos servicios existentes capturan sus propias excepciones y devuelven valores por defecto; UI-04 no cambia ese comportamiento ni garantiza detectar todas las fallas de lectura. Se deja para auditoría funcional.
- No se añadieron consultas ni operaciones de escritura. Se conserva el retraso de carga App.GetTime(). No hay actualización periódica nueva: volver a Inicio recarga como antes.

## Reversión antes de confirmar

Solo si partiste de un árbol limpio y no hay trabajo propio en esos tres archivos: `git restore -- UI/Views/InicioView.xaml UI/Views/InicioView.xaml.cs MVVM/ViewModels/Pages/Home/InicioViewModel.Methods.cs`. Elimina manualmente los cuatro documentos nuevos si deseas retirar todo el incremento. Después de commit, utiliza `git revert` del commit UI-04; no reescribas la historia de la rama.
