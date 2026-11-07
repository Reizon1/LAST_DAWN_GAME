#!/usr/bin/env bash
# Espera a que el editor esté en Play Mode y el juego haya avanzado (máx. 60 s).
cd "$(dirname "$0")/.."
for i in $(seq 1 120); do
  out="$(BRIDGE_TIMEOUT=5 Tools/bridge.sh exec LastDawn.EditorTools.Probe.State 2>/dev/null)"
  if echo "$out" | grep -q "playing=True" && ! echo "$out" | grep -q "t=0,00\|t=0.00"; then echo "PLAYING"; exit 0; fi
  sleep 0.5
done
echo "TIMEOUT esperando Play Mode"; exit 14
