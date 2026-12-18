# 0084: A fallen log lies over three tiles, and is taken whole

Status: accepted
Date: 2026-12-18

## Context

The owner's meadow has fallen logs some three tiles long, hollow at an end, with mushrooms and moss on them, and
stumps. Everything in the world is a tile: an object is one kind on one tile, its picture a function of its kind and
its place (decision 0076), and a terrain pixel may read no further than two tiles. The plan first had logs and stumps
stand for ever; the owner's word of 18 December (decision 0086) is that what lies in the grass can be taken away.

## Decision

- **A log is a row of pieces, each a kind of its own**: `log-west`, `log-middle`, `log-east`, and for a short log
  `log-short-west`, `log-short-east`. Each stops feet and lets a shot over (`Blocks`, `Low`), family `wood`.
- **A piece says how far west its log's west end is** (`TileKind.Piece`: 0, 1, 2; −1 for a thing of one tile). So the
  pieces of one log are the run of tiles from its west end whose pieces count 0, 1, 2, with no list kept anywhere.
- **A log is taken whole.** A pick breaks a piece (two strokes of a stone pick, five of a wooden one; a bare hand rings
  off); the stroke that breaks one piece takes every piece of its log (`Digging.TakeTheRest`), each giving two wood
  at its own tile, and what the others had been struck is forgotten. A log is gone for good; another log lying end to
  end with it stays. No log is ever seen cut in half.
- **The art paints the whole log once and cuts it** at the tile lines (`ObjectArt.WholeLog`, `LogPiece`), the end pieces
  keeping what reaches past their tiles, each piece anchored on its own tile, so the pieces meet pixel for pixel. Three
  designs (hollow at the west with mushrooms, hollow at the east with the stub of a bough, whole with moss), two for
  the short log. A piece's design is by the place of its log's west end (`PictureAt`), so all its pieces agree.
- **A west piece of a short log is its own kind**, so that a picture stays a function of the kind and the place: a
  `log-west` could not tell from its place alone whether a middle or a short end lay east of it.
- **A stump has two designs**, one mossy (`ObjectArt.TreeStump`). It is what a felled tree leaves, and is strewn too.

## Consequences

- Five new kinds (68 to 72). Nothing strews them until step 11, as stamps (`Rows`) of two or three letters in a row.
- A stamp is laid whole or not at all (decision 0080), so generation never makes half a log. A half log can come about
  only by a tile set by hand (the console); struck, it goes as far as its pieces count on from its west end.
- Tests: `TakingTests.TheStrokeThatBreaksAPieceTakesTheWholeLog`, `MeadowArtTests.ALogsPiecesMeet`.
