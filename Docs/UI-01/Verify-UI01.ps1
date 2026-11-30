# Ejecutar desde la raíz del repositorio. Solo lee archivos XAML.
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$files = @(
    'App.xaml',
    'Resources/Styles/Theme/Colors.xaml',
    'Resources/Styles/Theme/Brushes.xaml',
    'Resources/Styles/Theme/Dimensions.xaml',
    'Resources/Styles/Theme/Typography.xaml',
    'Resources/Styles/Buttons/ButtonStyles.xaml',
    'Resources/Styles/Inputs/InputStyles.xaml',
    'Resources/Styles/Tables/WorkspaceDataGridStyles.xaml',
    'Resources/Styles/Panels/PanelStyles.xaml',
    'Resources/Styles/Feedback/StatusStyles.xaml',
    'UI/Window/DesignSystemPreviewWindow.xaml'
)
$keys = New-Object 'System.Collections.Generic.HashSet[string]'
$references = New-Object 'System.Collections.Generic.List[string]'
foreach ($f in $files) {
    $p = Join-Path $root $f
    if (-not (Test-Path -LiteralPath $p -PathType Leaf)) { throw "Missing file: $f" }
    $content = [System.IO.File]::ReadAllText($p)
    [xml]$doc = $content
    foreach ($node in $doc.SelectNodes('//*[@*[local-name()="Key"]]')) {
        $k = $node.GetAttribute('Key', 'http://schemas.microsoft.com/winfx/2006/xaml')
        if ($k.StartsWith('SM.') -and -not $keys.Add($k)) { throw "Duplicate key: $k" }
    }
    foreach ($m in [regex]::Matches($content, '\{(?:StaticResource|DynamicResource) (SM\.[^}]+)\}')) {
        $references.Add($m.Groups[1].Value)
    }
    foreach ($node in $doc.SelectNodes('//*[local-name()="ResourceDictionary" and @Source]')) {
        $s = $node.GetAttribute('Source')
        if ($s.StartsWith('pack:')) { continue }
        if ($s.StartsWith('/')) { $target = Join-Path $root ($s.TrimStart('/')) }
        else { $target = Join-Path (Split-Path -Parent $p) $s }
        if (-not (Test-Path -LiteralPath $target -PathType Leaf)) { throw "Missing resource dictionary: $s" }
    }
    Write-Host "XML OK: $f"
}
foreach ($k in $references) { if (-not $keys.Contains($k)) { throw "Missing SM resource: $k" } }
Write-Host "Unique SM resources: $($keys.Count)"
Write-Host 'Static verification OK. Compile and run WPF to verify templates and runtime behavior.'
