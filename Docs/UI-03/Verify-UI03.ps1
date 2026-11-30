# Read-only pre-commit scope and XML verification. Run at repository root.
$ErrorActionPreference = 'Stop'
$base = 'a95ff00c689d4cd46636307bd49de8deba0dcfc2'
$root = git rev-parse --show-toplevel
if ($LASTEXITCODE -ne 0) { throw 'Not a Git repository.' }
Push-Location $root
try {
    $branch = git branch --show-current
    if ($LASTEXITCODE -ne 0 -or $branch -ne 'feature/ui-redesign') { throw 'Unexpected branch.' }
    $head = git rev-parse HEAD
    if ($LASTEXITCODE -ne 0 -or $head -ne $base) { throw 'Unexpected HEAD. Review integration base before proceeding.' }
    $xaml = @('MainWindow.xaml','UI/Dialogs/Login/PasswordRecoveryWindow.xaml','UI/Dialogs/Login/ErrorLoginDialog.xaml')
    $docs = @('Docs/UI-03/INTEGRACION.md','Docs/UI-03/PRUEBAS.md','Docs/UI-03/VERIFICACION_ESTATICA.md','Docs/UI-03/Verify-UI03.ps1')
    $allowed = $xaml + $docs
    $tracked = @(git -c core.quotepath=false diff --name-only $base --)
    if ($LASTEXITCODE -ne 0) { throw 'Cannot read tracked differences.' }
    $untracked = @(git -c core.quotepath=false ls-files --others --exclude-standard)
    if ($LASTEXITCODE -ne 0) { throw 'Cannot read untracked files.' }
    $changed = @($tracked + $untracked | Where-Object { $_ } | Sort-Object -Unique)
    $unexpected = @($changed | Where-Object { $_ -cnotin $allowed })
    if ($unexpected.Count -gt 0) { throw ('Unexpected paths: ' + ($unexpected -join ', ')) }
    foreach ($path in $allowed) {
        if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing file: $path" }
        if ($path -cnotin $changed) { throw "Expected changed file missing from Git status: $path" }
    }
    foreach ($path in $xaml) {
        [xml]$parsed = Get-Content -LiteralPath $path -Raw -Encoding UTF8
        if ($null -eq $parsed.DocumentElement) { throw "Invalid XML: $path" }
        Write-Host "XML OK: $path"
    }
    $login = Get-Content -LiteralPath $xaml[0] -Raw -Encoding UTF8
    foreach ($token in @('Identifier="RootDialog"','x:Name="TxtPassword"','Binding Username,','Binding Passworduser,','Binding AuthenticationCommand','Binding IsBusy','Click="RecoverPassword_Click"','helper:PasswordHelper.Attach="True"')) {
        if (!$login.Contains($token)) { throw "Missing login contract: $token" }
    }
    $recovery = Get-Content -LiteralPath $xaml[1] -Raw -Encoding UTF8
    foreach ($name in @('Username','StatusText','RecoveryFields','QuestionText','Answer','Password','Confirmation')) {
        if (!$recovery.Contains('x:Name="' + $name + '"')) { throw "Missing recovery control: $name" }
    }
    foreach ($token in @('TextChanged="Username_Changed"','Click="Question_Click"','Click="Reset_Click"','IsEnabled="False"','IsCancel="True"')) {
        if (!$recovery.Contains($token)) { throw "Missing recovery contract: $token" }
    }
    $dialog = Get-Content -LiteralPath $xaml[2] -Raw -Encoding UTF8
    foreach ($token in @('Binding Titulo','Binding Mensaje','DialogHost.CloseDialogCommand')) {
        if (!$dialog.Contains($token)) { throw "Missing error dialog contract: $token" }
    }
    git diff --check $base --
    if ($LASTEXITCODE -ne 0) { throw 'Whitespace errors in tracked changes.' }
    Write-Host 'UI-03 static scope verification passed. Build and Windows tests are still required.' -ForegroundColor Green
} finally { Pop-Location }
