# Kurulum dosyasını üretir: önce uygulamayı .NET ile birlikte yayınlar, sonra Inno Setup betiğini derler.
# Çıktı: artifacts\kurulum\BankaYonetim-Kurulum-1.0.0.exe (artifacts klasörü repoya girmez).
# Gerekenler: .NET 10 SDK, DevExpress 26.1 yerel NuGet kaynağı, Inno Setup 6.
$ErrorActionPreference = 'Stop'
$kok = Split-Path $PSScriptRoot
$yayin = Join-Path $kok 'artifacts\yayin'

$iscc = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 bulunamadı.' }

# Eski yayından kalan dosyalar kuruluma karışmasın.
if (Test-Path $yayin) { Remove-Item $yayin -Recurse -Force }

# self-contained: hedef bilgisayarda .NET kurulu olmasa da çalışır.
dotnet publish (Join-Path $kok 'src\BankaYonetim.UI') -c Release -r win-x64 --self-contained true `
    -p:DebugType=none -p:SatelliteResourceLanguages=tr -o $yayin --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Yayınlama başarısız.' }

& $iscc /Qp (Join-Path $PSScriptRoot 'BankaYonetim.iss')
if ($LASTEXITCODE -ne 0) { throw 'Kurulum dosyası derlenemedi.' }
Get-ChildItem (Join-Path $kok 'artifacts\kurulum\*.exe') | Select-Object FullName, @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB) } }
