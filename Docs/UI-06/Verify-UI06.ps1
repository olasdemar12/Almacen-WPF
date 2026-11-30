param([switch]$Preflight)
$ErrorActionPreference = "Stop"
if ((git rev-parse --is-inside-work-tree) -ne "true") { throw "Ejecuta desde la raiz del repositorio." }
if ((git branch --show-current) -ne "feature/ui-redesign") { throw "Rama incorrecta." }
if (!(Test-Path -LiteralPath "Almacen_Sistema.csproj")) { throw "Ejecuta desde la raiz del repositorio." }
$expected = @{
    "UI/Views/InvetarioView.xaml" = "4eeb947a3fdef581aa26316fa548aef5c36ee971"
    "UI/Views/LotsView.xaml" = "536ca59eba7d169c3572270219516cd91724d609"
    "UI/Views/LotsView.xaml.cs" = "26a085d7e04168c5347ddfc8d63bf0be324c88c4"
    "UI/Panels/Inventory/InventoryInformationControl.xaml" = "5043c22ddab94792106958f339efbaca46af3be3"
    "MVVM/ViewModels/Pages/Inventory/InventoryViewModel.Methods.cs" = "3731faec4c4218214de364692ca929844ea8b83b"
}
$sha256 = @{
    "UI/Views/InvetarioView.xaml" = "BEB6E77ED87D931BBD079571EFB45318D1DBC7DF23AD3E1971891ED343F341D0"
    "UI/Views/LotsView.xaml" = "84C404A154939A121F3437AF03C285B2C9E8E58528A8F55495C29C8481C598E2"
    "UI/Views/LotsView.xaml.cs" = "81750DFB2ABF63F7C263D3E078C1ECC7FFB1B647766F1776876FC0E1AD776882"
    "UI/Panels/Inventory/InventoryInformationControl.xaml" = "28EC75EF4696722393CEFBE34BC9838A2A484E743D1B787DE71DE857CB6DF61C"
    "MVVM/ViewModels/Pages/Inventory/InventoryViewModel.Methods.cs" = "AFEDA83B073163FA155E7FA0C9A947D85489104019130DE4FD3F06780FC15A9E"
}
foreach ($p in $expected.Keys) {
    $actual = git rev-parse "HEAD:$p"
    if ($LASTEXITCODE -ne 0 -or $actual -ne $expected[$p]) { throw "El blob base difiere: $p. Revisar antes de integrar." }
    if ($Preflight) {
        git diff --quiet HEAD -- $p
        if ($LASTEXITCODE -ne 0) { throw "Cambios locales detectados: $p" }
    } else {
        if (!(Test-Path -LiteralPath $p)) { throw "Archivo ausente: $p" }
        if ((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash -ne $sha256[$p]) { throw "El contenido no coincide con el ZIP: $p" }
        if ($p.EndsWith(".xaml")) { [xml]$xml = Get-Content -LiteralPath $p -Raw -Encoding UTF8 }
    }
    Write-Host "OK: $p"
}
if ($Preflight) { Write-Host "Base compatible; se pueden copiar los archivos." }
else { Write-Host "Paquete UI-06 verificado. Falta compilar y probar en Windows." }
git status --short
