#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

if ! command -v docker >/dev/null 2>&1; then
    echo "Eroare: Docker nu este instalat sau nu se află în PATH." >&2
    exit 1
fi

if [[ "${1:-}" == "--stop" || "${1:-}" == "stop" ]]; then
    echo "Oprire containere CheckCantina..."
    docker compose down
    echo "Containerele au fost oprite."
    exit 0
fi

echo "Construire și pornire containere CheckCantina (PostgreSQL + ASP.NET Core MVC)..."
docker compose up --build -d

echo ""
echo "CheckCantina rulează cu succes!"
echo "  URL aplicație: http://localhost:8080"
echo "  Oprire rapidă: ./start.sh --stop  (sau: docker compose down)"
echo "  Log-uri live:  docker compose logs -f web"
