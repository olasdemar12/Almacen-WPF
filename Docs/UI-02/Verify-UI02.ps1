# UI-02: comprobacion local, solo lectura. Ejecutar antes del commit.
$ErrorActionPreference = 'Stop'
$root = (git rev-parse --show-toplevel)
if ($LASTEXITCODE -ne 0) { throw 'No se encontro un repositorio Git.' }
Push-Location $root
try {
    $base = 'e4da9472d1a934ff85a3537cf251439e483f9ba2'
    if ((git branch --show-current) -ne 'feature/ui-redesign') { throw 'Rama incorrecta.' }
    if ((git rev-parse HEAD) -ne $base) { throw 'HEAD distinto de la base verificada; revisar antes de integrar.' }
    $allowed = @(
        'App.xaml',
        'UI/Window/StockMasterWindow.xaml',
        'UI/Window/StockMasterWindow.xaml.cs',
        'MVVM/ViewModels/Window/StockMasterViewModel.cs',
        'Resources/Funcionamiento/NavItem/MenuNavItem.cs',
        'Resources/Styles/Navigation/NavigationStyles.xaml',
        'Docs/UI-02/INTEGRACION.md',
        'Docs/UI-02/PRUEBAS.md',
        'Docs/UI-02/Verify-UI02.ps1',
        'Docs/UI-02/VERIFICACION_ESTATICA.md'
    )
    $changed = @((git diff --name-only HEAD); (git ls-files --others --exclude-standard)) | Sort-Object -Unique
    foreach ($path in $changed) {
        if ($path -notin $allowed) { throw "Cambio fuera del alcance: $path" }
    }
    foreach ($path in $allowed) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Falta archivo: $path" }
    }
    foreach ($path in $allowed[0..5]) {
        if ($path -notin $changed) { throw "No se detecto la integracion de: $path" }
    }
    foreach ($path in @('UI/Window/DesignSystemPreviewWindow.xaml','UI/Window/DesignSystemPreviewWindow.xaml.cs')) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Se elimino el preview: $path" }
    }
    foreach ($path in @('App.xaml','UI/Window/StockMasterWindow.xaml','Resources/Styles/Navigation/NavigationStyles.xaml')) {
        [xml]$parsed = Get-Content -LiteralPath $path -Raw -Encoding UTF8
        if (-not $parsed.DocumentElement) { throw "XML invalido: $path" }
    }
    $vm = Get-Content -LiteralPath 'MVVM/ViewModels/Window/StockMasterViewModel.cs' -Raw -Encoding UTF8
    $model = Get-Content -LiteralPath 'Resources/Funcionamiento/NavItem/MenuNavItem.cs' -Raw -Encoding UTF8
    $shell = Get-Content -LiteralPath 'UI/Window/StockMasterWindow.xaml' -Raw -Encoding UTF8
    $app = Get-Content -LiteralPath 'App.xaml' -Raw -Encoding UTF8
    $codeBehind = Get-Content -LiteralPath 'UI/Window/StockMasterWindow.xaml.cs' -Raw -Encoding UTF8
    $ids = @('Home','Products','Suppliers','Inventory','Lots','Movements','Counts','Orders','Returns','Reports','Documents','Settings')
    $registered = @([regex]::Matches($vm, 'new\(ModuleId\.(\w+),') | ForEach-Object { $_.Groups[1].Value })
    if ($registered.Count -ne 12 -or @($registered | Sort-Object -Unique).Count -ne 12) { throw 'Deben existir 12 IDs unicos.' }
    foreach ($id in $ids) {
        if ($id -notin $registered -or $model -notmatch "\b$id\s*=\s*\d+") { throw "ID faltante: $id" }
    }
    foreach ($id in @('Products','Movements','Documents')) {
        if ($vm -notmatch "NavigateTo\(ModuleId\.$id\)") { throw "Falta acceso rapido a $id" }
    }
    if ($vm -match 'MenuItems\s*\[' -or $vm -match 'switch\s*\(TitlePage\)') { throw 'Navegacion dependiente de posicion o titulo.' }
    foreach ($token in @('Identifier="DialogsRoot"','Binding SelectedMenuItem, Mode=TwoWay','Binding ContentPage','Binding TitlePage','Binding CurrentUser.NameUser','Binding ToggleSidebarCommand','NotificationServiceControl.Instance')) {
        if (-not $shell.Contains($token)) { throw "Falta contrato en ventana: $token" }
    }
    if ($codeBehind -match 'new\s+DesignSystemPreviewWindow') { throw 'El preview sigue abriendose automaticamente.' }
    if ($app -notmatch 'Resources/Styles/Navigation/NavigationStyles.xaml') { throw 'Diccionario de navegacion sin registrar.' }
    $keys = @{}
    foreach ($file in Get-ChildItem -LiteralPath 'Resources/Styles' -Recurse -Filter '*.xaml') {
        $source = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8
        foreach ($m in [regex]::Matches($source, 'x:Key="(SM\.[^"]+)"')) { $keys[$m.Groups[1].Value] = $true }
    }
    $nav = Get-Content -LiteralPath 'Resources/Styles/Navigation/NavigationStyles.xaml' -Raw -Encoding UTF8
    foreach ($m in [regex]::Matches(($shell + $nav), '\{(?:StaticResource|DynamicResource)\s+(SM\.[^}\s]+)\}')) {
        if (-not $keys.ContainsKey($m.Groups[1].Value)) { throw "Recurso faltante: $($m.Groups[1].Value)" }
    }
    git diff --check HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Git diff --check encontro problemas.' }
    Write-Host 'OK: alcance, rama, base, XML, recursos, 12 IDs y contratos basicos.' -ForegroundColor Green
    Write-Host 'Pendiente: compilacion WPF y pruebas manuales de Windows.'
} finally { Pop-Location }
