#!/usr/bin/env bash
# Envía un comando al editor de Unity abierto mediante ClaudeBridge y espera el resultado.
# Uso: Tools/bridge.sh <comando> [args...]   (timeout con BRIDGE_TIMEOUT, por defecto 300 s)
# Ejemplos: Tools/bridge.sh compile | Tools/bridge.sh tests EditMode | Tools/bridge.sh play 8
#           Tools/bridge.sh exec LastDawn.EditorTools.LevelBuilder.Build
set -u
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DIR="$ROOT/ClaudeBridge"
mkdir -p "$DIR"
ID="$(date +%s%N)"
RES="$DIR/result_$ID.txt"
printf '%s %s\n' "$ID" "$*" > "$DIR/cmd.tmp" && mv "$DIR/cmd.tmp" "$DIR/cmd.txt"
TIMEOUT="${BRIDGE_TIMEOUT:-300}"
for ((i = 0; i < TIMEOUT * 4; i++)); do
  if [ -f "$RES" ]; then
    sleep 0.2
    cat "$RES"
    rm -f "$RES"
    exit 0
  fi
  sleep 0.25
done
echo "TIMEOUT esperando al editor ($TIMEOUT s). ¿Está Unity abierto con este proyecto?"
exit 14
