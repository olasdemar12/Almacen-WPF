# Solo lectura. Ejecutar desde la raíz del repositorio antes del commit UI-04.
$ErrorActionPreference = 'Stop'
$base = '79eb7da218453a60b77d1ab02991f5a9c700f2fd'
$branch = 'feature/ui-redesign'
$root = git rev-parse --show-toplevel
if ($LASTEXITCODE -ne 0) { throw 'No se encontró el repositorio.' }
Push-Location $root
try {
    $actualBranch = git branch --show-current
    if ($actualBranch -ne $branch) { throw "Rama incorrecta: $actualBranch" }
    $head = git rev-parse HEAD
    if ($head -ne $base) { throw "Base diferente: $head. Revisar cambios antes de integrar." }
    $expected = @('UI/Views/InicioView.xaml','UI/Views/InicioView.xaml.cs','MVVM/ViewModels/Pages/Home/InicioViewModel.Methods.cs','Docs/UI-04/INTEGRACION.md','Docs/UI-04/PRUEBAS.md','Docs/UI-04/VERIFICACION_ESTATICA.md','Docs/UI-04/Verify-UI04.ps1')
    $tracked = @(git diff --name-only HEAD --)
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo revisar git diff.' }
    $untracked = @(git ls-files --others --exclude-standard)
    if ($LASTEXITCODE -ne 0) { throw 'No se pudieron revisar archivos nuevos.' }
    $changed = @($tracked + $untracked | Sort-Object -Unique)
    $extra = @($changed | Where-Object { $_ -notin $expected })
    if ($extra.Count) { throw "Archivos ajenos a UI-04: $($extra -join ', ')" }
    foreach ($path in $expected) {
        if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "Falta $path" }
        if ($path -notin $changed) { throw "No se detectó el cambio esperado: $path" }
    }
    $xaml = Get-Content -Raw -Encoding UTF8 -LiteralPath 'UI/Views/InicioView.xaml'
    [xml]$xml = $xaml
    $tokens = @('TotalProductsRegisted','ValueTotalInventory','StockLows','MovementSeries','MovementXAxes','MovementYAxes','TransactionHistoryItems','RegisterDate','ProductName','TypeMovement','Quantity','Confirmed','ProductsGrid','MoveToProductsCommand','MoveToMovementsCommand','MoveToDocumentsCommand','MovementSeries.Length','TransactionHistoryItems.Count','Retry_Click','DashboardScroll_SizeChanged')
    foreach ($token in $tokens) { if (!$xaml.Contains($token)) { throw "Falta contrato XAML: $token" } }
    if ([regex]::Matches($xaml, 'Command="\{Binding MoveToMovementsCommand\}"').Count -ne 2) { throw 'Deben conservarse los dos accesos a Movimientos.' }
    if ($xaml.Contains('InventoryItems.Count')) { throw 'El estado vacío de la gráfica no debe depender del inventario.' }
    $methods = Get-Content -Raw -Encoding UTF8 -LiteralPath 'MVVM/ViewModels/Pages/Home/InicioViewModel.Methods.cs'
    foreach ($token in @('GetAllProductsAsync','GetValueInventory','GetInventoryRows','GetRowMovementsGrafic','GetAllTransactionAsync','StateStockInventory.Bajo','.Take(7)','.ThenByDescending(m => m.IdMovement)')) {
        if (!$methods.Contains($token)) { throw "Falta contrato de presentación: $token" }
    }
    git diff --check HEAD --
    if ($LASTEXITCODE -ne 0) { throw 'git diff --check detectó problemas.' }
    Write-Host 'UI-04: verificación estática local superada. Compilar y ejecutar pruebas en Windows.' -ForegroundColor Green
} finally { Pop-Location }
