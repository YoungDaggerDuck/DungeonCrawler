# The relief lab

A small room to try walls and light in, by the art pixel, outside the game (28 December 2026). Every pixel of a wall gets how high it is, which way it faces and what it is made of; light comes after. `relief.c` has the shapes (`gcc -O3 -march=native -ffast-math -shared -fPIC -o librelief.so relief.c -lm`), `relief.py` the look the owner chose
("I like first try the most still"), `things.py` what stands in it, `real3.py` a true 3D light for comparison, `both.py` the chosen look over true 3D shadows, `day.py` the same by day, `five.py` the five rocks.

Round two (the evening of 28 December): `foot*.py` how rock stands in the ground, `soft*.py` how deep its grooves are, `ore*.py` ore that is set in hollows (`relief.c`, `lodged`: drawn by hand, a letter to a pixel, each saying which way it faces), `torch/small.py` two smaller torches. **What the owner settled on is `soft6.py`: stone `P` with `SQ`, dirt `D2` with `DIRT` and `DQ`.**

It is kept as it was used: `RELIEF/` in it stood for a scratch folder with bare floors painted by the game (stages of one letter each, `StageShots.StagesInLayers`). The game's own code is what counts now (`src/Game.Client/Art/Terrain/TerrainPainter.Mass.cs`, `src/Game.Client/Rendering/Lamplight.cs`).
