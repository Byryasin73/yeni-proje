# Bannerlord Server path'ini bulma scripti
Write-Host "Bannerlord Server path'ini arıyorum..." -ForegroundColor Yellow

$searchPaths = @(
    "$env:ProgramFiles\Steam\steamapps\common",
    "$env:ProgramFiles(x86)\Steam\steamapps\common",
    "$env:USERPROFILE\SteamLibrary\steamapps\common",
    "C:\SteamLibrary\steamapps\common",
    "D:\SteamLibrary\steamapps\common",
    "E:\SteamLibrary\steamapps\common"
)

$foundPath = $null

foreach ($basePath in $searchPaths) {
    if (Test-Path $basePath) {
        $serverPath = Get-ChildItem -Path $basePath -Directory -Filter "*Mount*Blade*Dedicated*Server*" -ErrorAction SilentlyContinue | 
                     Select-Object -First 1 -ExpandProperty FullName
        
        if ($serverPath -and (Test-Path "$serverPath\bin\Win64_Shipping_Server\TaleWorlds.MountAndBlade.dll")) {
            $foundPath = $serverPath
            Write-Host "`nBannerlord Server bulundu: $foundPath" -ForegroundColor Green
            Write-Host "`nPath'i ayarlamak için şu komutu çalıştırın:" -ForegroundColor Cyan
            Write-Host "`$env:BLSERVER = `"$foundPath`"" -ForegroundColor White
            Write-Host "`nVeya proje dosyasındaki path'i bu değerle güncelleyin." -ForegroundColor Cyan
            break
        }
    }
}

if (-not $foundPath) {
    Write-Host "`nBannerlord Server bulunamadı!" -ForegroundColor Red
    Write-Host "Lütfen Bannerlord Server'ın kurulu olduğu path'i manuel olarak ayarlayın." -ForegroundColor Yellow
    Write-Host "`nÖrnek path: C:\Program Files\Steam\steamapps\common\Mount & Blade II Dedicated Server" -ForegroundColor Cyan
}
