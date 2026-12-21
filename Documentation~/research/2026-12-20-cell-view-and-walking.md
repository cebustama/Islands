# The cell view of 305 m and walking: research before step 5 (PL-14)

Date: 2026-12-20 (night). Status: research and a prototype in the probe (5a, measured at the end); nothing built in the package. Design: `planning/active/Hydrology_Module_Design.md` §5c, step 5.
Earlier notes this one stands on: `2026-12-16-closer-than-20-km.md` (units, ground tiles), `2026-12-17-detail-at-walking-scale.md` (other games, the function `cell(x, y)`).

Marks: ✓ read in the source · ~ from a search summary, not read · ✎ ours (read in our code, estimated or chosen here).

## 1. The question

Steps 1 to 4 made every pixel of the 4.9 and 1.2 km pictures a cell: a ground, a depth of water, a thing. Step 5 asks for the last rung,
cells of 1.19 m (2 units) in a zone of 256 × 256 (305 m), and for walking over them. Three things had to be answered first:
what stops being exact at that size, how the map is kept while one walks, and what «walking» is in a lab that has no gameplay.

## 2. What is exact at 305 m and what is not (✎, read in the code; to be measured in 5a)

- A `float` holds every multiple of 2 units up to x = 16 (the planet goes from −16 to 16). So **the corner of a cell of 2 units is exact**
  anywhere; its middle (an odd unit) is not beyond x = 8, and the middle of a pixel of 1 unit never is.
- Already in whole units or `double`: the ground (`CloseRead`, `GroundReadJob`, `GroundDetailJob`), the types (`CellJob`, `originX`/`originY`),
  the inside of rivers and streams (`RiverBed`, `Streams`), the candidates of the things (`CoverPoints`), the drain of the gullies, the
  distance to water (in pixels), the sun and the fog top per row.
- Still read from the `float` corner plus `(i + 0.5) × step`:
  - Fields of the 39 km grid (`NearClimate`, `BigSoil`, the fog, `ReadPlanet`). Half a unit on a cell of 39 km moves the value by about
    1 part in 100,000; and the rounded place depends only on the place in the world, not on the window. Expected harmless.
  - What is still stamped with a brush around the cells (`WideCover`): rivers of the planet under the threshold of the stretches, the
    wide water of the mouths, old courses of the meanders, lakes. A `float` near x = 16 can put a point half a cell off. **Not known
    whether it shows**; the rule «measure, do not suppose» applies.

## 3. What exists

- ~ Cataclysm DDA: the map around the player (132 × 132 tiles) is a grid of 11 × 11 submaps of 12 × 12; when the player crosses the
  edge of a submap the grid shifts by one and only the new row is loaded (developer docs and a comment of `map.h`, through search).
- ~ Veloren: chunks of 32 × 32 columns, made when they come within view distance of a player; the coarse world is kept, the chunk is
  a function of it (devblogs, through search; the code read on 2026-12-17 for other matters).
- ✓/~ Cell sizes of walking views (note of 2026-12-16): Dwarf Fortress about 2 m, Factorio 1 m, Cataclysm «roughly» 1 m.
- ~ Speed on foot by slope, Tobler's hiking function: W = 6 · exp(−3.5 · |S + 0.05|) km/h, S = rise over run; 5 km/h on the flat,
  6 km/h at most, going down some 2.9°; × 0.6 off a path (Wikipedia and arXiv 2303.16065, through search). On a cell of 1.19 m:
  0.86 s on a path, 1.43 s off it (✎, the division).
- Not found: numbers for speed by ground cover (Soule & Goldman 1972 was not opened; de Gruchy et al. 2017 says the older
  coefficients are too large). Any factor per ground would be ours.

Take: tiles fixed to the world, kept and reused; a step that only moves a window; a new tile only when the window reaches it.

## 4. Ways compared

| Way | Work per new place | Work per step on foot | Exactness | Against |
| --- | --- | --- | --- | --- |
| A. One more picture: 512 pixels of 1 unit (0.6 m) | 768² points with the margin of 76 m: 1.8 × a 1.2 km picture | the whole picture again (70–200 ms measured at 1.2 km) | middles of the pixels never exact | a pixel is not a cell; the most costly |
| B. A zone of 256 cells of 2 units, made again around the walker | 384² points: 0.44 × a 1.2 km picture | none inside the zone, a whole zone at its edge | corners exact | a pause at every edge; the same cells computed again on the way back |
| **C. Tiles of 256 × 256 cells fixed to the world, kept (proposed)** | the same 384² points, once per tile | a window of 64 × 64 or 32 × 32 signs copied from the tiles: no rule runs | corners exact; a tile is `CellTypes` at its corner, and that function already gives the same cells in any window | one more cache with its key |

Why C: it is what `groundTiles` already does one level up, the cost of walking does not depend on the rules, and each new rule added
later (step 6) costs nothing per step. B is C without the cache.

## 5. Cost of C (✎ estimates from what was measured at 1.2 km; to be measured in 5a)

- Parallel: the same jobs as a close picture (`GroundReadJob`, `RiverBedJob`, `DistanceJob`, `CoverPointsJob`, `CellJob`), by rows, Burst.
- Kept: per tile, 65,536 cells × (type 1 + thing 1 + depth 4 + colour 4 bytes) ≈ 0.65 MB; 9 tiles ≈ 6 MB. Key: that of the ground
  plus the controls of the cells (*Cover*, *Aspect*, *Waterlogging*, *Fog*) and the tile's number. The least recently used goes.
- Main thread: cutting the window (4,096 cells) and painting its signs (512² pixels).
- A zone of 305 m almost always lies inside one ground tile of 9.8 km (15–30 ms when new).
- Expected for a new tile of cells: 15–40 ms on the PC, 30–80 ms on the S22 (0.44 of a 1.2 km picture, wide margin on purpose).
  A step on foot: under 2 ms. If a new tile is felt as a jerk, it is made when the walker is still some cells away from it.

## 6. What «walking» is here (proposal)

A marker on one cell; arrows, or a tap beside it, move it one cell; the window follows; the box of *Tap: reads* says what is under it.
Nothing blocks the way and nothing is collected: gameplay belongs to `mundo-islas`. Optional, as observability: the seconds each step
would take by Tobler's formula with the slope the cell already knows.

## 7. Steps proposed

- **5a, prototype in the probe only:** a zone of 256 cells of 2 units; C# against Burst, the window moved, agreement with the 1.2 km
  picture over the same ground, and the cost by parts. Decides by numbers whether any `float` reader must change.
- **5b:** *Open 305 m* in NoiseLab: the zone as one more picture, of 256 cells. Editor and S22. (Changed after 5a: the tiles moved to 5c.
  A zone centred on the view lies over four tiles fixed to the world, so with tiles the first picture would cost four zones; as a
  picture it costs one, 23–38 ms, less than half of what the 1.2 km picture takes at every move today.)
- **5c:** walking: the tiles of cells kept, marker, window of one sign per cell, steps, reading. Battery, editor and S22, with the time of a step.
- **5d, optional:** seconds on foot by slope; a fourth level of small things (2.4 m).

## 8. Limits known before building

- The relief of *Ground* stops at waves of eight cells (9.5 m): under that the ground is smooth.
- The smallest things sit on a lattice of 4.8 m: one candidate every four cells. A tree is one point with a size; which cells its
  crown covers is already painted, which cells its trunk blocks is not decided (gameplay).
- No blocking, no paths, no villages.

## Access log

| Source | How it was read |
| --- | --- |
| Our code (`NoiseLab.Ground.cs`, `Zoom.cs`, `Cells.cs`, `Read.cs`; signatures of `RiverBed`, `Streams`, `Rivers`, `Mouths`, `Meanders`) | original, in part: `DrawRivers`, `ReadLakes` and `WidenMouths` not read inside |
| Tobler's hiking function (Wikipedia; arXiv 2303.16065) | search summary only |
| Cataclysm DDA (developer docs «Points, tripoints, and coordinate systems», `map.h`, forum) | search summary only |
| Veloren (devblogs, docs.veloren.net) | search summary only |
| Soule & Goldman 1972; de Gruchy, Caswell & Edwards 2017 | not opened; named by a search summary |

## Measured: 5a, the prototype in the probe (2026-12-20, PC, Burst; no code of the repo changed)

How: the probe's copy of the package got one line (`MakeBigPicture` takes its 512 from a static number) and the probe a job `walk`
(`2026-12-20-cell-view-and-walking/probe-patch.py`, `probe-walk-job.cs.txt`). The job makes the 1.2 km picture and then a zone of
256 × 256 cells of 2 units around the same middle, by the same path (`PlaceClose`, `CloseHeights`, `NearClimate`, `PaintCells`).
Seven windows, with *Cover* 0.5, *Aspect* 0.75, *Waterlogging* 0.5, *Fog* 0.5: `jobs-walk.txt`; the output, `out-walk.txt`;
the pictures side by side (1.2 km above, the zone below), `zone-against-1200m-a.png` and `-b.png`.

| Window | Plain C# against Burst | Moved 64, 64, (−48, 80) and (1, 1) cells | Cells with the type of their 1.2 km pixel | Zone, ms (median of 7) | 1.2 km picture, ms |
| --- | --- | --- | --- | --- | --- |
| coirón `x=-1.871;y=0.949` | 0 of 65,536 | 0 | 100.00 % | 34 (cells 21) | 91 (cells 58) |
| river `x=5.141;y=0.156` | 0 | 0 | 99.38 % | 34 (23) | 92 (61) |
| nalca `x=-4.363;y=-6.605` | 0 | 0 | 98.78 % | 31 (20) | 106 (67) |
| far west `x=-15.566;y=-6.730` | 0 | 0 | 99.44 % | 32 (20) | 88 (54) |
| far east `x=14.621;y=2.879` | 0 | 0 | 99.75 % | 32 (20) | 92 (56) |
| mouth `x=6.124;y=5.809` (all of it deep sea) | 0 | 0 | 100.00 % | 40 (29) | 72 (46) |
| plain `x=5.078;y=0.172` | 0 | 0 | 99.71 % | 39 (28) | 107 (77) |

«0» counts types, things and colours. The type of a 1.2 km pixel is among its four cells in 99.99–100 % of the pixels.

- **Exactness holds** with cells of 2 units, also at x = ±15: the same cells from any window and with or without Burst. No `float`
  reader has to change for the zone to be the same from everywhere.
- **Cost:** the zone takes 0.33–0.55 of the 1.2 km picture (estimated 0.44). The cells alone 20–29 ms: ground and water around
  8–9 ms (21 at the mouth), inside of the rivers 2–8, distances 2–3, types 1–8, candidates of the things 0.2–0.3. The first zone of
  a place, with its ground tile: 42–54 ms (129 in the first job, with the caches of the planet). Plain C#: 390–1,450 ms.
  The rest of the 31–40 ms is the climate and the ground read at the cells, which a tile also needs.
- **The share of cells under a thing changes with the scale** (coirón 13.4 % of the 1.2 km pixels, 3.4 % of the cells; boulders 6.1
  against 2.2). Our reading, not checked: a thing is never painted smaller than one pixel, and a pixel there is four cells.

Seen in the pictures (the agent; Claudio has not looked):
- The zone reads as the middle of the 1.2 km picture: the same river, the same edge of forest, trees as crowns of several cells.
- **New and ugly:** at 2 units the streams show from 0.01 m³/s (`StreamFrom`), and inside one cell of the gullies (610 m) such a
  stream is a ruler line: one runs straight up the whole nalca zone, another crosses the far west one diagonally.

Not measured: the S22; a window with a lake shore, a wide mouth or an old course inside the 305 m (what the brush still paints was
in none of the seven zones, so «half a cell off» is still open for those); the walking window itself.

## Built: 5b, the zone of 305 m as a picture (2026-12-20, late; waits for Claudio's test)

- `WalkScale` = 2⁻¹² of a view and `WalkN` = 256 (`NoiseLab.Ground.cs`); `MakeBigPicture` takes 256 for that scale and shows its cells as
  sharp squares; the scale is first in `Scales`, with its button *Open 305 m* (`NoiseLab.cs`); `ScaleName` writes metres under 1 km
  (`NoiseLab.Zoom.cs`). Signs, reading by taps, recording and batteries work on it with no change of theirs: they read the size of the picture.
- `StreamFrom`: the zone keeps the 0.1 m³/s of the 1.2 km picture (`NoiseLab.Streams.cs`); the 0.01 that was written for it gave the ruler lines.
- With signs, a square is 8 cells (9.5 m) and is what the cell in its middle is. One sign per cell comes with the walking window (5c).

Measured (PC, probe, with the code of the repo copied into it):
- **The pictures of before, the same bits:** 35 fingerprints before and after (seven windows × *Ground* at 1.2, 4.9, 20 and 313 km, and
  1.2 km with small signs), identical.
- The seven zones again, by the real scale (`out-walk-5b.txt`): plain C# against Burst 0 of 65,536; the four moves 0; 99.38–100 % of the
  cells with the type of their 1.2 km pixel (the nalca zone went from 98.78 to 99.66 % without the small streams). 23–38 ms a zone, 60–109
  the 1.2 km picture (the machine was quieter than in 5a).
- Suite 415/415 by the bridge, 22:56, with the new code compiled in the host.

Not measured: the S22 (needs a build); Claudio's eyes on it. Battery for both: the first six tests of `battery-step-5.json` (the river at 1.2 km and its
zone, the zone with signs, and the zones of the nalca, the coirón and the plain).

## Built: 5c, walking (2026-12-20, night; waits for Claudio's test)

- `NoiseLab.Walk.cs` (new). Button *Walk: off / on* beside *Signs*, in *Ground* at 305 m.
  - **The walker is the middle of the view:** a step moves the view one cell (2 units). An arrow key, one cell; a tap, walk to that
    cell at 12 steps a second, straight or diagonal; with *Tap: reads*, a tap reads a cell as before.
  - **Tiles of 256 × 256 cells fixed to the world, 9 kept.** A tile is the zone of 305 m made as a picture at the tile's corner
    (`MakeBigPicture`, flat, without signs): types, things, depths, colours, temperature, moisture, heights, and the numbers of
    *Tap: reads* while it is on. About 1.9 MB a tile (5.5 with those numbers). Key: the code of the map without its place, and
    whether reading is on.
  - **The window:** 64 × 64 cells (76 m), each a square of 8 pixels with its colour or its sign; 32 × 32 with large signs. While
    walking the arrays of a picture are the window's, so *Tap: reads*, the summaries and the recording work on it unchanged.
    A sign is the thing over the cell when it says what its ground does not (the rule of the squares, now `ThingSays`).
  - The walker: a figure in its cell, and a white outline over the picture.
- Batteries: a test may carry `"walk": "east,north"` in cells; it turns *Walk* on and keeps a picture per step.
- *Run all tests* has a line `walk:` (`WalkCheck`): the window against the zone made as a picture, and the time of 32 steps.

Why the tile is made by the picture's own path and not by a second one: the cells then cannot differ from the ones the zone
shows, and each rule added later reaches the tiles with no change here. The price: making a tile moves the view there and back.

Measured (PC, probe, five windows; `walk-window-colours-small-large.png`):
- **The window against the zone made as a picture: 0 types and 0 things differ of 4,096 cells**, in the five.
- **A step: median 1.5–1.9 ms, the slowest of 32, 2.1–3.2 ms** (estimated: under 2). A new tile 32–43 ms; the first window lay over
  two tiles in four of the five places, 60–91 ms.
- The 35 fingerprints of the pictures of before, identical again (the rule of the signs was moved into `ThingSays`).
- Suite 415/415 by the bridge, 23:20, compiled in the host.

Not measured: the S22; the steps with a hand (taps, arrows); a walk across the edge of a tile (test 8 of the battery walks 130
cells east from the river: the window meets the next tile at step 87); the recording of a walk.

Limits: a tap walks in a line, through water and trees. The window does not show relief (flat colours). At the seam of the planet
(x = ±16) a tile is made one turn away, with a warning in the console. Turning *Tap: reads* on makes the tiles again.

Battery of the whole step, for the end: `battery-step-5.json`, ten tests (six pictures of the zone, four walks).

## Claudio's battery in the editor (2026-12-20, 23:33)

`step-5`, 10 of 10 ran (`NoiseLab-outputs/2026-12-20/step-5_233306/`, read by the agent: `battery.txt`, `info.txt` and frames).
- The six pictures of the zone: as in the probe. The zone itself 17–30 ms (cells), the 1.2 km picture 81.
- The four walks: 45, 130, 45 and 30 steps, a picture each. The last step 1.7–2.8 ms. Real time between two pictures, with the
  recording: median 22–26 ms.
- **Across the edge of a tile** (test 8): the pictures of steps 86 and 88 show no seam; the step that made the two new tiles took
  87 ms (66 of them the tiles). It is the one jerk of the walk.
- The walker crosses the river in test 7: nothing blocks, as designed.

Seen by the agent in the frames, cosmetic: with signs at 305 m and *Walk* off, a square is 8 cells and the river comes out in
steps; with *Shading* on, the south bank of the river carries a hard black line (the bank's shade, 16 times that of 4.9 km).

Claudio's own verdict on what he saw, and the steps by hand (taps, arrows): not said yet.

## The S22 (2026-12-21, morning)

Build installed 08:49 (*Build And Run*, said by Claudio), app 0.14.5. Read by adb.
- ***Run all tests*** of 08:50: no failure; every Burst check 0 differences; `cells:` 0 of 262,144. The new line `walk:`: a window of
  64 cells from 2 tiles in 86 ms; against the zone made as a picture 0 types and 0 things differ of 4,096; 32 steps east, median
  1.0 ms, the slowest 6.7 ms.
- **Battery `step-5`** of 09:16 (`2026-12-21/step-5_091603`): 10 of 10, ends «done». The zone 21–34 ms (the 1.2 km picture 101).
  Walks of 45, 130, 45 and 30 steps; the last step 0.8–1.3 ms; real time between two pictures with the recording, median 16–17 ms.
  New tiles: 2 in 77–109 ms, 1 in 54 ms; the slowest picture of test 8, 130 ms at step 88 (the edge of a tile).
- **Against the editor's pictures of the same battery** (282 pictures, the caption band left out): test 8 (130 steps, colours) is
  the same to the bit in its 131 pictures; tests 7 and 10 differ by one level of colour at most; the six pictures of the zone
  differ in 1 to 299 pixels by more than 2 levels; **test 9 (nalca) differs in about 40 of 4,096 cells in each picture, all on the
  edge between gravel and forest**. It is the difference between x64 and ARM already written down in
  `2026-12-20-recording-and-batteries.md` (a cell at a threshold falls to one side or the other; cause not known), now seen at 1.2 m.
- Claudio: «instalado, all tests y battery hechos». His verdict on how it looks and the steps by hand (taps, arrows): not said.
