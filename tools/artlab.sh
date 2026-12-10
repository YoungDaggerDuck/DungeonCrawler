#!/usr/bin/env bash
# Runs the art lab (docs/art/process.md): paints our art, measures it and the owner's references with the
# same measures, scores the one against the other, and writes a report and sheets to build/artlab.
#
#   tools/artlab.sh                      measure and report
#   tools/artlab.sh --pin "what changed" pin this run's scores as the next round (docs/art/scores.json)
#
# It needs no window. To have whole screens of the game measured too, run tools/check.sh first: the tests
# save them, and the lab picks them up.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root"

export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=1

exe=""
case "$(uname -s)" in MINGW* | MSYS* | CYGWIN*) exe=".exe" ;; esac

dotnet build tools/ArtLab/ArtLab.csproj -c Release -v q --nologo
"build/bin/ArtLab/release/ArtLab$exe" "$@"
