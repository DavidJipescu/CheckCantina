param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("start", "stop")]
    [string]$Action,

    [switch]$Rebuild,          # Foloseste -Rebuild daca ai modificat codul C# si vrei docker compose up --build
    [switch]$StopDockerDesktop # Inchide complet si aplicatia Docker Desktop la oprire (elibereaza RAM)
)

# ================= CONFIGURARE =================
$Port = 8080              # Pune portul expus in docker-compose.yml (ex: 8080 sau 5000)
$TunnelName = ""          # Lasa gol "" pentru Quick Tunnel (trycloudflare.com)
                          # SAU scrie numele tunelului tau (ex: "checkcantina") daca ai tunel configurat
$DockerDesktopPath = "C:\Program Files\Docker\Docker\Docker Desktop.exe"
# ===============================================

# Ne asiguram ca rulam din folderul proiectului (unde este docker-compose.yml)
Set-Location $PSScriptRoot

function Start-Project {
    Write-Host "=== PORNIRE PROIECT CHECKCANTINA ===" -ForegroundColor Cyan

    # 1. Verificare / Pornire Docker Desktop
    docker info > $null 2>&1
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[1/3] Docker Desktop este inchis. Se porneste..." -ForegroundColor Yellow
        if (Test-Path $DockerDesktopPath) {
            Start-Process $DockerDesktopPath
        } else {
            Write-Host "EROARE: Nu am gasit Docker Desktop la '$DockerDesktopPath'. Porneste-l manual." -ForegroundColor Red
            exit 1
        }

        Write-Host "      Astept ca Docker Engine sa devina activ..." -ForegroundColor Gray
        do {
            Start-Sleep -Seconds 3
            docker info > $null 2>&1
        } while ($LASTEXITCODE -ne 0)
    }
    Write-Host "[1/3] Docker Engine este activ." -ForegroundColor Green

    # 2. Pornire containere Docker Compose
    Write-Host "[2/3] Se pornesc containerele Docker..." -ForegroundColor Yellow
    if ($Rebuild) {
        docker compose up -d --build
    } else {
        docker compose up -d
    }

    if ($LASTEXITCODE -ne 0) {
        Write-Host "EROARE la pornirea containerelor Docker!" -ForegroundColor Red
        exit 1
    }
    Write-Host "[2/3] Containerele ruleaza." -ForegroundColor Green

    # 3. Pornire Cloudflare Tunnel
    Write-Host "[3/3] Se verifica Cloudflare Tunnel..." -ForegroundColor Yellow
    $cfRunning = Get-Process -Name "cloudflared" -ErrorAction SilentlyContinue
    if ($cfRunning) {
        Write-Host "[3/3] Cloudflare Tunnel ruleaza deja." -ForegroundColor Green
    } else {
        if ([string]::IsNullOrWhiteSpace($TunnelName)) {
            # Varianta A: Quick Tunnel (deschide o fereastra separata ca sa vezi link-ul *.trycloudflare.com)
            Start-Process -FilePath "cloudflared" -ArgumentList "tunnel --url http://localhost:$Port"
            Write-Host "[3/3] Quick Tunnel pornit! Copiaza link-ul din fereastra nou deschisa." -ForegroundColor Green
        } else {
            # Varianta B: Tunel cu nume / configurat permanent
            Start-Process -FilePath "cloudflared" -ArgumentList "tunnel run $TunnelName"
            Write-Host "[3/3] Tunelul '$TunnelName' a fost pornit." -ForegroundColor Green
        }
    }

    Write-Host "`nTotul este pornit!" -ForegroundColor Cyan
}

function Stop-Project {
    Write-Host "=== OPRIRE PROIECT CHECKCANTINA ===" -ForegroundColor Cyan

    # 1. Oprire Cloudflare Tunnel
    Write-Host "[1/2] Se opreste Cloudflare Tunnel..." -ForegroundColor Yellow
    $cfRunning = Get-Process -Name "cloudflared" -ErrorAction SilentlyContinue
    if ($cfRunning) {
        Stop-Process -Name "cloudflared" -Force
        Write-Host "[1/2] Cloudflare Tunnel a fost oprit." -ForegroundColor Green
    } else {
        Write-Host "[1/2] Cloudflare Tunnel nu era pornit." -ForegroundColor Gray
    }

    # 2. Oprire containere Docker Compose (fara -v, ca sa pastreze datele din baza de date)
    Write-Host "[2/2] Se opresc containerele Docker..." -ForegroundColor Yellow
    docker compose down
    if ($LASTEXITCODE -eq 0) {
        Write-Host "[2/2] Containerele au fost oprite." -ForegroundColor Green
    }

    # Optional: inchidere completa Docker Desktop
    if ($StopDockerDesktop) {
        Write-Host "Se inchide si Docker Desktop..." -ForegroundColor Yellow
        Stop-Process -Name "Docker Desktop" -Force -ErrorAction SilentlyContinue
        wsl --shutdown
        Write-Host "Docker Desktop si WSL au fost inchise." -ForegroundColor Green
    }

    Write-Host "`nProiectul a fost oprit complet!" -ForegroundColor Cyan
}

if ($Action -eq "start") {
    Start-Project
} elseif ($Action -eq "stop") {
    Stop-Project
}