#!/usr/bin/env bash
# One script builds and tests (engine guide §11).
#
#   tools/check.sh                build everything, run every test, save a screenshot of the game's window
#                                 and an overview of its world
#   tools/check.sh Png Options    run only the tests whose names contain one of these words
#   tools/check.sh --plain        leave out the GPU tests and the window (what CI does on Windows)
#   tools/check.sh --list         name the tests without running them
#
# On Linux everything that opens a window runs under xvfb-run (1280 x 720) with OpenGL and no sound device,
# so neither CI nor a terminal session needs a screen, a graphics card or a sound card.
# Screenshots go to build/shots. Open them: a test that passes can still look wrong.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root"

export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=1

exe=""
case "$(uname -s)" in MINGW* | MSYS* | CYGWIN*) exe=".exe" ;; esac

# Runs a program that may open a window.
windowed() {
    if [ "$(uname -s)" = Linux ]; then
        SDL_AUDIO_DRIVER=dummy FNA3D_FORCE_DRIVER=OpenGL XDG_RUNTIME_DIR="${XDG_RUNTIME_DIR:-/tmp}" \
            xvfb-run -a -s "-screen 0 1280x720x24" "$@"
    else
        "$@"
    fi
}

tools/build-natives.sh
dotnet build sandbox.slnx -c Release -v q --nologo

everything=true
for arg in "$@"; do everything=false; done
if $everything; then rm -rf build/shots; fi

windowed "build/bin/Tests/release/Tests$exe" "$@"

if $everything; then
    # A fresh world of seed 1, never saved: the shot is the same every time, and the player's own data
    # folder is not touched.
    windowed "build/bin/Game.Client/release/sandbox$exe" --seed 1 --shot build/shots/window.png --frames 3 --calm
    # And the title, as a first start shows it, with a data folder of its own that the title only reads.
    rm -rf build/tmp/title-shot
    windowed "build/bin/Game.Client/release/sandbox$exe" --data build/tmp/title-shot --shot build/shots/title.png --frames 3 --calm
    rm -rf build/tmp/title-shot
    "build/bin/Game.Client/release/sandbox$exe" --overview build/shots/overview.png
    echo "check: saved build/shots/window.png, build/shots/title.png and build/shots/overview.png"
    echo "check: the art lab's report and sheets are in build/artlab (docs/art/process.md)"
fi
