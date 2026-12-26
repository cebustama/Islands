# Current State

Status date: 2026-10-31 (Phase W in progress — W.a, W-aux.a, W-aux.b, W-aux.c, W-aux.d closed;
W-aux.e audit closed with no code change; W-aux.f, W-aux.g, W.b and W-aux.h closed;
W.c implemented and committed, governed docs pending; noise range fix A+D merged into
`main`; authoring track X1.a closed)

## What is active now
- The Islands documentation migration was handled as Tier L and is now materially closed for the reviewed snapshot corpus.
- The old documentation tree is kept as a fixed snapshot under `Documentation-snapshot/`.
- The new governed documentation root is `Documentation~/`.
- The promoted subsystem authority surfaces remain the PCG core and the implemented Map Pipeline by Layers slice.

## What is implemented now (confirmed for documentation authority purposes)
- New PCG runtime direction: grid-first, deterministic, adapters-last.
- Map Pipeline by Layers implemented slice: **F0–N6 + Phase M + M-fix.a/c + M2.a + M2.b + Phase L + L→M + L-fix.a (revised) + Phase V (read-only inspection tooling: V.a + V.b) + Phase Q (Q + Q-fix.a, adapter-side) + Phase W.a + W-aux.a + W-aux.b + W-aux.c (blocks 1–3) + W-aux.d + W-aux.f + W-aux.g + W.b (all golden-captured
  where applicable; W-aux.e was a measurement audit with no code change, and W-aux.h was
  read-only instrumentation with no core change)**, plus the authoring
  track **X1.a** and its W-aux.h extension (Editor-only, golden-neutral).
- Layout strategies are an implemented, test-gated support surface under PCG.
- GraphLibrary runtime is a real implemented surface, but it is **not** promoted subsystem authority.
- Noise runtime is real and coherent, but it is currently a governed reference / staged support surface, not a promoted subsystem SSoT.
- Mesh runtime is real and coherent, but it is currently a governed reference / staged support surface, not a promoted subsystem SSoT.
- Surfaces runtime contains real jobs, but the surface layer remains mixed with sample orchestration and is currently governed reference / staged support, not a promoted subsystem SSoT.
- Shader assets and HLSL helpers are active support artifacts, but not a promoted subsystem SSoT.

## What current package development just resolved
- **NoiseLab — didactic noise scene (sample only). DONE 2026-10-31, local commits
  `9afd4a1`, `1cafc65`.** `Samples/0.1.0-preview/NoiseLab/`: six noise types sampled raw on
  the CPU, exact histogram (min/max/p1/p99/mean/SD), water by raw threshold or by
  percentage (quantile), IMGUI controls for portrait and landscape. No runtime code, no
  tests, no goldens; suite 415/415. Tried in the editor by the user (both layouts).
  Detail in `changelog-ssot.md`. **Android build verified 2026-11-01** on the user's
  S22 Ultra (touch, both orientations, histogram as in the editor; package scene builds
  from `Packages/` without copying). **NoiseLab v2 DONE 2026-11-01, commit `b04522a`:**
  Simplex group, drag to explore (drag resolution), nine percentage bands with palettes
  (map + web library), cuts from view or fixed world reference, parameter code `NL1`
  (same code ⇒ same map, editor and S22), Perf tab with export. Measured: 256² sample
  ≈ 25 ms on the S22 (IL2CPP), ≈ 480 ms in the editor (Mono). **NoiseLab v3 DONE
  2026-11-02** (commits `b3baf01`, `1d834c5`, `7375c29` + closing commit): five extra noise
  fields with per-field caches, chained splines (`C + E·PV`) with a curve editor, biomes
  from the `Stage_Biome2D` formulas with an exact Euclidean coast distance, one-direction
  wind with rain shadow, layers and contour lines; `Islands.Samples.asmdef` references
  `Islands.PCG.Runtime`. S22: 7 ms per drag sample at 64² (60 fps), 85 ms at 256². Detail in
  `changelog-ssot.md`. **NoiseLab v4 DONE 2026-11-05** (commits `c6e07fb`, `bc6141b`,
  `0c75bbe` + closing docs): split view 1 / 1×2 / 2×2 (`v=`), overlay layers with opacity
  (`ov=`, contours as a layer), animated clouds over the map (`cu=`, 96², never touch the
  terrain), tooltips on every control, Perf export v2. S22: painting 4 panels 0.4 ms, clouds
  7.5 ms per frame. Detail in `changelog-ssot.md`. **NoiseLab v5 DONE 2026-11-06** (commits
  `0cf2af4`, `1d80144`, `8890317`, `caa852d` + closing docs): wind and coast computed on the
  view plus a margin (no change when dragging: Edge test 0.00 % biomes), noise sampling,
  clouds and climate as Burst jobs (`FloatMode.Strict`; S22: 0 of 327 680 noise values
  differ), Burst toggle and Burst check, scrollable pages. S22: sample on release 13–35 ms
  at 256² with margin, clouds ~2 ms per frame, climate 18.5 ms. Detail in
  `changelog-ssot.md`. **NoiseLab v6 DONE 2026-11-22** (`4de55fc` … `1487c1f` + closing docs):
  wind around the relief, ocean currents on a coarse world grid, continents and World ×16, sea
  temperature with upwelling, and the climate reads the sea (cold coasts cooler and drier). S22:
  Burst check 0 differences, Edge test 0.09 % biomes, climate 33 ms. Detail in
  `changelog-ssot.md`. **NoiseLab v7 DONE 2026-11-23** (`f64eee0` … `15847dc` + closing docs):
  *Planet* (`pl=1`) closes the world east–west on a cylinder of 32 views (2:1), one periodic
  ocean region and *World ×32*, planet warnings and *Polar sea*, a tectonic plates layer (view
  only, Growth by default), *Run all tests* and *Snapshot*. Planet off: same bits as v6. S22:
  Burst check 0 differences, plates built twice 0 cells differ, Run all tests 1.2 s. Detail in
  `changelog-ssot.md`. **NoiseLab v8 DONE 2026-11-28** (`10d4b6c` + closing commit): the island
  rule (Pedlosky et al. 1997) on the planet's ocean, each large landmass and the south wall with its
  own ψ by superposition, so water passes between landmasses and round the planet; *Landmasses*
  colour, exact check in the summary (ū = τ/eps, −3.390 vs −3.391), *Polar sea from*. Planet off:
  same results. S22: Burst check 0 differences, island rule 133 ms. Detail in `changelog-ssot.md`.
  **PL-16 items 1 and 4 DONE 2026-12-06:** rain belts by latitude (*Latitude*, cos 6φ) and aridity
  (*Aridity*, T ≥ 0.25) in the land's moisture; old codes read 0 (same bits); S22 Burst check 0.
  Detail in `changelog-ssot.md`. **PL-14 H1 DONE 2026-12-12** (`3770cbf` + closing commit): rivers fed by
  the rain on a grid fixed to the planet (same cells as `HeightFieldHydrologyOps2D` with uniform rain),
  lakes with a water balance (open or closed), salt flats and basins; S22 checks 0, ~230 ms per new
  planet. Detail in `changelog-ssot.md`. **PL-14 H2a DONE 2026-12-12** (`08bda30`): erosion
  with age on the planet grid (*Age*, *Wander*, *Canyons*, *Rock*, *Layers*), *Relief* and *Worn* pictures;
  Age 0 = same bits; editor and S22 PASS. **H2b DONE 2026-12-13**: *Sediment* (lakes fill, lowlands build
  up, canyons fill); editor and S22 PASS. **H2m DONE 2026-12-13**
  (*Fertile*, *Soft soil*, *Sediment* picture) and **H2c-a DONE 2026-12-13** (*Inland seas*: water with no way to the ocean is a
  lake with a balance; the ones that overflow cut their outlet); editor and S22 PASS. The app opens with the
  test map of the batch (`NoiseLab.TestMap.cs`). **H2c-b, HZa, the Burst pass and the play button DONE 2026-12-14**: *Sea rise* (the
  carved land with the sea up), pictures of 313 and 78 km, most loops in Burst; editor and S22 PASS. **HZb DONE 2026-12-14**: *Gullies*, fine
  erosion in the near pictures, on tiles fixed to the world (editor and S22 PASS). **H4a, H5a, H4b, H5b, H3 and H5d DONE 2026-12-15/16**
  (deltas, waves, arms of the deltas, sand, meanders, river mouths; detail in `changelog-ssot.md`; this paragraph had not been updated for them).
  **Cells, step 1 DONE 2026-12-17** (editor and S22): *Colour: Ground* in the pictures of 4.9 and 1.2 km, twelve types of ground per pixel from slope, distance to water and height over
  the water it drains to (`NoiseLab.Cells*.cs`); *Signs* (the cells as signs of 8 × 8 bits); *View x / View y*; faster brushes with the same bits. Detail in `changelog-ssot.md`.
  **Cells, step 2 DONE 2026-12-17** (editor and S22): the inside of the river in *Ground* (`NoiseLab.RiverBed*.cs`): width and depth from the flow, deeper outside the bends, bars of
  sand, levees, old courses as marsh; for the rivers of the planet and the arms of the deltas. No height changes. Detail in `changelog-ssot.md`.
  **Cells, step 3 DONE 2026-12-18** (editor and S22): the small streams in *Ground* (`NoiseLab.Streams.cs`, kind `Stream` of `RiverBedJob`): thin lines of their own width that bend on
  flat ground and meet, from 1 m³/s at 4.9 km and 0.1 at 1.2 km; in *Signs*, a wave over the ground. The host's app is now NoiseLab 0.14.3 (`com.ClaudioBustamante.NoiseLab`).
  **Cells, step 4 DONE 2026-12-18** (editor and S22): cover and objects (`NoiseLab.Cover.cs`, `NoiseLab.CoverJob.cs`, `CellJob.Thing`): *Cover* (`cv=`) puts eight kinds of things one by one
  over the ground, on three grids fixed to the world, so the zoom adds things and moves none; Cover 0 = same bits; a legend of the signs. App 0.14.4. Rule **Chile first** in `project_instructions.md`.
  **Cells, step 4b DONE 2026-12-20** (editor PASS; S22 not tried): low land gains no moisture where the climate is dry (`WetFrom`, `WetFull` in `CellJob`), so a dry plain is no longer
  forest; cactus from a cool climate and palms in stands (`CoverRule.Kind`). Cover 0 = the 70 reference pictures identical. Detail in `changelog-ssot.md`.
  **Cells, the fields Chile asks for DONE 2026-12-20** (editor and S22): controls *Aspect* (the sun on a slope; puya), *Waterlogging* (a thirteenth type, bog; wet meadows in the
  hollows of high dry land) and *Fog* (a field of the planet: land beside a cold sea; the band of the cloud deck). Each at 0 = the bits of before. App 0.14.5.
  **Reading the map DONE 2026-12-20** (editor and S22): *Tap: reads* shows what the cell under the pointer or a tap is and what its rules read
  (`NoiseLab.Read.cs`; `CellJob.facts` only while it is on); *Signs* also at 20, 78 and 313 km (sea, lakes, rivers, the cover of each biome). Close pictures: same bits.
  **Step 5 DONE 2026-12-21** (editor and S22): the scale of 305 m as 256 × 256 cells of 1.19 m, and *Walk* (`NoiseLab.Walk.cs`): a walker that steps cell by cell over a window of
  64 cells cut from tiles of 256 cells fixed to the world; batteries can walk. Pictures of before: same bits. Editor and S22 differ in about 1 % of the cells of one walk (x64 against ARM, cause not known).
  **Step 5d DONE 2026-12-21** (editor and S22): the ground counts on foot. `NoiseLab.StepRule.cs` decides how one is on a cell (walking, wading,
  swimming, blocked) and the milliseconds of a step; the tiles of cells keep the current of the rivers (`RiverBedJob`, only when a tile asks); a tap looks for the
  quickest way (A* over the window), who swims is carried by the current, the trunk of a large tree and a large boulder block. Button *Current*. Research and what was
  measured: `research/2026-12-21-walking-cost-water-and-current.md`.
  **The door (H0b of `mundo-islas`) DONE 2026-12-21 in the editor (`door:` 0 of 4,096 cells differ; S22 pending):** `NoiseLab.Door.cs` gives another assembly the tiles of cells through `IGroundSource`
  (`Tile(tx, ty)`, `Key`; `GroundCellTile`, `GroundCell`), with `StepRule` for what a step costs. No code moved; the interface lives in `Islands.Samples` until the migration.
  While walking, two lines at the foot of the window say what one stands on.
  **Rock shelters and height seen while walking DONE 2026-12-22** (editor and S22, app 0.14.10): `NoiseLab.Roof.cs`, the layer `roofs` of the tile and the door (slider *Shelters*, `ro=`), and
  `NoiseLab.Height.cs`, five buttons for the picture only (*Lines*, *Tint*, *Levels*, *Shade*, *Text*). Notes: `research/2026-12-21-caves-overhangs-and-roofs.md`, `research/2026-12-22-height-in-signs.md`.
  **Game logs and a first Adventure DONE 2026-12-22 in the editor (app 0.14.17; on the S22 installed, not run):** `NoiseLab.Trace.cs`, `NoiseLab.Adventure.cs`.
  Note: `research/2026-12-22-telemetry-and-adventure.md`.
  **A goal for each adventure and cold one can set DONE 2026-12-23 in the editor (app 0.14.18; on the S22 installed, not run):** `NoiseLab.Goal.cs`, sliders *Goal*, *Cold* and *Warmth*.
  Note: `research/2026-12-23-goal-and-cold.md`.
  **Starts to choose, goals one after another and an interface that hides DONE 2026-12-23 in the editor (app 0.14.20; not run on the S22):** `NoiseLab.Start.cs`, button *Start*. Same note.
  **Rivers that narrow, with rapids, pools and eddies DONE 2026-12-23 in the editor (app 0.14.19; not built for the S22):** `NoiseLab.Narrows.cs`, `NarrowRule`, sliders *Narrows* (`nw=`) and *Rapids* (`rp=`).
  Note: `research/2026-12-23-river-reach.md` §9.
  **Water one can read and Idle DONE 2026-12-23 in the editor (app 0.14.21; not run on the S22):** `NoiseLab.Drift.cs`, `DriftJob`; sliders *Eddy* (`ed=`), *Rocks* (`rk=`), *Flecks*, *Driftwood*, *Idle speed*; button *By turns / Idle*.
  Note: `research/2026-12-23-river-legible.md` §5b.
  **The adventure as a game DONE 2026-12-23 (app 0.14.25; PASS on the S22):** `NoiseLab.Game.cs`; the app opens on its start screen, and the tools are one tap away. What a game sets has to be in `KeepTools` and `GiveToolsBack`.
  **The game, second round DONE 2026-12-23 (app 0.14.26; PASS on the S22):** `NoiseLab.Spanish.cs`, `NoiseLab.GameMap.cs`, `NoiseLab.When.cs`. Any new note that a game can show needs its line in `NotesEs`.
  **The hands of the hunt DONE 2026-12-23 (app 0.14.28; on the S22, played by Claudio; herds are too hard to find):** `NoiseLab.Near.cs`: zoom, cross, reach of the stone and of the noise. The zoom only magnifies the picture; what is drawn over it uses `shownI/shownJ/shownAcross`, and a tap goes through `CellAt`.
  **Things to pick up and throw DONE 2026-12-24 (app 0.14.30; on the S22, played by Claudio):** `NoiseLab.Items.cs` (stones, sticks, dung, the torch that burns out), senses pinned, a turn waited from the cross, the view without signs.
  **Places with a story DONE 2026-12-24 (app 0.14.31; on the S22, played by Claudio):** `NoiseLab.Places.cs` (table `Machines`; a place is laid over the cells, never into the tiles), `NoiseLab.Wood.cs` (driftwood, campfire), `NoiseLab.Slide.cs` (what moves is seen going), `NoiseLab.Bag.cs`. A static array that reads fields of another file of `NoiseLab` has to be made when first asked for: the order in which partial files begin is not fixed.
  **A night by the fire DONE 2026-12-24 (app 0.14.33, played on the S22: «bien», without stutter):** `NoiseLab.Flames.cs` (only the picture; `FiresStep` paints it by turns too), `NoiseLab.Condors.cs` (`condorsFar`: known and not laid on the ground), `Campfire` in `NoiseLab.Wood.cs` (flame by the square of the wood, then embers; `heatSources` holds both and `EmbersAt` tells them apart). Rules and numbers: `research/2026-12-24-a-night-by-the-fire.md`.
  **Five notes of his on 0.14.42 DONE 2026-12-26 (app 0.14.43; played on the S22 the same day, «todo probado y bien»; suite 415 of 415):** `Walkable`, `WalkSouth`, `WalkNorth` and `StartsAt` in `NoiseLab.Start.cs` (one walks from half a view and 96 cells off one end of the world to the same off the other; starts, story places and goals only inside), `PlaceTold` and `InPicture` in `NoiseLab.Places.cs` (a place is told from 4 to 9 cells and only if it is in the picture), `DrawApacheta`, no ash drawn under a fire, and pebbles that darken with the ground. `research/2026-12-26-feedback-0.14.42.md`.
  **What he said of the story DONE 2026-12-26 (app 0.14.42; played on the S22 the same day; suite 415 of 415):** `NoiseLab.Film.cs` (photo and film: `CleanPicture` paints the window twice while one is on, `cleanDraw` leaves the signs out; AVI of JPGs), `FarWay` in `NoiseLab.Far.cs`, items `Edge` and `Ribs` in `NoiseLab.Items.cs` (`Heavy`, `Carries`: `RockInHands` is now any heavy thing), `ByTrail` in `NoiseLab.Thread.cs`, three kinds more at the end of `Machines`. `research/2026-12-26-feedback-0.14.41.md`.
  **Somebody went this way before DONE 2026-12-26 (app 0.14.41, played by Claudio on the S22: liked):** `NoiseLab.Thread.cs` (struct `Thread`: which thread, turn and end, all by draws; `LayTrail` puts `Shoe` and `Cairn` on `goalPath`; `LeanOf` leans the search of `GoalWay` through `leanTo`; the stone with an edge is a flag, not an `Item`). `StoryFinds` gives the note that is told. Whoever makes a far tile moves the view: put it back before using `WalkX`. `research/2026-12-24-story-threads.md`, «Built».
  **Slips going down and things that roll DONE 2026-12-26 (app 0.14.39, played by Claudio on the S22: liked, but for the rock, that he could not lift; mended in 0.14.40, PASS on the S22: `RocksOf`):** `SlipCause` and `CarefulGait` in `NoiseLab.Slope.cs`; `NoiseLab.Roll.cs` (`RollFrom` gives the way, `RollStep` plays it cell by cell, `SoundsAt`, the rock). `research/2026-12-26-slides-and-rolling.md`.
  **A slip, cell by cell DONE 2026-12-26 (app 0.14.38, played by Claudio on the S22: «está genial»):** `SlipDown`, `SlideOne`, `HoldsHere` in `NoiseLab.Slope.cs`; `TumbleStep` in `NoiseLab.Relief.cs` takes a cell once the last one is drawn.
  **Reading a slope DONE 2026-12-26 (app 0.14.37, played by Claudio on the S22: the reading, «muy elegante»; the slip, redone in 0.14.38):** `NoiseLab.Relief.cs` (`SlipsBy`, `Tumbling`, view *Relieve*), `NoiseLab.HomeMap.cs` (layers and zoom of Home), `NoiseLab.Trunks.cs`, `StartKit` in `NoiseLab.Start.cs`. `research/2026-12-26-reading-a-slope.md`.
  **The world, made on Home DONE 2026-12-25 (app 0.14.36, build in his Dropbox; played by Claudio):** `NoiseLab.World.cs` (table `Knobs`: a new knob is a line there; `AskWorld` for any change of the map from Home). `FindStart` tells whether it found; `FindHarsh` is its last resort. `research/2026-12-25-world-on-home.md`.
  **Choose, and then touch DONE 2026-12-24 (app 0.14.35, installed on the S22 on 2026-12-25; not played):** `NoiseLab.Act.cs` (mode `acting`, `Target`, `ActsHere`), weight in `NoiseLab.Bag.cs` (`CarryMost`, `FitsBag`, `Laden`), `NoiseLab.Slope.cs` (slipping), `NoiseLab.Far.cs` (`walkNear` 0: the picture is wider than the window of rules, so `shownI/shownJ` are negative). *Mixta* is the default view.
  **What is at hand DONE 2026-12-24 (app 0.14.34; played by Claudio on the S22, `research/2026-12-24-feedback-0.14.34.md`; its panel of *Interactuar* and the bag without a limit were replaced in 0.14.35):** `NoiseLab.Act.cs` (*Interactuar*, `BurnsHere`, `FireSays`), `ViewMixed` in `NoiseLab.Near.cs`, `StartSlope` in `NoiseLab.Start.cs`; the bag has no limit. Proposals: `research/2026-12-24-araucaria-bag-and-wounds.md`.
  **The story, the hands and the rest DONE 2026-12-24 (app 0.14.32; played by Claudio on the S22 the same day: eight answers, seven «me gusta» and the story «no se nota», `research/2026-12-24-feedback-0.14.32.md`):** `NoiseLab.Story.cs` (the only goal of a game, `GoalStory`; tools and batteries keep the others), `NoiseLab.Rest.cs`, `NoiseLab.Equip.cs` (`panel`: one at a time; `bagOpen` means any of them).
  **Finding the guanaco DONE 2026-12-24 (app 0.14.29; on the S22, played by Claudio):** `NoiseLab.Tracks.cs` (signs, the way a herd came by, water and thirst) and `NoiseLab.Insight.cs` (`SensesOf`, the one sum of what an animal perceives, for the rule and for the picture). More herds, also in forest; a held arrow; a stone up to 20 m with its chance told; a start chosen by hand.
  **The senses, the guanaco and the stone DONE 2026-12-23 (app 0.14.27; PASS on the S22):** `NoiseLab.SenseRule.cs`, `NoiseLab.Animals.cs`, `NoiseLab.Senses.cs`, `NoiseLab.Hunt.cs`. Animals live by the walker's seconds, not by the clock of the world. Any new note a game can show needs its line in `NotesEs` or in `SenseSaid`.
  **Folding sections, stops one can choose and foam under the moon DONE 2026-12-23 (app 0.14.22; panel and stops PASS on the S22); a flake or a sun in place of the bar of temperature (0.14.23); start by a rapid and moon glints (0.14.24, PASS on the S22):** `NoiseLab.Sections.cs`; slider *Moon foam*. Any new slider goes in one of its sections, and any new event that should stop *Idle* goes in `StopsControls`.
  **HZc DONE 2026-12-17**: positions in whole units of 0.6 m beside the `float` offset, ground tiles of 38 m cells fixed to the world,
  pictures of 4.9 and 1.2 km, and *Ground* (`gd=`), fine relief and river banks in the shading; the pictures of before give the same bits
  (editor and S22 PASS). Next on this track: a legend for the signs, a page on the parameters of rivers and streams, then step 4, cover and objects (`planning/active/NEXT_SESSION.md`).
- **Noise range — `PerlinOnSimplex` (A) + fBm amplitude sum (D). RESOLVED 2026-10-31,
  merged into `main` after a user-confirmed visual smoke test.**
  The default terrain noise, `Simplex2D<Perlin>`, peaked at 0.437 because `Perlin`'s
  constants belong to the square lattice; `GetFractalNoise` doubled every fBm (amplitude
  summed after decay). Fix: new `Noise.PerlinOnSimplex` gradient with exact simplex
  constants, used by `MapNoiseBridge2D` for `TerrainNoiseType.Perlin`; fBm divides by
  `1 + p + …`. Measured with `NoiseRangeMeasurementTests`: peak 0.43 → 0.98; default terrain
  field 0.20–0.80 → 0.16–0.84 (SD +14 %); `Simplex` terrain no longer clips (6.5 % → 0).
  Contrast increase accepted, no recalibration: `waterThreshold01` keeps 0.42553192 / 0.412119.
  28 golden values re-anchored (table in `changelog-ssot.md`); full EditMode suite 415/415.
  Tests now run from Claude Code (`.claude/CLAUDE.md`). Visual smoke test on
  `Default_MapPreset` (seeds 8, 243, 110591, res 256): passed, user-confirmed 2026-10-31.

- **W.c — World→local shape mask. Implemented 2026-10-30, docs pending.**
  `ShapeMaskBuilder2D` + 6 tests + `PCGMapTilemapVisualization` F2c wiring behind
  `useWorldShapeInput` (off = bit-identical). Committed `d39dea0`; suite green. Its
  CURRENT_STATE / changelog / Phase W design update is a separate pending item.

- **W-aux.g — Hills window recalibration. RESOLVED 2026-08-20.**
  `HillsL2` now lands on its declared target consistently across seeds. The mechanism changed:
  `hillsL1` / `hillsL2` are **area fractions of `Land`** resolved per run by an order statistic
  (`HillsThresholdOps2D.ComputeAreaThresholds`), replacing the N5.e remap that expressed them as
  fractions of the interval `[waterThreshold01, 1.0]`. That interval stopped matching the field
  at W-aux.f — `Height` no longer reaches 1.0, and its maximum varies by seed — so the top of
  the range was dead space of seed-varying width and no fixed pair of thresholds could hold a
  window.

  Measured with `LogHeightHistogram`, `Default_MapPreset`, res 256, seeds 56 / 8 / 243:

  | | before (fixed thresholds) | after (area quantile) |
  |---|---|---|
  | band `>= thL2`, % of `Land` | 9.86 / 9.36 / 2.60 | **20.13 / 20.30 / 20.20** |
  | spread across seeds | 7.3 points (3.8×) | **0.17 points** |
  | hills band total (L1+L2) | 56.25 / 55.66 / 42.77 | 55.12 / 55.09 / 55.26 |
  | resolved `thL2` | 0.8834 (fixed) | 0.8455 / 0.8370 / 0.7706 |

  Targets are 55 % hills / 20 % peaks; defaults moved from `hillsL1` 0.30 / `hillsL2` 0.43
  (range fractions) to 0.55 / 0.20 (area fractions). The two sets of numbers are not comparable.

  Tie handling: the whole tie class at the cut enters the band, so the realized fraction is
  ≥ target and no spatially biased tie-break exists — the objection that made W-aux.e reject
  the quantile died with the `Height == 1.0` atom. Ten golden constants re-anchored (table in
  `changelog-ssot.md`, entry W-aux.g); `LandEdge` and `LandInterior` verified unchanged as a
  control. Full EditMode suite green, user-confirmed. Visual smoke test performed at the three
  reference seeds: silhouettes unchanged, peaks coherent with the `Height` overlay, no corner
  bias, peak extent comparable across seeds.

  Side effect worth recording: F3b′ removes the last coupling between Hills and
  `waterThreshold01`.

- **W-aux.f — Height ceiling saturation. RESOLVED 2026-08-20.**
  The `Height == 1.0` plateau reported by the W-aux.e audit is gone. `Stage_BaseTerrain2D`
  now normalizes the perturbed height by `(1 + terrainAmp/2)` — the theoretical maximum of
  `mask01·(1 + (n − 0.5)·terrainAmp)` — instead of relying on `math.saturate` to absorb the
  overflow. `Height == 1.0` is therefore reachable only at `n == 1` (measure ≈ 0 for
  normalized fBm), never by clipping. `terrainAmp == 0` gives a normalization factor of
  exactly `1f`, so unperturbed presets are bit-identical.

  Measured with the `LogHeightHistogram` probe, `Default_MapPreset`, res 256,
  seeds 56 / 8 / 243:

  | | before | after |
  |---|---|---|
  | cells at `Height == 1.0` | 2601 / 2602 / 748 | **0 / 0 / 0** |
  | cells at `Height > 1.0` | 0 | 0 |
  | max `Height` | 1.0 | 0.95957 / 0.96334 / 0.93824 |
  | min `Height` (sea floor) | 0.09440 | 0.08242 |
  | min `Height` on land | — | 0.41232 |
  | shaping-chain mirror mismatch | 0 | 0 |

  The former atom fanned out into the top band as predicted: in seed 56 the cells above the
  theoretical destination (0.8731 post-pow) total ≈ 2580 against the 2601 of the original
  atom (bin-interpolated, not cell-exact).

  `saturate` is retained as a guard; it is a no-op except for floating-point rounding.
  `BaseTerrainStage_Configurable` was patched in the same step (2 sites, one per shape
  branch), as was the adapter-side probe's shaping-chain re-derivation.

  **`waterThreshold01` recalibration.** The normalization rescales the land field by a
  constant, so every calibrated water threshold moved by `(1 + amplitude/2)^(−exponent)` to
  hold its coastline in place:

  | Entry point | before | after | factor inputs |
  |---|---|---|---|
  | `MapTunables2D.Default` | 0.50 | **0.42553192** | amp 0.35, exp 1.0 |
  | `MapGenerationPreset` (class field default) | 0.50 | **0.42553192** | mirrors the above |
  | `PCGMapVisualization` (serialized default) | 0.50 | **0.42553192** | mirrors the above |
  | `PCGMapCompositeVisualization` (serialized default) | 0.50 | **0.42553192** | mirrors the above |
  | `PCGMapTilemapVisualization` (serialized default) | 0.50 | **0.42553192** | mirrors the above |
  | `Default_MapPreset.asset` | 0.472 | **0.412119** | amp 0.22, exp 1.3 |

  Serialized component instances in existing scenes keep their own saved values; only newly
  added components pick up the new default. The threshold is **not** self-adjusting: a
  silently compensating threshold would hide recalibration from the goldens.

  Verified consequence: **Land topology is bit-identical.** `Land`, `DeepWater`, `LandCore`,
  `LandEdge`, `LandInterior` and `Lakes` goldens passed unchanged in every fixture —
  ellipse, rectangle and shape-input — across the full EditMode suite. 29 golden constants
  that depend on the *value* of Height were re-anchored; see `changelog-ssot.md`.
- **W-aux.e — Threshold-mapping audit. CLOSED 2026-08-19, no code change.**
  Asked whether `Stage_Hills2D` (`Height >= hillsThresholdL1/L2`) and
  `Stage_BaseTerrain2D` (`Land = Height >= waterThreshold01`) carried the same defect
  W-aux.d fixed in vegetation. Verdicts: `waterThreshold01` is a **feature** — it is a
  coordinate, never presented as a fraction, and `pow` is a documented reshaper whose
  purpose is to move mass; `Stage_Hills2D` is **exonerated** — it implements its contract
  faithfully; the defect was upstream, in the height composition formula, and is now fixed
  (W-aux.f block above). The audit changed no core code, no tunable, no contract and no
  golden — that is its result, not an omission.
  Its instrument re-derived the BaseTerrain shaping chain and reported **0 mismatches,
  maxAbsDiff 0** against the exported field at all three seeds, which is why its attribution
  counts as measurement rather than as a reading of code.
  Two side findings retained as separate debt: the `Noise.GetFractalNoise` normalization
  (`amplitudeSum` accumulated after `amplitude *= persistence`) is wrong but is **not** a
  remedy for anything the audit found; and `Default_MapPreset`'s `heightRemapCurve` is
  functionally identity while `ScalarSpline.IsIdentity` conservatively reports `false`,
  costing one `Evaluate` pass per cell.
- **W-aux.d — Vegetation quantile mapping. DONE 2026-08-19.**
  `Stage_Vegetation2D` accepts cells by a **global quantile cut over the eligible
  population**, replacing the absolute threshold `1 − vegetationDensity`. The noise field is
  untouched (same salt `0xB7C2F1A4`, frequency 4, 3 octaves, lacunarity 2, persistence 0.5,
  `quantSteps` 1024); only the cut point moves, so spatial character is preserved. Cost:
  two passes over the domain plus `O(BiomeType.COUNT · QuantSteps)`, previously one pass.
  Biome `vegetationDensity` values now mean what their names say — a fraction of the
  eligible population — with one caveat that is contract surface, not detail: biomes are cut
  against the **global** distribution, so per-biome coverage is not guaranteed to equal `d`,
  and any change to the eligibility policy (including flipping `vegetatesOnPeaks` on a
  single biome) shifts the threshold of every biome. See M2a-9 in
  `map-pipeline-by-layers-ssot.md`.
  Densities have **not** been recalibrated since the mapping changed. Measured aggregate:
  `Vegetation` is 6.30 / 6.22 / 6.88 % of the map at res 256, seeds 56 / 8 / 243.
  Gate: `M2a_QuantileCut_IsExact_Nested_AndAboveNominal` replaces
  `M2a_CoverageMonotonicity_DenseBiomesExceedSparseBiomes`, which passed throughout the
  period the mapping was broken and was removed rather than relaxed.
- **X1.a — `Islands.PCG.Editor.MapGenerationPresetDiagnostics` (authoring track). DONE 2026-08-19.**
  Pure Editor-side preset analysis: `preset → List<PresetFinding>`. No pipeline execution,
  no asset mutation, no UI dependency. Golden-neutral: nothing in this surface can alter
  generation output.

  Seven rules, all computed from preset fields plus static tables:

  | Rule | Fires when | Backing |
  |---|---|---|
  | `R1.DegenerateFalloff` | `islandSmoothFrom01 >= islandSmoothTo01` | inferred |
  | `R2.InvisibleMidWaterBand` | `midWaterDepth01 > 0` and `<= shallowWaterDepth01` | inferred |
  | `R3.InertHillsNoise` | hills asset assigned, `hillsNoiseBlend == 0`, hills stage on | inferred |
  | `R4.ClampSaturationPlateau` | `islandSmoothFrom01 < 0.05` with terrain amplitude `> 0` | measured |
  | `R5.HotBandUnreachable` | land temperature ceiling `< 0.75` (Hot band lower bound) | measured |
  | `R6.ZeroCoverageDensities` | vegetation stage on, biomes with `0 < density < 0.4` | measured |
  | `R7.RiverFlowNormDecoupled` | hydrology + biome stages on, `biomeRiverFlowNorm == 0`, `hydroRiverThresholdFraction != 0.02` | inferred |

  **R7 (added W-aux.h, 2026-08-20).** `biomeRiverFlowNorm == 0` selects an auto mode that
  normalizes river moisture by `totalLandCells × 0.02` — the **default** threshold fraction,
  hardcoded in `Stage_Biome2D.ComputeMoisture`, not the configured one. A preset that moves
  `hydroRiverThresholdFraction` therefore normalizes biome moisture against a river
  definition the map is not using: the result stays deterministic and valid, but is drier or
  wetter than the authoring intent implies, with no visible symptom. Warning severity,
  `Inferred` backing. The rule duplicates the `0.02` default as
  `RiverThresholdFractionDefault` because the diagnostics surface is pipeline-free by design
  and cannot read the stage; the constant's doc-comment names `Stage_Biome2D.ComputeMoisture`
  as its source so a future change to the auto mode has one obvious place to update.

  `PresetFinding` carries `RuleId`, severity, `Backing` (`Measured` / `Inferred`) and, for
  measured findings, the named run. The type makes an unbacked measured claim
  unrepresentable rather than merely discouraged.

  **Preset diff.** `DiffJson(a, b)` compares `ToJson()` output line-wise, excluding the same
  non-reimportable surface the round-trip test excludes (`asset`, `stageTogglesNote`, the
  `derived` block). Known limitation: duplicate identical lines are compared as a set, so a
  moved duplicate is not reported.

  Gate: `MapGenerationPresetDiagnosticsTests` — one preset per rule, a clean preset that
  fires nothing, three diff gates. Green 2026-08-19.

  Known gap: **the wizard UI itself has no test.** The importer and the diagnostics logic
  are tested; window behavior (import lifecycle, Undo, panel rendering, scrolling, console
  log) is verified by manual inspection only.

  **Rule backing is now historical (recorded 2026-08-20).** `R4`'s subject — the
  `Height == 1.0` atom — was removed by W-aux.f, and `R6`'s density→coverage curve was
  measured under the pre-W-aux.d mapping. The rules still compute as specified; their named
  runs no longer describe the current pipeline. Re-basing them is not scheduled.
- **W-aux.c — Calibration instrumentation, preset wizard, per-biome vegetation policy. DONE 2026-08-19.**
  Three blocks:
  - **Block 1 — instrumentation.** `MapStatsExporter2D` gained `landHeightHistogram`,
    `biomeByBand` and `vegetationEligibility`, plus a second `ToJson` overload taking the
    run's effective `waterThreshold01`. The export contract carries data, not tunables, so
    the threshold is passed in rather than added to `MapDataExport`; the single-argument
    overload is preserved and reports the new sections as `"present": false`. Button-driven,
    outside the rebuild path, golden-neutral. `Default_MapPreset` was recalibrated in the
    same block (15 values; see `changelog-ssot.md`).
  - **Block 2 — preset authoring.** `MapGenerationPresetWizard` (EditorWindow) and
    `MapGenerationPresetJsonImporter` in `Islands.PCG.Editor` (`Editor/Windows/`): import
    (new asset / overwrite loaded), export, four-category diagnostic panel, and a W.b gap
    warning in the UI. `Islands.PCG.Tests.EditMode.asmdef` gained a reference to
    `Islands.PCG.Editor`. Gate: `MapGenerationPresetJsonRoundTripTests`, five tests.
  - **Block 3 — per-biome vegetation policy.** `BiomeDef.vegetatesOnPeaks` exists and
    `Stage_Vegetation2D` consults it per cell instead of applying a global `HillsL2`
    exclusion; contract M2a-3 reformulated accordingly, with the legacy fallback keeping the
    global exclusion. `true` for Tundra, BorealForest, Shrubland, TemperateForest,
    TemperateRainforest, Grassland, TropicalSeasonalForest, TropicalRainforest; `false` for
    Unclassified, Snow, TemperateDesert, SubtropicalDesert, Beach. Calibration, not
    contract — reversible without touching stage code.
    `MapStatsExporter2D.vegetationEligibility` reports `biomeEligible`,
    `peaksUnlockedByBiomePolicy`, `peaksBlockedByBiomePolicy`, `eligible`, `vegetated`.
  `hillsL2_fraction` was raised 0.62 → **0.65** in block 3. The declared 15–30 % `HillsL2`
  window was **not** met (30.07 % of Land at seed 56) and the window itself was later shown
  to be unreachable pre-W-aux.f; it is open again now that the height field is healthy — see
  `PCG_Roadmap.md`.
  Correction to a previously carried claim: the baseline stated that no prior assembly
  reference work was needed for the wizard. The test assembly did need the new
  `Islands.PCG.Editor` reference; the claim about `Islands.PCG.Editor.asmdef` itself held.
- **W-aux.b — Sea-floor relief (submarine terrain). DONE 2026-08-18.**
  Two tunables on `MapTunables2D`: `seaFloorLevel01` (mean floor elevation as a fraction
  of `waterThreshold01`) and `seaFloorAmplitude01` (relief amplitude as a fraction of
  `waterThreshold01`). Both default to `0.0` = flat ocean, bit-identical to pre-W-aux.b
  output. Per cell, applied in `Stage_BaseTerrain2D` **after** quantization, J2
  redistribution and the N2 spline, and **only** where `h01 < waterThreshold01`:

  ```
  floor01 = (seaFloorLevel01 + (terrainNoise01 − 0.5) · seaFloorAmplitude01) · waterThreshold01
  h01     = max(h01, clamp(floor01, 0, waterThreshold01 − 1e-4))
  ```

  **Contract — lower bound, never assignment.** Existing falloff gradients survive
  wherever they are higher, so the coastal shelf produced by `islandSmoothFrom01` and
  the abyssal floor compose instead of competing. The hard clamp to
  `waterThreshold01 − 1e-4` guarantees `Land ⊆ (h01 ≥ waterThreshold01)` under **every**
  tunable value, not merely at the default — therefore `Land`, `DeepWater`, `CoastDist`,
  morphology, hills, regions, vegetation and the whole biome histogram are invariant
  under this feature.
  **RNG parity.** The step reuses the terrain noise array already sampled by the stage;
  zero additional draws, consumption parity unchanged.
  **Hydrology is unaffected by construction:** `HeightFieldHydrologyOps2D` treats
  non-Land cells as height 0 (initialisation and D8 neighbour handling), so submarine
  elevation is invisible to fill, flow direction and accumulation.
  **Known interaction:** the floor is applied after `heightQuantSteps`, so it is not
  terraced. With low quantization values land shows terraces while the sea floor stays
  smooth. Deliberate — moving the step before quantization would expose it to
  land-tuned redistribution and spline reshaping.
  No golden was broken (identity default). `ShallowWater` and `MidWater` now denote
  depth bands rather than pure adjacency once the feature is enabled.
- **W-aux.b — Duplicated base terrain implementation (structural fact).**
  `BaseTerrainStage_Configurable` (`Runtime/PCG/Samples/Presets/`, asmdef
  `Islands.PCG.Samples.Shared`) is a full second implementation of the base terrain
  height mathematics, mirroring `Stage_BaseTerrain2D` and carrying the same stage salts.
  `PCGMapTilemapVisualization` instantiates **this mirror**, not the governed stage, so
  every visual inspection, hover tooltip, exporter statistic and console golden produced
  through the Tilemap adapter measures the mirror.
  The governed EditMode golden tests exercise `Stage_BaseTerrain2D`. **No test asserts
  that the two produce identical output.** A change applied to one and not the other
  passes all tests while silently changing — or failing to change — every visual and
  exporter result. W-aux.b had to patch both.
  Evidence: `PCGMapTilemapVisualization.cs` L333 / L1053 (field declaration and
  instantiation); `BaseTerrainStage_Configurable.cs` class doc ("Keep this class in sync
  with `Stage_BaseTerrain2D`"), identical stage salts, mirrored hot loop.
- **W-aux.a — `Islands.PCG.Inspection.MapStatsExporter2D` (inspection surface). DONE 2026-08-17.**
  Static read-only function over `MapDataExport` returning a JSON statistics snapshot:
  dimensions and seed; min/max/mean per `MapFieldId`; count and percentage per all
  15 `MapLayerId`; full 13-entry `BiomeType` histogram with zero-count biomes listed
  explicitly; region count; vegetation broken down by biome. Diagnostic surface only —
  not authority, not a golden. Region count is derived from distinct positive values of
  `BiomeRegionId` (0 = water sentinel, `Stage_Regions2D` invariant R-2), deliberately
  not from `Stage_Regions2D.LastBuiltRegistry`, so the function stays decoupled from the
  stage and does not depend on region-id contiguity.
  Invoked from the **"Log Map Stats (JSON to Console)"** button in
  `PCGMapTilemapVisualizationEditor` (Diagnostics section). Reads the live context
  without forcing a rebuild; warns instead of throwing when no context exists.
  O(cells) per field and layer, hence button-driven and never wired into the
  per-rebuild path.
  **Extended by W-aux.c block 1 and block 3** — see the W-aux.c resolution block above.
  Not test-covered; the gap is declared in `coverage-matrix.md`.
- **Phase W.a — World-scale pipeline run. DONE 2026-08-09.**
  A 64×64 world-scale run driven from a `MapGenerationPreset`, visually smoke-validated.
  Confirms the resolution-agnostic claim in `Phase_W_Design.md` §5: the same stages run
  unchanged at world scale. World identity is `shapeMode = Ellipse` (see
  `Phase_W_Design.md` §5). No core change; no new layer, field or stage.
  The W.a console golden (seed 56, 64×64) was captured in-session but **is not yet
  registered in a governed surface** — see `Phase_W_Pending_Doc_Updates.md` §3.
- **Phase Q — Biome-Conditional Tile Selection (adapter-side). DONE 2026-08-09.**
  Closes the documented gap between Phase M (produces `MapFieldId.Biome`) and the tilemap
  adapter (previously ignored it entirely).
  - `BiomeTileOverride` ScriptableObject: additive per-biome tile overrides layered over a
    base `TilesetConfig`. Flat `TileBase[]` lookup of size
    `BiomeType.COUNT × MapLayerId.COUNT`, O(1) per cell, rebuilt lazily and on `OnValidate`.
  - `TilemapAdapter2D.ApplyBiomeAware` / `ApplyLayeredBiomeAware`: biome-aware stamping
    overloads. A null override delegates to `Apply` / `ApplyLayered`, so pre-Q behavior is
    byte-identical.
  - `PCGMapTilemapVisualization`: `biomeTileOverride` Inspector field,
    `StampMultiLayerBiomeAware`, and override-content hashing for dirty tracking.
  - Zero new `MapLayerId`, zero new `MapFieldId`, zero new stages, zero changes to
    `MapPipelineRunner2D`, zero golden impact. Purely adapter-side.
  - Hard biome boundaries by design. Transition blending remains Tier 1, not built.
  - `BiomeRegionId` (M2.b) is not consumed by Q — separate axis.
  - Mega-tiles (H8) run as a post-pass after stamping and therefore win unconditionally
    over biome-varied tiles. Documented as a non-goal with defined behavior.

  **Batch Q-fix.a** — four defects found on review of the previously unregistered
  implementation, all adapter-side, all fixed and regression-tested:

  | Id | Defect | Fix |
  |---|---|---|
  | Q-BUG-1 | Override was ignored when the base layer entry had a null tile — layer masks were only cached when a base tile existed | Cache layer masks unconditionally; guard `if (resolved != null)` in the per-cell scan preserves `Apply()` parity |
  | Q-BUG-2 | The collider group was routed through the biome-aware path, so an override on `HillsL2` or `Lakes` replaced the collider sentinel tile with biome art | Collider group stamped separately via `ApplyLayered`; never biome-aware |
  | Q-BUG-3 | Biome field read with `(int)` truncation while `PCGHoverTooltip` (V.a) and `PCGRuntimeOverlay` (V.b) use `Mathf.RoundToInt` | Adapter now uses `Mathf.RoundToInt` |
  | Q-BUG-4 | The Phase Q hash block sat after the `tilesetConfig == null` early return, so override edits could miss dirty tracking | Hash block moved above the early return |

  Test coverage: `BiomeTileOverrideTests` 13 → 16 tests. Q-BUG-2 has no unit coverage —
  `StampMultiLayerBiomeAware` is private with no test seam — and is verified by the smoke
  protocol only. Logged as test debt.

  **Utility Q-aux.a** — `BiomeTileOverridePlaceholderGenerator`, editor-only. Generates
  flat-color placeholder `Tile` assets per (biome, layer) slot so a biome-conditional setup
  can be smoke-tested before any real art exists. Colors mirror the `BiomeColorPalette`
  defaults (V.b), making "painted tile color == overlay color" a direct cross-check.
  Zero runtime code.
- **Phase V.a — Runtime Hover Tooltip + IMapContextSource interface.**
  Read-only inspection tooling. New `Islands.PCG.Inspection` asmdef hosts the
  `IMapContextSource` interface (5-member contract: `Context`, `Tilemap`, `FlipY`,
  `RegenerationVersion`, `TryWorldToCell`) and the `PCGHoverTooltip` MonoBehaviour
  (TMP-based, auto-canvas, [ExecuteAlways], pull-based refresh on
  `RegenerationVersion` change). All three viz classes
  (`PCGMapTilemapVisualization`, `PCGMapCompositeVisualization`, `PCGMapVisualization`)
  implement `IMapContextSource`; the two non-tilemap variants return Tilemap=null
  and TryWorldToCell=false so V.a no-ops gracefully against them. New sample-side
  free-cam (`MapCameraController2D`) added to `PCG Map Tilemap` scene as smoke-test
  rig — also consumes `IMapContextSource` for auto-framing on map bounds.
  No new `MapLayerId`, `MapFieldId`, stage, or pipeline change. No golden break.
  No determinism gate. No SSoT promotion (Phase V is planning-authority only).
  4 unit tests in `IMapContextSourceTryWorldToCellTests.cs` (round-trip flipY=true/false,
  out-of-bounds rejection, regen monotonicity). Smoke test §10 acceptance: green.
  3 asmdef edits added `Islands.PCG.Inspection` reference (Adapters.Tilemap, Samples,
  Tests.EditMode).
  See `planning/active/Phase_V_Design.md` for design contracts.
  V.a smoke surfaced and validated the L-fix.a routing patch below as concrete
  value-of-tooling evidence.
- **Phase V.b — Per-Cell Overlay System. DONE.**
  `PCGRuntimeOverlay` MonoBehaviour with two independent display modes:
  - **Color overlay:** per-cell discrete color from `BiomeColorPalette` SO (Biome
    field) or deterministic FNV-1a hash-color (BiomeRegionId). Uses an owned
    `ScalarOverlayRenderer` instance via `SetDataDirect` (promoted to public in
    `Adapters.Tilemap`).
  - **Text overlay:** per-cell numeric label for pipeline fields (Height, CoastDist,
    Moisture, Temperature, Biome, BiomeRegionId, FlowAccumulation). World-space
    Canvas + TextMeshProUGUI for URP 2D compatibility (TextMeshPro 3D MeshRenderer
    is invisible under URP 2D Renderer — see V-DD-5 implementation note in
    `Phase_V_Design.md`). View-aware: only emits glyphs for the camera-visible cell
    rect. Hard cap 64×64 visible cells (vertex budget guard). α decision: noise/
    derived preview sources log once per regen and render nothing.
  Files: `PCGRuntimeOverlay.cs` (Inspection), `BiomeColorPalette.cs` (Inspection),
  `BiomeColorPaletteTests.cs` (Tests.EditMode), `ScalarOverlayRenderer.cs`
  (Adapters.Tilemap, modified — `SetDataDirect` added).
  `BiomeColorPalette-Default.asset` created via Populate Defaults context menu.
  `PCGRuntimeOverlay` lives in `Islands.PCG.Inspection` namespace.
  `ScalarOverlayRenderer` moved from internal to public in `Adapters.Tilemap`.
  `Adapters.Tilemap.asmdef` gained `Unity.TextMeshPro` reference.
  No new `MapLayerId`, `MapFieldId`, stage, or pipeline change. No golden break.
  No determinism gate. No SSoT promotion.
  Smoke tests §11.2 (text overlay) and §11.3 (color overlay): all green.
- **L-fix.a (revised) — Multi-layer routing partitions for Rivers and Lakes.**
  `PCGMapTilemapVisualization.StampMultiLayer()` routes layers through three static
  arrays (`s_baseLayers`, `s_overlayLayers`, `s_colliderLayers`) when
  `enableMultiLayer = true`. Rivers and Lakes were absent from all three after Phase
  L shipped, so they were silently dropped in multi-layer mode regardless of
  `proceduralColorTable` or `TilesetConfig` configuration. A previously documented
  L-fix.a entry described an alternative routing (Rivers as overlay, Lakes as base)
  but was never committed. Surfaced again by V.a smoke testing 2026-04-15 — tooltip
  reported `Rivers` set on cells where no river tile rendered.
  **Implemented fix:** `MapLayerId.Lakes` and `MapLayerId.Rivers` appended to
  `s_baseLayers` in that order (Rivers wins on confluence); `MapLayerId.Lakes`
  added to `s_colliderLayers` (lakes block movement; rivers remain passable by
  design). No golden break. No new stages, fields, or layers.
  **Maintenance rule (re-affirmed):** any future phase that adds a new `MapLayerId`
  must classify it against all three partition arrays in
  `PCGMapTilemapVisualization` or the layer will be silently invisible and/or
  non-collidable in multi-layer mode. See Visualization Maintenance Policy below.
  1 file modified: `PCGMapTilemapVisualization.cs`.
- **Vegetation overlap with Rivers and high mountain river-source visibility — by
  design, art-side concern.** Phase L added Rivers/Lakes after Stage_Vegetation was
  written; Stage_Vegetation does not exclude Rivers/Lakes from its eligibility set
  (M2a-1..4 contracts unchanged). Cells with both `Vegetation` and `Rivers` set are
  expected and represent fertile river valley ecology — vegetation tile sprites
  should use alpha-channel transparency around grass tufts so the underlying river
  tile shows through. Same pattern for high-elevation river sources where hill
  sprites occlude river origins on a separate overlay tilemap — handled via sprite
  alpha rather than a pipeline-stage or routing change. No `Stage_Vegetation`
  contract modification. No golden change.
- **Phase L — Hydrology (Priority-Flood → D8 → FlowAccumulation → Rivers + Lakes).** All golden-captured.
  New registry entries: `MapLayerId.Rivers = 13`, `MapLayerId.Lakes = 14` (COUNT → 15);
  `MapFieldId.FlowAccumulation = 6` (COUNT → 7).
  New operator: `HeightFieldHydrologyOps2D` — 4 static deterministic methods:
  `FillDepressions` (Priority-Flood+ε, SortedSet min-heap, coastal-cell seed),
  `ComputeFlowDirectionsD8` (steepest 8-neighbor, water-neighbors at h=0),
  `AccumulateFlow` (descending-height sort, downstream propagation),
  `ExtractRivers` (fractional-of-land-cells threshold, resolution-auto-scaling).
  New stage: `Stage_Hydrology2D` — runs L.1 (river gen) and L.2 (lake detection via
  three-way boolean exclusion; optional BFS size filter). Zero RNG consumption.
  Stage-local tunables: `epsilon = 1e-5f`, `riverThresholdFraction = 0.02f`,
  `minLakeArea = 0` (filter disabled). Pipeline position: after Morphology, before Biome.
  Invariants L-1..L-10 test-gated. Goldens captured: `StageHydrology2DTests.cs`,
  `MapPipelineRunner2DGoldenLTests.cs`.
  New files: `HeightFieldHydrologyOps2D.cs`, `Stage_Hydrology2D.cs`,
  `HeightFieldHydrologyOps2DTests.cs`, `StageHydrology2DTests.cs`,
  `MapPipelineRunner2DGoldenLTests.cs`.
  Adapter updates: `MapIds2D.cs`, `ScalarOverlaySource.cs` (FlowAccumulation=6),
  `PCGMapVisualization.cs` (Rivers/Lakes colors, enableHydrologyStage, stage arrays),
  `PCGMapTilemapVisualization.cs` (enableHydrologyStage, 5 tunables, stagesL/LM/LM2a/LM2b),
  `PCGMapTilemapVisualizationEditor.cs` (hydrology fields conditional),
  `MapGenerationPreset.cs` (biomeRiverMoistureBonus, biomeRiverFlowNorm),
  `TilesetConfig.cs` (Rivers+Lakes in priority order; ToLayerEntries() robust against
  13-entry legacy assets; migration context menu).
- **L→M integration — FlowAccumulation moisture enrichment in Stage_Biome2D.**
  `riverMoistureBonus = 0.4f` and `riverFlowNorm = 0f` (auto) promoted from commented
  stubs to active stage-local tunables. `hasFlowAccum = ctx.IsFieldCreated(FlowAccumulation)`
  guard makes enrichment strictly optional: when Phase L is absent, `riverFactor = 0`
  and output is bit-identical to the pre-L baseline. Existing M / M2a / M2b goldens
  NOT broken. New goldens captured: `MapPipelineRunner2DGoldenLMTests.cs`.
  1 file modified: `Stage_Biome2D.cs`.
- Prior resolution: M2.b — Contiguous Region Detection + Naming.
  CCA over `Biome` field produces contiguous same-biome regions; specks merged into
  largest 4-adjacent neighbour (tie-break: lowest anchor row-major index).
  `MapFieldId.BiomeRegionId = 5` (COUNT → 6); 0 = water/Unclassified sentinel;
  1-based integers for classified land regions. Intra-map stable only — cross-seed
  stability is an explicit non-goal (R-7; see SSoT_CONTRACTS.md).
  New files: `Stage_Regions2D.cs`, `RegionNameRegistry2D.cs`, `RegionNameTableAsset.cs`.
  All four viz classes patched (`PCGMapVisualization`, `PCGMapCompositeVisualization`,
  `PCGMapTilemapVisualization`, `PCGMapTilemapVisualizationEditor`); `stagesM2b` lantern
  entry and `ScalarOverlaySource.BiomeRegionId = 5` added.
  Full-pipeline golden captured: `MapPipelineRunner2DGoldenM2bTests.cs`.
- Prior resolution: M2.a — Biome-Aware Vegetation Density.
- Prior resolution: M-fix.a + M-fix.c — Biome Tunables Inspector Wiring + Moisture Default Tuning.
- Prior resolution: Phase M — Climate & Biome Classification.
- Prior resolution: Phase H8 — Mega-Tiles (2×2 Large Terrain Sprites).
- Prior resolution: Phase N6 — Noise Preview Visualization.
- Prior resolution: Phase N5.e — Hills Threshold UX Remap.
- Prior resolution: Phase N5.d — Hills Noise Modulation.
- Prior resolution: Phase N5.c — Extended Noise Palette + Ridged Multifractal.
- Prior resolution: Phase N5.b — Noise Settings Assets.
- Prior resolution: Phase N5.a — Base Shape Selector.
- Prior resolution: Phase F3b — Height-Coherent Hills (Clean Break).
- Prior resolution: Phase N4 — Noise Settings Infrastructure + F2 Noise Upgrade.
- Prior resolution: Post-N2 Fixes (Issues 1–3).
- Phase J2 — Height Redistribution implemented.
- Phase N2 — Spline Remapping implemented.
- Prior resolution (Phase H6): Rule Tiles.
- Prior resolution (Phase F4b): Shore Depth Tunable.
- Prior resolution (Phase F4c): Mid-Water Layer.
- Prior resolution (Phase H7): Map Navigation Sample.
- Prior resolution (Phase H5): Multi-layer Tilemap & Collider Integration.
- Prior resolution (Phase H4): Animated Tiles in TilesetConfig.
- Prior resolution (Phase H3): MapGenerationPreset + TilesetConfig SOs.
- Prior resolution (Phase H2d): Procedural Tiles.
- Prior resolution (Phase H2c): PCGMapTilemapVisualization.
- Prior resolution (Phase H2b): TilemapAdapter2D.
- Prior resolution (Phase H2): MapDataExport + MapExporter2D.
- Prior resolution (Phase H1): PCGMapCompositeVisualization.
- Prior resolution (Phase H): PCGMapVisualization scalar field view.
- Prior resolution (Phase F2c): MapShapeInput; MapInputs extended.
- Prior resolution (Phase F2b): Stage_BaseTerrain2D ellipse + domain-warp silhouette.
- Prior resolution (Phase G): MaskMorphologyOps2D; Stage_Morphology2D → LandCore, CoastDist.

## Temporary measurement probes (adapter-side, retained by decision 2026-08-19)

Three non-governed probes live on `PCGMapTilemapVisualization`, each with an Inspector button
on `PCGMapTilemapVisualizationEditor`:

- `LogVegetationNoiseHistogram()` (W-aux.d) — vegetation noise distribution across three
  populations plus a quantile-cut preview per biome.
- `LogHeightHistogram()` (W-aux.e, updated in W-aux.f) — `Height` distribution across three
  populations (all / `Land` / below the water threshold), saturation attribution by shaping
  step, the cuts that would realize a target `HillsL2` fraction, and a pow/spline sweep of
  `Land` drift at fixed `waterThreshold01`. Its self-check reports a mismatch count against
  the exported field and declares itself invalid rather than reporting untrustworthy
  numbers — that counter is what caught the desynchronization during W-aux.f.

- `LogHydrologyReport()` (W-aux.h) — `FlowAccumulation` histogram over `Land` in log2 bins,
  a river-cell sweep across threshold fractions, a drainage-basin census, Priority-Flood
  fill statistics, and lake connected components with border contact.

  **It does not mirror the chain it measures.** `filledHeight` and `flowDir` are stage-local
  and do not survive `Execute`, so the probe re-derives them by calling
  `HeightFieldHydrologyOps2D.FillDepressions` / `ComputeFlowDirectionsD8` directly — the same
  operators the stage calls, one implementation point, nothing to drift. Its self-check is
  correspondingly stronger than a fixture parity test: it verifies that the *stored*
  `FlowAccumulation` satisfies the accumulation recurrence (`accum[i] == 1 + Σ upstream`)
  under the re-derived directions, which validates the real inputs of every run rather than
  a captured pair. Counts are integer-valued floats well below 2²⁴, so exact equality is
  valid without tolerance. A divergence in epsilon, neighbour table or inputs surfaces as a
  non-zero mismatch count and the report declares the basin census untrustworthy.

  **Basin definition (declared in the probe header):** root = a `Land` cell whose `flowDir`
  is −1 or whose D8 target is non-`Land`/out-of-bounds; basin = every `Land` cell whose
  drainage path terminates at that root. This is standard GIS watershed delineation over a
  D8 direction grid, and `2b_Procedural_terrain_rivers…` lists drainage-basin labels as one
  of the four standard outputs of a river pipeline — the one this slice did not previously
  produce. The census memoizes whole downstream paths, so it is amortized O(n), and it
  cross-checks itself by asserting that basin sizes sum to the `Land` count.

  **Retirement criterion (the only one of the three probes that has one):** promote to a
  dedicated probe or stats surface when the map-evaluation phase opens, or retire when the
  river-threshold contract batch closes — whichever comes first.

Both mirror private constants or arithmetic from the stages they measure and will drift
silently if those stages change; each carries a `TEMPORARY` header saying so. Retained
deliberately — the intent is to feed this data into graphed visualizations later — rather
than deleted after their originating batch. They read the last-built context: no rebuild,
no RNG, no core dependency.

**Formula-copy coupling (recorded 2026-08-20).** `LogHeightHistogram` holds a **third** copy
of the height composition formula, after `Stage_BaseTerrain2D` and
`BaseTerrainStage_Configurable`. Only the first two are governed. The coupling is registered
in `map-pipeline-by-layers-ssot.md` §F2 so a future change to the formula names all three
places. Promoting the probe to a governed diagnostic surface, or scheduling its removal,
remains undecided.

## Open observations

Findings that surfaced during the W-aux.c…W-aux.f run with no owning batch, recorded here so
they survive their originating sessions. **All are UNVERIFIED as stated** and none is fixed;
each names where it would have to be checked.

- **Package samples folder vs. `package.json` (recorded 2026-10-31).** `package.json`
  declares the sample at `Samples~/0.1.0-preview`, but the folder on disk is
  `Samples/0.1.0-preview` (no `~`). Effects: the Package Manager "Import" button finds
  nothing, and Unity compiles the folder as part of the package (asmdef `Islands.Samples`).
  The host also holds an older imported copy under `Assets/Samples/Islands/0.1.0-preview/
  Getting Started/` (asmdef `Islands.SamplesExt`), so e.g. `NoiseVisualization` compiles
  twice, in two assemblies. NoiseLab relies on the folder being compiled in place.
  Renaming to `Samples~` would hide it from the host. Not scheduled; decide before
  publishing the package.
- **Host: Active Input Handling = Both (recorded 2026-11-01).** Unity warns it is
  unsupported on Android. Harmless for NoiseLab (IMGUI only); decide before an Android build
  that uses the Input System (the portfolio app; the host's own build is NoiseLab since 2026-12-17, before SnakeCave). Host also holds a stale
  `Assets/NoiseLab.unity` copy outside the build list.
- **Pipeline coast distance is 4-neighbour (recorded 2026-11-02, from NoiseLab v3).**
  `Stage_Biome2D` reads `CoastDist`, which `Stage_Morphology2D` fills with
  `MaskMorphologyOps2D.BfsDistanceField`, a
  4-neighbour BFS: its contours are diamonds, so with a slow coastal moisture decay the biome
  borders can follow diamond shapes. NoiseLab uses an exact Euclidean transform instead.
  Changing the pipeline is a governed change (biome goldens move). Not scheduled.
- ~~**`Stage_Vegetation2D.moistureModulation` may be unreachable.**~~ **RESOLVED at W.b
  (2026-08-20).** Confirmed unreachable — zero assignments anywhere in the corpus outside
  its own declaration, so with the `> 0f` guard the branch had been inert since it was
  written. Promoted to `MapGenerationPreset.vegetationMoistureModulation`, default 0, which
  keeps it inert until authored. M2a-9 amended to name the suspension of clauses (a) and (c)
  under non-zero modulation.
- **Vegetation noise frequency as a spatial-character lever.** `Stage_Vegetation2D` uses
  `NoiseFrequency = 4` / 3 octaves. Its original motivation — the broken density semantics —
  died with W-aux.d, which proved the cause was value mapping, not grain. What remains is a
  live aesthetic question: continuous lobes versus scatter. Raising the frequency breaks the
  vegetation goldens. Not scheduled.
- **`Showcase (MapGenerationPreset)` does not appear in the package tree.** The W-aux.b
  calibration reference in `changelog-ssot.md` is stated against `Showcase @256`, so those
  numbers are not reproducible from the repository alone until the asset is committed under a
  confirmed name and path. Carried since 2026-08-18, re-confirmed since.
- **The exported `HillsL2` layer is still seed-dispersed even though the threshold band is
  not.** 11.19 / 21.71 / 28.34 % of `Land` at seeds 56 / 8 / 243 against a band held at
  ~20.2 % (`Default_MapPreset` @256, `hillsNoiseBlend = 0.35`), and the sign of the deviation
  flips between seeds. Inferred cause, not verified: the ±0.0525 blend offset flips a number
  of cells that depends on the local density of the height histogram on each side of the cut,
  and that density is asymmetric per seed. Declared targets are measured pre-blend by
  contract (`map-pipeline-by-layers-ssot.md` §F3b′), so this is a live expressiveness
  question, not a defect. Resolving it would mean resolving the quantile after the blend.
- ~~**`Default_MapPreset.waterThreshold01` may carry the wrong calibration value.**~~
  **RESOLVED 2026-08-20** — the asset was corrected to **0.412119** by user decision, the
  value the arithmetic below predicted. Confirmed in the exported preset JSON
  (`waterAndShore.waterThreshold01: 0.412119`) and in the `hprobe` header
  (`wt=0.4121`, `underThreshold: 0`). Original finding retained for the record:
  the asset read **0.425532**, which is the compensated value for the *code default* parameters
  (amp 0.35, exp 1.0). The asset's own parameters are amp 0.22 / exp 1.3, whose compensation
  factor is 0.873132. The value recorded for this asset at W-aux.f was 0.412119, and
  `0.412119 / 0.873132 = 0.47201` — consistent with a pre-W-aux.f asset threshold of 0.472.
  Inference (arithmetic checked 2026-08-20, asset history not checked): the field was
  overwritten with the code default instead of its own compensated value, putting the
  preset's coastline higher than calibrated. Not a Hills concern — W-aux.g decoupled Hills
  from `waterThreshold01`. Needs a decision: correct the asset, or accept 0.425532 and record
  it as the intended value.
- **Perceptual effect of the W-aux.f fix on `Temperature` and biomes was never inspected.**
  Land is now ~12.7 % lower on formerly-clipped cells; with `lapseRate = 0.62` that warms the
  core. The hashes changed and the goldens were re-anchored, but nobody looked at the result.
- **No visual smoke test was run on the new `Height` field.** W-aux.f was validated by
  histogram statistics and hashes only. **Partially addressed 2026-08-20:** the W-aux.g smoke
  test included a `Height` overlay cross-check at the three reference seeds and found it
  coherent, but it was run to validate hill placement, not the `Height` field as such.
- **`Height` goldens for `Default_MapPreset` @256 were not recaptured after W-aux.f.** The
  W-aux.e captures (`196AF8D87C1D19EC` / `58707DC13667740C` / `8067C0763C948648`, seeds
  56 / 8 / 243) are superseded with no replacement. These are calibration references, not
  gates — no test consumes them.
- **Optional test-hygiene edits from W-aux.f may or may not have been applied:**
  `StageHills2DTests.N5d_BlendPositive_DiffersFromBlend0` and the explanatory comment on
  `StageBaseTerrain2DTests.NoShapeTunables()`. Never confirmed.

- **River threshold is a fraction of *total* land, but this island is not one basin.
  MEASURED AND VERIFIED at W-aux.h (2026-08-20) — no longer an open observation; kept
  here because the fix is unscheduled.** Measured at seeds 56 / 8 / 243, res 256,
  `Default_MapPreset`, probe `LogHydrologyReport`:

  | | seed 56 | seed 8 | seed 243 |
  |---|---|---|---|
  | Land | 22195 | 22386 | 19991 |
  | Basins | 1270 | 1766 | 1813 |
  | Basins ≥ 50 cells | 45 | 40 | 32 |
  | Largest basin | 908 | 891 | 1259 |
  | **Ceiling = largest / land** | **4.09 %** | **3.98 %** | **6.30 %** |
  | Basins above threshold at `f = 0.02` | 4 | 1 | 2 |
  | River cells | 37 | 23 | 34 |

  The lobe hypothesis is **verified**: drainage is fragmented into more than a thousand
  independent trees and the largest captures 4–6 % of the land, so `totalLand` is the wrong
  divisor for a per-basin quantity. The consequence is arithmetic, not statistical: a cell's
  accumulation cannot exceed its own basin's size, so `f > largestBasin / totalLand` yields
  zero rivers necessarily. The sweep predicts all six upper-range cases correctly. Under
  62–69 % of land carries accumulation ≤ 7, so a threshold near 400 sits two orders of
  magnitude above the median — the hydrology is healthy; the yardstick is wrong.
  **The measurement is done; only the contract decision remains, and it is unscheduled.**
- **`Lakes = 0` is not structural — REFUTED at W-aux.h (2026-08-20).** Seed 56 produces one
  lake component of 90 cells that does not touch the border: a genuine enclosed basin. Seeds
  8 and 243 produce none. `minLakeArea = 0` throughout, so nothing was filtered in any run.
  Interior lakes are rare (1 of 3 seeds) but the shaping chain does produce them, and the
  one measured would survive any plausible `minLakeArea`.
- **`hydroEpsilon` is marginal on this terrain — MEASURED at W-aux.h (2026-08-20).**
  Priority-Flood raises 259 / 194 / 377 cells (0.87–1.89 % of land) with maximum fill depth
  1.7 × 10⁻² to 2.5 × 10⁻² — between **1700× and 2500× the epsilon**. The epsilon operates
  two orders of magnitude below the scale of the fill, so it affects tie-breaking inside
  filled regions, not the amount of river. Its component-scoped status (not promoted at W.b)
  is consistent with this: it is not an expressive lever on this terrain.
- **The expressive range for `riverThresholdFraction` sits near 0.005, not 0.02 —
  MEASURED at W-aux.h.** `f = 0.005` yields 355 / 219 / 211 river cells
  (1.60 / 0.98 / 1.06 % of land), a visible and seed-stable network; `f = 0.02` yields
  37 / 23 / 34. **Recorded as measurement, not as a recommendation**: changing the asset was
  explicitly out of scope at W-aux.h, and the value question is entangled with the divisor
  question above. Note that `f != 0.02` with `biomeRiverFlowNorm == 0` fires R7.
- **`PCGMapVisualization` and `PCGMapCompositeVisualization` ignore the preset for biome
  climate.** Both assign the ten `biome*` climate fields and `enableBiomeStage` from
  inline component fields with no `preset != null ?` ternary
  (`PCGMapVisualization` L452–461, `PCGMapCompositeVisualization` L407–416), while
  `PCGMapTilemapVisualization` resolves all of them from the preset. The same preset
  therefore produces different climate on different components. Surfaced during the W.b
  inventory; deliberately not fixed there (out of batch scope). Verified by reading the
  three components, 2026-08-20.

## Measured calibration baselines and climate reachability

Reference points for preset calibration, produced by `MapStatsExporter2D` (W-aux.a) and
the W-aux.b differential. **Not goldens.** They constrain how presets are tuned; they do
not gate anything and no test depends on them.

### Measured biome baselines (seed 56)

| Run | Non-zero biomes | Whittaker cells reached | Land |
|---|---|---|---|
| preset `Default`, 64×64 | 7 | 6/16 | 32.25% |
| preset `Showcase`, 64×64 | 10 | 9/16 | 28.44% |
| preset `Showcase`, 128×128 | 10 | 11/16 | 28.45% |
| preset `Default`, 256×256 | 9 (incl. Snow 20, Tundra 6923) | — | — |
| preset `Showcase`, 256×256 | 10 | — | — |

`Showcase` @128 is the best measured calibration at that resolution: same ten biomes as
@64 but with five of them substantial rather than ≤9 cells.

Across all five measured runs the only biome never reached is **`SubtropicalDesert`**.
Snow and Tundra, unreachable at 64×64 and 128×128, are reached at 256×256 — which
reinforces the resolution-dependence finding below rather than contradicting the Cold
ceiling analysis, which was derived for 64×64 with `latitudeEffect` and lapse rate held
at preset values.

### `Height == 0` on water is a preset property, not a pipeline invariant

There is no code path that forces water to zero height. The outer ocean is flat because
`radial01Sq = math.saturate(distSq * invRadiusSq)` saturates at 1
(`Stage_BaseTerrain2D` ~L220), so with `islandSmoothTo01 = 1` every cell beyond
`islandRadius01` gets `mask01 = 0` exactly and therefore `h01 = 0`. **Inside the falloff
disk**, lowering `islandSmoothFrom01` toward 0 produces an annulus with
`mask01 ∈ (0, waterThreshold01)` — water carrying a real height gradient.

Measured consequence: the `Showcase` preset (`islandSmoothFrom01 = 0`) already produced
partial submarine relief before W-aux.b, with zero core changes. `ShallowWater` moved
from 4.79% to 15.97% because the height band woke up. The arithmetic closes exactly:
`Default` 196 shallow + 2579 mid = 2775 = total water; `Showcase` 654 + 2277 = 2931 =
total water.

### `Lakes` — why it measured 0, and how it was reached

`Stage_Shore2D` classifies `ShallowWater` = adjacency ring ∪
(`h ≥ waterThreshold01 − shallowWaterDepth01`). At the values that produced the empty
runs that threshold is `0.472 − 0.451 = 0.021`, so every water cell above 0.021 is
`ShallowWater`. Since `Lakes = NOT Land ∧ NOT DeepWater ∧ NOT ShallowWater`,
`ShallowWater` absorbed inland water entirely and `Lakes` was necessarily empty.
Confirmed by hover inspection: interior pond cells read `Height = 0.431` and `0.471`
(both below `waterThreshold01 = 0.472`) and were labelled `ShallowWater`.

`DeepWater` is *border-connected* NOT-Land via stable flood fill
(`Stage_BaseTerrain2D` L19), not simply NOT-Land, so enclosed water is measurable:
`Showcase` @128 has 11723 water cells vs 11665 `DeepWater` → **58 enclosed cells**
available to become lakes. `Default` has 0 enclosed cells.

**Interpretation note (X1.a, 2026-08-19).** Because `DeepWater` is border-connectivity and
not a depth classification, `ShallowWater` and `MidWater` are refinements layered *on top of*
it — `Stage_Shore2D` states `ShallowWater ∩ DeepWater` is intentionally non-empty and never
mutates `DeepWater`. Their counts therefore overlap by design and their sum exceeding total
water is expected, not a bug. Any "% of deep ocean" read from this layer is wrong; the
correct phrasing is **"% of sea (border-connected water)"**. Applies to `MapStatsExporter2D`
output and to any calibration reasoning built on it. This corrects interpretation only; no
generation output changes.

`Lakes == 0` was therefore a calibration outcome, not a defect — and it is reachable
without any core change to `Stage_Hydrology2D`. It requires (a) enclosed water, not
border-connected, and (b) a `shallowWaterDepth01` band narrow enough that the enclosed
cells are not swallowed by `ShallowWater`. The 4-connected adjacency ring is always
`ShallowWater` regardless, so ponds smaller than roughly 3×3 can never contain a lake
cell. **Measured: `Lakes = 3`**, `Showcase` @256 seed 56, `shallowWaterDepth01 = 0.10`,
sea-floor relief enabled — the first non-empty `Lakes` layer recorded in the workstream.
Layer hash `8CEDA6FE410EAD3A` (previously `B339AEBFA674B70A` for the empty layer).

Separately: an inland lake is always `Biome = Unclassified` by contract M-2
(`Biome = 0` for all non-Land cells). Lake identity lives in the `Lakes` layer, never in
the `Biome` field.

### Climate output is not scale-invariant

Verified in source (`Stage_Biome2D` L219 and L291):

```
coastMod    = coastModerationStrength / (1 + max(cd, 0))
coastFactor = coastalMoistureBonus    / (1 + max(cd, 0) * coastDecayRate)
```

`cd` is `CoastDist`, a BFS distance measured **in cells**. Doubling resolution doubles
the island's width in cells, so interior cells become arbitrarily far from the coast and
both climate fields shift. Measured: `Showcase` 64 → 128 raised `CoastDist.max` from 12
to 23, dropping `coastFactor` at the interior from 0.109 to 0.063 and `Moisture.min`
from 0.213 to 0.135. The Dry moisture column became reachable, taking
**TemperateDesert from 1 to 291 cells and Grassland from 2 to 256**.

`coastModerationStrength`, `coastDecayRate` and `coastalMoistureBonus` operate on
`CoastDist` in cell units, so the same preset produces different biome distributions at
different resolutions — drier, more climatically varied interiors at higher resolution.
This has direct Phase W consequences: a 64×64 world map and a higher-resolution local map
do not agree on climate for the same tunables. Whether the coast terms should be
normalized by domain size is an open design question, not a bug to patch silently.

### Temperature reachability ceiling (derived at 64×64)

Verified arithmetic against `Stage_Biome2D` L220:
`T = baseTemperature − lapseRate·h − latitudeEffect·latNorm + coastMod ± noise`, with
`latNorm = |y/h − 0.5|·2` (0 at domain centre, 1 at top/bottom edges). Two independent
obstacles to reaching the Cold row (T < 0.25) on land at 64×64:

1. **`latitudeEffect` cannot cool a centred island.** With a centred island of
   `islandRadius01 ≈ 0.33–0.42` the
   island sits where `latNorm ≲ 0.33`, so the term contributes at most −0.165 on land.
   Latitude cools the border ocean, not the island. Raising it from 0 to 0.5 moved
   `Temperature.min` only to 0.333.
2. **`lapseRate` cannot serve Cold and Hot simultaneously under `[Range(0,1)]`.**
   Requiring `base − lapse·1 < 0.25` and `base − lapse·waterThreshold01 ≥ 0.75` yields
   `lapse ≥ 0.95` and `base ≥ 1.20`. But `MapGenerationPreset` L107/L111 clamp both to
   `[0, 1]`. At `base = 1.0, lapse = 1.0` the lowest land cell reads
   `T = 1 − 0.472 + 0.1 = 0.63` → Warm. Hot and Cold are mutually exclusive.

Reaching all four temperature bands on a single centred island **at this resolution**
requires widening the **land's** height span, not the climate tunables: lower
`waterThreshold01` (e.g. 0.22) so `lapseRate` has range to work with, compensating with a
smaller `islandRadius01`. This invalidates the current calibration of
`shallowWaterDepth01` / `midWaterDepth01`, which are tuned against 0.472.
`SubtropicalDesert` (Hot ∧ Dry) is a separate, non-structural problem: Hot lives on low
land, low land hugs the coast, and the coast is wet — break the correlation by lowering
`coastalMoistureBonus`, raising `coastDecayRate`, and raising `moistureNoiseAmplitude`.

**Re-measured 2026-08-19 (`Default_MapPreset` @256, seed 56).** The Hot-row ceiling on land
is confirmed, with new numbers. Land temperature ceiling before coastal moderation and noise
was `baseTemperature − lapseRate · waterThreshold01 = 0.82 − 0.62 · 0.472 = 0.527`; with the
maximum coastal term (+0.1) and noise (+0.05) it reached ~0.68, still below the Hot threshold
0.75. The measured `Temperature.max = 0.873757` belongs to **water** (runtime tooltip: a
border-connected water cell, `h = 0.190`, `T = 0.800`), not to land. `SubtropicalDesert`,
`TropicalSeasonalForest` and `TropicalRainforest` therefore sat at 0 cells by arithmetic, not
by defect. Standing decision unchanged: 10 non-zero biomes with real submarine relief is
preferred over 13 with a flat ocean.
**Caveat (2026-08-20):** this arithmetic uses `waterThreshold01 = 0.472`, which W-aux.f
recalibrated to 0.412119 for this preset. The ceiling was **not** re-derived against the new
value; treat the conclusion as directionally intact and the number as stale.

**Scope note.** This ceiling was derived for 64×64. At 256×256 the Cold row is reached
without any of the above (Snow 20, Tundra 6923 on `Default`), because the resolution
effect above widens `CoastDist` and therefore the climate span. The analysis constrains
low-resolution calibration, not the pipeline in general.

## What the roadmap redesign pass resolved (2026-04-02)
- Phase F2b added to roadmap and immediately implemented: organic island shape reform (ellipse + domain warp).
- Phase F2c — Arbitrary Shape Input: implemented and test-gated.
- Archipelago support intent explicitly noted under Phase J and Phase K.
- Phase H2 — Data Export / Map Adapters added to roadmap after Phase H.

## What is not settled yet
- No unresolved migration batch remains for the reviewed snapshot corpus.
- `MapLayerId.Paths` write ownership confirmed: Phase O.
- Unity version target for `TilemapCollider2D.usedByComposite` deprecation: upgrade to
  `compositeOperation` if targeting Unity 2022.2+ exclusively (currently suppressed with `#pragma warning disable CS0618`).
- **Phase V — settled.** V.a and V.b are both implemented and smoke-validated; see the
  resolution blocks above. Optional V.c quality-of-life items (e.g.
  `textMinCellScreenSize` readability threshold for the text overlay) are logged but not
  blocking. See `planning/active/Phase_V_Design.md` for contracts.
- **Phase Q — settled.** Implemented and closed 2026-08-09 (Q + Q-fix.a + Q-aux.a); see
  the resolution block above and `planning/active/Phase_Q_Design.md`. Remaining Q-track
  work is authoring real tile art and, optionally, Q2. One open item remains inside the
  design doc: Q-BUG-2 has no unit test coverage because `StampMultiLayerBiomeAware` is
  private with no test seam (`Phase_Q_Design.md` §12).
- **Phase Q2** — scope defined: Composite-Condition Tile Selection. Pure adapter-side
  consumer of multi-`MapLayerId` boolean composition (e.g. waterfalls = `Rivers ∧
  HillsL2`, bridges = `Rivers ∧ Paths`, fords, cliffs, wetlands). Mirrors Phase H8
  `MegaTileRule` SO pattern with a new `CompositeTileRule` ScriptableObject system.
  Sibling of Phase Q (independent of, can ship in either order; share architecture
  flavor). Surfaced during V.a smoke testing 2026-04-15 from a discussion of
  river-on-mountain visibility. Planning only; design doc to be written when phase
  activates. See `PCG_Roadmap.md` Phase Q2 section.
- **TilesetConfig .asset migration:** existing `TilesetConfig-8bit` and
  `TilesetConfig-DragonWarrior` assets have 13-entry `layers` arrays. Use the
  "Migrate to Phase L (add Rivers + Lakes)" context menu on each asset to extend
  to 15 entries. Until migrated, `ToLayerEntries()` returns a valid 15-entry result
  (via keyed lookup) but logs a warning and Rivers/Lakes tiles remain unassigned.
- **`beachMinTemperature`** lives on BiomeTable as static readonly, not on Stage_Biome2D —
  not yet Inspector-tunable.
- **D8 grid artifacts:** diagonal-preference in flow direction can produce visible
  horizontal/vertical river artifacts on flat terrain. Rho8 (stochastic D8) would
  mitigate this but requires RNG, violating the no-RNG invariant. Deferred to a
  potential Phase L2 refinement.
- **One knob, three layers (W-aux.b).** `shallowWaterDepth01` governs simultaneously what
  is wadeable (`Walkable`), what can be a lake (`Lakes`) and where the shallow band ends.
  Under real submarine depth this coupling is more visible, not less. Separating it is a
  Shore / Traversal contract change, deliberately out of W-aux.b scope.
- **Sea-floor vs. quantization (W-aux.b).** The relief step runs after `heightQuantSteps`,
  so the sea floor is never terraced. If terraced seabeds are ever wanted, the step needs
  its own quantization rather than being moved earlier in the pipeline — moving it would
  expose it to land-tuned redistribution and spline reshaping.
- **Hash consolidation.** The FNV-1a scheme is duplicated between the golden test files
  and `PCGMapTilemapVisualization`. The partial defining `MaskGrid2D.SnapshotHash64` sits
  at `Runtime/PCG/Grids/MaskGrid2D.Hash.cs` and has not been read. Still open.
- **`Stage_BaseTerrain2D` ↔ `BaseTerrainStage_Configurable` parity is unasserted.** Two
  implementations of the same mathematics; no test compares them. See the W-aux.b
  structural block above and `coverage-matrix.md`.
- **`HillsL2` window is an open calibration decision, and it is now reachable.**
  `hillsL2_fraction = 0.65` yields 30.07 / 33.67 / 25.42 % of `Land` at seeds 56 / 8 / 243
  against a declared 15–30 % window. Before W-aux.f no threshold could express a fraction
  below the saturation atom, so the window was unsatisfiable; with the atom gone it is a
  normal calibration question again. Two levers exist that did not before —
  `heightRedistributionExponent`, and quantile mapping in Hills (previously rejected because
  it could not split the 1.0 tie). Not scheduled here; see `PCG_Roadmap.md`.
- **Biome coverage is thin at the reference preset.** `biomesNonZero` is 10 / 8 / 8 of 13 at
  seeds 56 / 8 / 243, with SubtropicalDesert, TropicalSeasonalForest and TropicalRainforest at
  zero in all three, and Grassland and TemperateRainforest in the single or double digits of
  cells. Surfaced by W-aux.d verification; belongs to `Stage_Biome2D` and its
  temperature/moisture bands, not to vegetation. Not scheduled.
- **Two documentation items remain blocked and are not resolvable by a documentation pass.**
  `Phase_Q_Design.md` §3.1 (starter asset naming and path) is blocked by the open decision
  recorded in `Phase_Q_Pending_Doc_Updates.md` §9.1; the correction is marked in place inside
  the design document so it lands in one pass. The W.a world-scale golden
  (`Phase_W_Pending_Doc_Updates.md` §3) is blocked on missing data — the hash values exist in
  no governed file, test constant or captured log, and re-running the capture is code work,
  not documentation work. A reserved slot is recorded in `changelog-ssot.md`.
- **Domain offset / continuous zoom (open design question, W-aux §10).**
  `Stage_BaseTerrain2D` L128 hardcodes `center = new float2(w * 0.5f, h * 0.5f)`; there is
  no offset tunable, so the island cannot be shifted within the domain, and there is no
  way to sample a *window* of the same continuous field at a different offset or scale.
  This matters because Phase W's zoom mechanism is different in kind: F2c hands the local
  map a binary `MapShapeInput` mask derived from the world's 3×3 neighbourhood, rather
  than re-sampling the noise field with an offset. A domain-offset tunable would serve
  both island recentring and continuous zoom, and would sit alongside — or compete with —
  W's mask mechanism. Not a task; recorded so the decision is made deliberately rather
  than discovered mid-implementation.

## Noted desired features (not yet roadmapped as phases)
- **Extended noise type palette (post-N4 observation):** Resolved by N5.c. All
  Worley metric × function combinations (12 total) are accessible via the parameterized
  `Worley` enum entry + `WorleyDistanceMetric` / `WorleyFunction` struct fields.
  CellAsIslands + SmoothEuclidean is available for archipelago generation (Phase J).
  Ridged multifractal is implemented in the noise runtime for all noise types.
- **Phase L2 extensions (identified but not roadmapped):** Strahler ordering,
  streams/brooks secondary threshold, river inlet/outlet modeling for lakes,
  lake depth field. None required for Phase W.
- **Local-zoom detail features:** Candidate features derived from existing
  pipeline outputs whose visible effect is bounded to zoom scale. PCG-side
  contribution is intentionally minimal; dynamic / runtime aspects live outside
  the pipeline.
  - *Intertidal band (mareas)* — static PCG mask in `[waterThreshold ±
    tidalAmplitude]` derived from Height. Dynamic sea-level oscillation
    (time-of-day tides) is runtime/adapter concern, out of PCG scope. Open
    decision: PCG-side mask emission (new `MapLayerId.TidalBand`) vs. pure
    runtime derivation from existing Height + waterThreshold.
  - *Potholes / marmitas fluviales* — use case for Phase Q2
    (`CompositeTileRule`): `Rivers ∧ HighFlow ∧ drop-proximity`. Prerequisite
    candidate: slope/gradient field (possible Phase L2 addition, not required).
- **Fractal coastline / fjord refinement (exploratory):** Mandelbrot/Julia
  iteration or other fractal techniques (IFS, midpoint displacement, ridged
  multifractal) as candidate generators for high-detail coastlines and
  fjord-like inlets. Overlaps conceptually with three existing items: Phase N3
  (ridged multifractal, PARTIAL — the standard PCG analogue for fjord ridges);
  erosion simulation (tier 3 NONE in `technique_integration_matrix.md` — matches
  real glacial fjord formation); Phase F2c (arbitrary shape input — candidate
  integration point). Open decisions: fractal family (Mandelbrot boundaries are
  mathematically distinctive but geologically artificial; ridged multifractal +
  erosion is geologically grounded); pipeline placement (F2b shape-mask level
  vs. F4-adjacent coastline post-refinement); scope (global silhouette
  candidate for `IslandShapeMode` extension vs. local-zoom detail only).
- **Atmospheric / weather features (exploratory):** Umbrella for four distinct
  sub-problems commonly conflated as "PCG clouds":
  - *Weather sim as static PCG output* — multi-pass simulation on Height +
    CoastDist + (new) Wind emitting averaged `CloudCover` / `Rainfall` fields
    after N iterations. Reference pattern: Nick McDonald 2018
    (nickmcd.me/2018/07/10/procedural-weather-patterns). Candidate extension
    of Phase M.2 (Moisture) or new stage post-M. Requires new `MapFieldId.Wind`
    contract decision. Strongest PCG fit.
  - *Dynamic weather sim (runtime)* — same simulation but as runtime loop.
    Consumes PCG outputs; emits none. Out of PCG scope.
  - *Cloud shadow mask* — parallel to intertidal band question: static PCG
    mask vs. runtime-dynamic flip. Gameplay signal for stealth / lighting /
    local moisture.
  - *Cloud sprite generation* — pure adapter/visual concern (fBm on sprite
    texture). Out of PCG scope.
  Open decisions: F-family placement (extend F4 Climate & Biomes vs. new F9
  Atmospheric Fields); Wind field contract (vector vs. magnitude+angle);
  whether wind requires Phase W (world Y-axis for latitude-driven circulation)
  or can operate locally. Comparators: (1) Dwarf Fortress — worldgen rainfall as static field, weather as separate runtime layer with E-W wind by latitude and three cloud layers; includes orographic rainshadow pass at worldgen. (2) RimWorld — minimal baseline: temperature and rainfall are independent Perlin×latitude fields (no wind field, no rainshadow at worldgen); local terrain gen ignores climate scalars entirely; runtime weather consumes them as event-sampling probability. Both validate the static-worldgen → runtime-probability split this umbrella proposes; RW establishes the lower-complexity bound, DF the upper.

## Visualization Maintenance Policy
`PCGMapTilemapVisualization` is the primary testing surface. New tunables are wired into
it during each phase implementation.

`PCGMapVisualization` (GPU lantern) and `PCGMapCompositeVisualization` (Texture2D
composite) are frozen at their current state. They are updated at milestone boundaries
only via a single catch-up batch. If a specific debugging need requires one of these
components before the next milestone, the specific field is wired on demand.

**Multi-layer stamping maintenance rule (established by L-fix.a, re-affirmed
2026-04-15 after V.a smoke):** `PCGMapTilemapVisualization` uses three hardcoded
static arrays to route layers in multi-layer mode: `s_baseLayers` (base tilemap,
terrain surfaces), `s_overlayLayers` (overlay tilemap, decoration features), and
`s_colliderLayers` (gameplay collision surface — layers that block movement).
Any new `MapLayerId` added by a future phase MUST be classified against all three
arrays or the layer will be silently invisible and/or non-collidable when
`enableMultiLayer = true`. **Phase V.a's hover tooltip is the canonical debugging
surface for this drift** — it iterates ALL `MapLayerId`s directly (V-DD-10),
deliberately ignoring the partition arrays, so a routing omission appears as
"tooltip says layer X is set, tilemap renders nothing." Canonical grouping after
L-fix.a (revised):
- `s_baseLayers`: terrain surfaces drawn on the base tilemap, in render order
  (later entries paint over earlier) — DeepWater, MidWater, ShallowWater, Land,
  LandCore, LandEdge, Lakes, Rivers
- `s_overlayLayers`: decoration features painted on a separate overlay tilemap
  above the base — Vegetation, HillsL1, HillsL2, Stairs
- `s_colliderLayers`: layers that block movement on the collider tilemap —
  DeepWater, MidWater, HillsL2, Lakes

**Q-fix.a rule.** Any `MapLayerId` present in `s_colliderLayers` must not receive biome
art through the biome-aware stamping path. The collider group is stamped separately via
`TilemapAdapter2D.ApplyLayered` and must stay that way. `HillsL2` and `Lakes` are both in
`s_colliderLayers` and both are plausible biome-override targets, so this is a live hazard
rather than a theoretical one.

## Immediate next focus
**Phase W is the active milestone.** W.a (world-scale run), W-aux.a (measurement),
W-aux.b (submarine relief), W-aux.c (instrumentation, preset wizard, per-biome vegetation),
W-aux.d (vegetation quantile mapping), W-aux.e (threshold audit) and W-aux.f (height ceiling
de-saturation) are closed. The authoring track opened with X1.a and is parallel by
construction — it neither blocks nor is blocked by W.b. Phase Q (adapter-side
biome-conditional tile selection) is implemented and smoke-validated as of 2026-08-09,
including Q-fix.a and Q-aux.a; remaining Q-track work is authoring real tile art and,
optionally, Q2.

**Next batch:** **Hills window recalibration** against the healthy `Height` field opened by
W-aux.f. The declared 15–30 % `HillsL2` window was unsatisfiable while the saturation atom
existed and is a normal calibration question again; the mechanism (recalibrated absolute
threshold vs. quantile cut) is undecided.

**Then:** **W.b — parameter surface consolidation.** Scope is defined in `PCG_Roadmap.md`
§Phase W and is not restated here. In one line: it promotes tunables that exist in code but
cannot be reached from a preset. It is **not** a step of the world→local zoom sequence —
that arc continues at W.c.

The previously documented Phase P → Phase W sequencing is paused, not cancelled: no rubric
yet exists for what distinguishes a good world from a bad one, and that rubric is to be
distilled from observing W-generated worlds. Adapter-track phases T1, T2 and Q2 remain
independent and can be picked up at any time. X1.b remains blocked on measured runs beyond
vegetation and height.

Deferred / optional: H8b, T1, T2, J, K, P, Q2, X1.b.

Minimum path to W: M → W. Enriched path: M → M2 → L → V → P → W.
Adapter-side enrichment (independent of W path): Q (biome-conditional tiles — DONE), Q2 (composite-condition tiles).

See `planning/active/PCG_Roadmap.md`.

## Why Batch 7 closed the current hardening pass
Batch 2 established active PCG authority.
Batch 3 removed the main legacy map-generation ambiguity.
Batch 4 resolved layout strategies as staged support rather than separate subsystem authority.
Batch 5 resolved GraphLibrary as staged support / governed reference rather than subsystem authority.
Batch 6 hardened Noise / Meshes / Surfaces / Shaders and normalized their governed reference homes.
Batch 7 completed the remaining repo-wide normalization and traceability hardening for the reviewed evidence set.

## What Batch 7 resolved
- Repo-wide cross-links across the governed spine were normalized to the correct governed homes.
- Missing snapshot/source-file status headers were applied for the main authority-risk legacy files.
- `planning/archive/Islands_PCG_MapPipelineByLayers_Roadmap_v0.1.0_2026-01-29.md` is now landed as a governed archive destination instead of a merely declared future path.
