#!/usr/bin/env bash
# Makes the build that players download, for the system this runs on, and starts it once to prove it runs.
#
#   tools/package.sh            a self-contained build: it carries the .NET runtime, so nothing need be installed
#   tools/package.sh --local    a build that needs .NET 10 installed: for trying the script with no network
#
# The result is build/package/sandbox-<os>-<arch>/, and beside it a .tar.gz on Linux and macOS (a zip made by
# CI on Windows). A self-contained build makes the .NET SDK download the .NET runtime itself from nuget.org, and
# its own compiler, which has the game's code ready before anybody plays it (decision 0252);
# nothing else in this repository uses the network (docs/decisions/0005-packages.md).
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root"

export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=1

exe=""
case "$(uname -s)" in
    Linux*) os=linux ;;
    Darwin*) os=osx ;;
    MINGW* | MSYS* | CYGWIN*) os=win; exe=".exe" ;;
    *) echo "package: unknown system $(uname -s)" >&2; exit 1 ;;
esac
case "$(uname -m)" in
    x86_64 | amd64) arch=x64 ;;
    aarch64 | arm64) arch=arm64 ;;
    *) echo "package: unknown processor $(uname -m)" >&2; exit 1 ;;
esac
rid="$os-$arch"
name="sandbox-$rid"
out="build/package/$name"

tools/build-natives.sh
rm -rf "$out" "build/package/$name.tar.gz"

solution_dir="$root/"
if [ "$os" = win ]; then solution_dir="$(cygpath -m "$root")/"; fi

if [ "${1:-}" = "--local" ]; then
    dotnet publish src/Game.Client/Game.Client.csproj -c Release -o "$out" -p:SolutionDir="$solution_dir" -v q --nologo
else
    # nuget.config names no package source, so what the SDK downloads for this names its own: the .NET runtime, and
    # its compiler, which compiles the game before it is shipped and not as it is played (decision 0252).
    dotnet publish src/Game.Client/Game.Client.csproj -c Release -r "$rid" --self-contained true -o "$out" \
        --source https://api.nuget.org/v3/index.json -p:PublishReadyToRun=true -p:SolutionDir="$solution_dir" -v q --nologo
fi

# The licences of everything that is shipped.
mkdir -p "$out/licenses"
cp "build/natives/$rid/licenses/"* "$out/licenses/"
cp lib/FNA/licenses/LICENSE "$out/licenses/FNA.txt"
cp lib/FNA/licenses/lzxdecoder.LICENSE "$out/licenses/FNA-lzxdecoder.txt"
cp lib/FNA/licenses/monoxna.LICENSE "$out/licenses/FNA-monoxna.txt"
cat > "$out/licenses/README.txt" <<'NOTICE'
This game is built on other people's work, used under their licences, which are in this folder:

  FNA, FNA3D, MojoShader    https://github.com/FNA-XNA/FNA
  SDL3                      https://github.com/libsdl-org/SDL
  StbTrueTypeSharp          https://github.com/StbSharp/StbTrueTypeSharp (a C# port of stb_truetype.h; public domain)
  .NET                      https://github.com/dotnet/runtime (MIT)

Each font in the fonts folder has its own licence beside it there.
NOTICE

# Start it once: a package that does not run is not a package. It plays as a player's first start does once
# past the title (--continue), beginning a world and saving it, but in a data folder of its own: never the
# machine's real one.
shot="build/shots/package-$rid.png"
data="build/package/first-start-$rid"
rm -rf "$shot" "$data"
if [ "$os" = linux ]; then
    SDL_AUDIO_DRIVER=dummy FNA3D_FORCE_DRIVER=OpenGL XDG_RUNTIME_DIR="${XDG_RUNTIME_DIR:-/tmp}" \
        xvfb-run -a -s "-screen 0 1280x720x24" "$out/sandbox$exe" --data "$data" --continue --shot "$shot" --frames 3 --calm
else
    "$out/sandbox$exe" --data "$data" --continue --shot "$shot" --frames 3 --calm
fi
if [ ! -f "$shot" ]; then
    echo "package: the packaged game started but saved no screenshot" >&2
    exit 1
fi
if [ ! -f "$data/worlds/world-1/world.json" ] || [ ! -f "$data/settings.json" ] || ! ls "$data"/worlds/world-1/regions/r.*.bin >/dev/null 2>&1; then
    echo "package: the packaged game started but did not save its world in $data" >&2
    exit 1
fi
rm -rf "$data"

if [ "$os" != win ]; then
    tar -czf "build/package/$name.tar.gz" -C build/package "$name"
    echo "package: build/package/$name.tar.gz"
fi
echo "package: $out"
