param(
    [switch]$Stop
)

$ErrorActionPreference = "Stop"

if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    Write-Error "Docker nu este instalat sau nu se află în PATH. Instalează Docker Desktop și încearcă din nou."
    exit 1
}

Push-Location $PSScriptRoot
try {
    if ($Stop) {
        Write-Host "Oprire containere CheckCantina..." -ForegroundColor Yellow
        docker compose down
        Write-Host "Containerele au fost oprite." -ForegroundColor Green
        exit 0
    }

    Write-Host "Construire și pornire containere CheckCantina (PostgreSQL + ASP.NET Core MVC)..." -ForegroundColor Cyan
    docker compose up --build -d

    if ($LASTEXITCODE -ne 0) {
        Write-Error "Pornirea containerelor a eșuat."
        exit $LASTEXITCODE
    }

    Write-Host ""
    Write-Host "CheckCantina rulează cu succes!" -ForegroundColor Green
    Write-Host "  URL aplicație: http://localhost:8080" -ForegroundColor White
    Write-Host "  Oprire rapidă: .\start.ps1 -Stop  (sau: docker compose down)" -ForegroundColor Gray
    Write-Host "  Log-uri live:  docker compose logs -f web" -ForegroundColor Gray
}
finally {
    Pop-Location
}
