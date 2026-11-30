# Ejecutar desde la raíz del repositorio antes del commit de UI-05.
$ErrorActionPreference = 'Stop'
$base = '40270be420414f9de86b4c752f0680c77310e3b3'
$branch = (git branch --show-current).Trim()
if ($LASTEXITCODE -ne 0 -or $branch -ne 'feature/ui-redesign') { throw 'Rama incorrecta.' }
$head = (git rev-parse HEAD).Trim()
if ($LASTEXITCODE -ne 0 -or $head -ne $base) { throw 'HEAD no coincide con la base de UI-05. Revisar antes de integrar.' }
$allowed = @(
    'UI/Forms/Category/CategoryFormView.xaml'
    'UI/Forms/Product/ProductFormView.xaml'
    'UI/Panels/Products/CategorysManagementControl.xaml'
    'UI/Views/ProductosView.xaml'
    'UI/Views/ProductosView.xaml.cs'
    'UI/Views/SuppliersView.xaml'
    'UI/Views/SuppliersView.xaml.cs'
    'Docs/UI-05/INTEGRACION.md'
    'Docs/UI-05/PRUEBAS.md'
    'Docs/UI-05/VERIFICACION_ESTATICA.md'
    'Docs/UI-05/Verify-UI05.ps1'
)
$tracked = @(git diff --name-only HEAD)
if ($LASTEXITCODE -ne 0) { throw 'No se pudo consultar git diff.' }
$untracked = @(git ls-files --others --exclude-standard)
if ($LASTEXITCODE -ne 0) { throw 'No se pudo consultar archivos nuevos.' }
$changed = @($tracked + $untracked | Sort-Object -Unique)
$unexpected = @($changed | Where-Object { $_ -notin $allowed })
if ($unexpected.Count -gt 0) { throw ('Archivos inesperados: ' + ($unexpected -join ', ')) }
foreach ($file in $allowed) { if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Falta: $file" } }
foreach ($file in ($allowed | Where-Object { $_ -like '*.xaml' })) {
    [xml]$xml = Get-Content -LiteralPath $file -Raw -Encoding UTF8
    if (!$xml.DocumentElement) { throw "XML invalido: $file" }
    $manager = New-Object System.Xml.XmlNamespaceManager($xml.NameTable)
    $manager.AddNamespace('x','http://schemas.microsoft.com/winfx/2006/xaml')
    $names = @($xml.SelectNodes('//*[@x:Name]', $manager) | ForEach-Object { $_.GetAttribute('Name','http://schemas.microsoft.com/winfx/2006/xaml') })
    if (@($names | Group-Object | Where-Object Count -gt 1).Count -gt 0) { throw "Nombre duplicado: $file" }
}
$content = Get-Content -LiteralPath 'UI/Views/ProductosView.xaml' -Raw -Encoding UTF8
foreach ($token in @('SearchProduct','ProductSearch_KeyDown','ProductSearch_Click','SelectedCategory','SelectedTypeSale','ProductAddCommand','CategoryManagementCommand','ProductsViewItems','EditProductCommand','RemoveProductCommand','ProductsGrid','IsBusy','ProductName','CategoryName','BarCode','SalePrice','IdCategoria','NombreCategoria','SaleType')) { if (!$content.Contains($token)) { throw "Contrato ausente: $token" } }
$content = Get-Content -LiteralPath 'UI/Views/SuppliersView.xaml' -Raw -Encoding UTF8
foreach ($token in @('Search','Suppliers','SelectedSupplier','SupplierName','ContactName','Phone','Notes','Active','NewSupplierCommand','RefreshCommand','SaveCommand','AvailableProducts','SelectedAvailableProduct','LinkedProducts','SelectedLinkedProduct','LinkCommand','UnlinkCommand','Status','CatalogLayout_SizeChanged')) { if (!$content.Contains($token)) { throw "Contrato ausente: $token" } }
$content = Get-Content -LiteralPath 'UI/Forms/Product/ProductFormView.xaml' -Raw -Encoding UTF8
foreach ($token in @('Title','IsEnable','IsSearchProduct','ProductName','BarCode','Categories','IdCategory','SaleType','PurchasePrice','SalePrice','CloseFormCommand','DeleteProductFormCommand','ButtonContent','IsLoading','ActionFormCommand','Producto Encontrado','CloseDialogCommand')) { if (!$content.Contains($token)) { throw "Contrato ausente: $token" } }
$content = Get-Content -LiteralPath 'UI/Forms/Category/CategoryFormView.xaml' -Raw -Encoding UTF8
foreach ($token in @('Title','IsEnable','Name','CloseFormCommand','GoManagementCategory','ContentedButton','IsBusy','FormCategoryActionCommand','CategoryAction')) { if (!$content.Contains($token)) { throw "Contrato ausente: $token" } }
$content = Get-Content -LiteralPath 'UI/Panels/Products/CategorysManagementControl.xaml' -Raw -Encoding UTF8
foreach ($token in @('IsEnable','IsBusy','Categories','NombreCategoria','TotalProductos','FormCategoryActionCommand','FormCategoryAction','EditCategoryActionCommand','DeleteCategoryActionCommand','CloseDialogCommand')) { if (!$content.Contains($token)) { throw "Contrato ausente: $token" } }
git diff --check HEAD
if ($LASTEXITCODE -ne 0) { throw 'git diff --check detecto problemas.' }
Write-Host 'UI-05: comprobaciones estaticas correctas. Pendiente compilacion y pruebas en Windows.'
