# 0025: Small state is JSON written with Utf8JsonWriter and read field by field

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The guide (§8.9) keeps small state as JSON, and every new field has a default so that an older save still
loads. The build takes no NuGet packages; `System.Text.Json` comes with .NET and is allowed. It can read and
write by reflection over records, or by hand with `Utf8JsonWriter` and `JsonDocument`. Reflection puts each
field's default in an attribute or a constructor away from its reading, says nothing when a field is
missing or of the wrong kind, and depends on what a trimmed build keeps.

## Decision

- Writing is by hand with `Utf8JsonWriter`: one line to a field, in the order the file is read
  (`ThingsJson.cs`, `WorldJson.cs`, `Settings.cs`). Doubles are written in the shortest form that reads back
  to the same bits; a test writes and reads 60,000 numbers, −0 and the smallest among them, to the bit.
- Reading is by hand with `JsonFields` (`Engine.Platform`): `f.Number("clock", 0)`, `f.Whole("tick", 0)`,
  `f.Text`, `f.Flag`, `f.Object`, `f.List`. Each has its default beside its name. A field that is missing
  gives its default and is noted quietly (an older save simply lacks newer fields); one of the wrong kind
  gives its default and is noted as lost; `OnlyKnown` notes fields this game does not know, which are left
  alone. The notes (`JsonNotes`) are how a loader says what it could not read.
- A field a file cannot do without has no default: `f.Required("seed")` gives a whole number or throws
  `InvalidDataException`, so that the file is unreadable and the copy before it is read. Only `world.json`'s
  seed and save number are such fields (decision 0024): any default for them would open another world, or
  refuse every region file.
- Bytes that are not a JSON object are an unreadable file: `JsonFields.Parse` throws
  `InvalidDataException`, which `Storage` takes as such.

## Consequences

- A field added later is a line in a writer and a line, with its default, in a reader. Nothing else.
- What is lost is said: a damaged save opens with what could be read and tells the player; the reasons go to
  the console.
- Trimming a build could not break a save.
