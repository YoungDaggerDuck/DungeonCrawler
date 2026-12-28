# The relief lab

A small room to try walls and light in, by the art pixel, outside the game (28 December 2026). Every pixel of a wall gets how high it is, which way it faces and what it is made of; light comes after. `relief.c` has the shapes (`gcc -O3 -march=native -ffast-math -shared -fPIC -o librelief.so relief.c -lm`), `relief.py` the look the owner chose
("I like first try the most still"), `things.py` what stands in it, `real3.py` a true 3D light for comparison, `both.py` the chosen look over true 3D shadows, `day.py` the same by day, `five.py` the five rocks.

It is kept as it was used: `RELIEF/` in it stood for a scratch folder with bare floors painted by the game (stages of one letter each, `StageShots.StagesInLayers`). The game's own code is what counts now (`src/Game.Client/Art/Terrain/TerrainPainter.Mass.cs`, `src/Game.Client/Rendering/Lamplight.cs`).
