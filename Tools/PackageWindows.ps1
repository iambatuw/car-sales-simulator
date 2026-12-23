# Run after a successful StandaloneWindows64 build to Builds/Windows/Kiyi.exe.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$player = Join-Path $project 'Builds/Windows'
$archive = Join-Path $project 'Builds/Kiyi-Oto-Galeri-Windows.zip'
$items = @('Kiyi.exe','Kiyi_Data','UnityPlayer.dll','UnityCrashHandler64.exe')
foreach ($item in $items) {
    if (!(Test-Path -LiteralPath (Join-Path $player $item))) { throw "Eksik dosya veya klasör $item" }
}
foreach ($file in (Get-ChildItem -LiteralPath $player -File -Filter '*.dll')) {
    if ($file.Name -notin $items) { $items += $file.Name }
}
foreach ($item in @('MonoBleedingEdge','D3D12')) {
    if (Test-Path -LiteralPath (Join-Path $player $item)) { $items += $item }
}
$licenseDir = Join-Path $player 'Lisanslar'
New-Item -ItemType Directory -Force -Path $licenseDir | Out-Null
Copy-Item (Join-Path $project 'Assets/Kiyi/*-OFL.txt') -Destination $licenseDir
$guide = ([IO.File]::ReadAllText((Join-Path $project 'README.md')) -split '(?m)^## Geliştirme',2)[0]
$guide = ($guide -replace '(?m)^!\[.*$','' -replace '\*\*|`','').Trim()
$guide = $guide -replace '\[([^\]]+)\]\(docs/gorseller/[^)]+\)','$1'
[IO.File]::WriteAllText((Join-Path $player 'Baslarken.txt'),$guide,[Text.UTF8Encoding]::new($true))
$items += @('Lisanslar','Baslarken.txt')
& tar.exe -a -cf $archive -C $player @items
if ($LASTEXITCODE) { throw 'Paketleme başarısız' }
$listing = & tar.exe -tf $archive
if ($LASTEXITCODE) { throw 'Arşiv okunamadı' }
foreach ($item in $items) {
    if (!(($listing -contains $item) -or ($listing -contains "$item/"))) { throw "Arşivde eksik $item" }
}
Get-FileHash -Algorithm SHA256 -LiteralPath $archive | Format-List
