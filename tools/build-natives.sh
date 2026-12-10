#!/usr/bin/env bash
# Builds the native libraries that FNA calls, from source: SDL3 and FNA3D.
#
#   tools/build-natives.sh
#
# The result is build/natives/<os>-<arch>/ holding exactly the files that are shipped beside the game
# (libSDL3.so.0 and libFNA3D.so.0 on Linux, SDL3.dll and FNA3D.dll on Windows), and a licenses/ folder with
# the licences of what was built. The game's and the tests' projects copy the libraries into their output.
#
# FNA3D's source is FNA's own submodule, so it follows FNA's release tag. SDL3 is not part of FNA: it is
# fetched here at the release named below and checked against its commit, so a moved tag is caught.
# FAudio, Theorafile and dav1dfile are not built, because nothing in the game calls them
# (docs/decisions/0002-native-libraries.md).
#
# The script is skipped when its stamp says the result is already up to date. CI caches the result by the
# same stamp. On Windows it runs in Git Bash, with Visual Studio's compiler found by CMake.
set -euo pipefail

SDL_TAG="release-3.4.22"
SDL_COMMIT="4efb4a0d95e8187a77f2574d197e6843e483c5bf"

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

case "$(uname -s)" in
    Linux*) os=linux ;;
    Darwin*) os=osx ;;
    MINGW* | MSYS* | CYGWIN*) os=win ;;
    *) echo "build-natives: unknown system $(uname -s)" >&2; exit 1 ;;
esac
case "$(uname -m)" in
    x86_64 | amd64) arch=x64 ;;
    aarch64 | arm64) arch=arm64 ;;
    *) echo "build-natives: unknown processor $(uname -m)" >&2; exit 1 ;;
esac

# CMake on Windows is a native program: give it D:/... and not /d/...
if [ "$os" = win ]; then root="$(cygpath -m "$root")"; fi

rid="$os-$arch"
work="$root/build/natives"
out="$work/$rid"
prefix="$work/prefix-$rid"
sdl="$work/src/SDL"
fna3d="$root/lib/FNA/lib/FNA3D"

if [ ! -f "$fna3d/CMakeLists.txt" ]; then
    echo "build-natives: lib/FNA is not checked out. Run: git submodule update --init --recursive" >&2
    exit 1
fi

fna_commit="$(git -C "$root/lib/FNA" rev-parse HEAD)"
script_hash="$(git hash-object "${BASH_SOURCE[0]}")"
stamp="fna=$fna_commit sdl=$SDL_COMMIT script=$script_hash"

if [ "${1:-}" = "--stamp" ]; then echo "$stamp"; exit 0; fi

if [ -f "$out/.stamp" ] && [ "$(cat "$out/.stamp")" = "$stamp" ]; then
    echo "build-natives: $rid is up to date"
    exit 0
fi

jobs="$(getconf _NPROCESSORS_ONLN 2>/dev/null || echo 4)"

echo "build-natives: fetching SDL $SDL_TAG"
if [ ! -d "$sdl/.git" ] || [ "$(git -C "$sdl" rev-parse HEAD)" != "$SDL_COMMIT" ]; then
    rm -rf "$sdl"
    git clone --quiet --depth 1 --branch "$SDL_TAG" -c advice.detachedHead=false https://github.com/libsdl-org/SDL "$sdl"
fi
if [ "$(git -C "$sdl" rev-parse HEAD)" != "$SDL_COMMIT" ]; then
    echo "build-natives: SDL $SDL_TAG is not at $SDL_COMMIT. The tag has moved: look before trusting it." >&2
    exit 1
fi

rm -rf "$prefix" "$out" "$work/obj-$rid"

# Runs a step with its output kept in a log, and shows the end of the log only if the step fails.
quietly() {
    local log="$1"
    shift
    if ! "$@" > "$log" 2>&1; then
        tail -n 60 "$log" >&2
        echo "build-natives: failed. The whole log is $log" >&2
        exit 1
    fi
}

echo "build-natives: building SDL3"
quietly "$work/sdl-configure-$rid.log" cmake -S "$sdl" -B "$work/obj-$rid/SDL" \
    -DCMAKE_BUILD_TYPE=Release \
    -DCMAKE_INSTALL_PREFIX="$prefix" -DCMAKE_INSTALL_LIBDIR=lib \
    -DSDL_SHARED=ON -DSDL_STATIC=OFF \
    -DSDL_TEST_LIBRARY=OFF -DSDL_TESTS=OFF -DSDL_EXAMPLES=OFF
quietly "$work/sdl-build-$rid.log" cmake --build "$work/obj-$rid/SDL" --config Release --parallel "$jobs"
quietly "$work/sdl-install-$rid.log" cmake --install "$work/obj-$rid/SDL" --config Release

echo "build-natives: building FNA3D"
quietly "$work/fna3d-configure-$rid.log" cmake -S "$fna3d" -B "$work/obj-$rid/FNA3D" \
    -DCMAKE_BUILD_TYPE=Release \
    -DCMAKE_PREFIX_PATH="$prefix" \
    -DCMAKE_INSTALL_PREFIX="$prefix" -DCMAKE_INSTALL_LIBDIR=lib \
    -DBUILD_SDL3=ON \
    -DCMAKE_INSTALL_RPATH='$ORIGIN' -DCMAKE_BUILD_WITH_INSTALL_RPATH=ON
quietly "$work/fna3d-build-$rid.log" cmake --build "$work/obj-$rid/FNA3D" --config Release --parallel "$jobs"
quietly "$work/fna3d-install-$rid.log" cmake --install "$work/obj-$rid/FNA3D" --config Release

mkdir -p "$out"
case "$os" in
    linux) cp -L "$prefix/lib/libSDL3.so.0" "$prefix/lib/libFNA3D.so.0" "$out/" ;;
    osx) cp -L "$prefix/lib/libSDL3.0.dylib" "$prefix/lib/libFNA3D.0.dylib" "$out/" ;;
    win) cp "$prefix/bin/SDL3.dll" "$prefix/bin/FNA3D.dll" "$out/" ;;
esac

# The licences of what was built travel with it, so that a package can carry them (tools/package.sh).
mkdir -p "$out/licenses"
cp "$sdl/LICENSE.txt" "$out/licenses/SDL3.txt"
cp "$fna3d/LICENSE" "$out/licenses/FNA3D.txt"
cp "$fna3d/MojoShader/LICENSE.txt" "$out/licenses/MojoShader.txt"

echo "$stamp" > "$out/.stamp"

echo "build-natives: done"
ls -l "$out"
