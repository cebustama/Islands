# Detail at walking scale: what other games and the landscape sciences do

Date: 2026-12-17. Status: research, not implementation authority. Nothing here is built.
Explainer page (Spanish): `2026-12-17_zoom_roguelike/index.html`, https://claude.ai/artifact/VC1DozRgd2jmw2ioWZyDax

## The question

NoiseLab reaches 1.2 km views (2.4 m pixels) with real heights, rivers with discharge and meanders
(`2026-12-16-closer-than-20-km.md`). The pictures look empty: below 20 km a pixel knows its height, whether the
river brush covers it and a biome computed on 39 km cells. Where do other games get the detail one walks on, and
which rules give the most expressive result as a pure function of position?

## How it was researched, and how far to trust it

Two rounds of sub-agents, 17 December. Nobody watched a video or a recorded talk or read a book. Marks used below:

- **[read]** the original file (code, PDF) was downloaded and the passage read.
- **[part]** original opened, only passages or part of the file read.
- **[sum]** read through a fetch tool that returns an automatic summary; a number may be mis-copied.
- **[snip]** seen only in a search-result snippet.
- **[ours]** our own inference or estimate.

## Round one: from the world map to the walkable map

| Game | What comes down from the world | Local river | Where the detail comes from | Same result every time |
| --- | --- | --- | --- | --- |
| RimWorld | A record per tile: biome, hilliness (5 levels), river and road links, coast side, stone types, caves, seed | Invented; only heading and class width | Ordered GenSteps over shared noise grids; terrain by a priority waterfall; plants by a density target | Yes, per tile and map size |
| Dwarf Fortress | Fields per world tile plus seeds per tile and per edge; 17×17 shared-corner heights per world tile | Crossing interval and elevation stored per block edge | Seed per 48×48 block; biome by reference to self or one of 8 neighbours; surface frequency tables | World yes; local not verified |
| Cataclysm DDA | One terrain id per 24×24 block | A band of blocks renamed by their water neighbours | Region tables (one-in-N components with weighted lists), JSON templates, predecessor layering | No: generated once and saved |
| Caves of Qud | Terrain selects an ordered builder list (Worlds.xml) | Pathfinding over noise weights | Builders, population tables, WFC from templates | Not verified |
| Tangledeep | Nothing (no overworld) | A* from edge to edge | Fixed passes of per-tile rolls after the layout | Only in the same order (global sequential RNG) |

Numbers worth keeping:

- RimWorld [local report, sum]: elevation and fertility are 6-octave Perlin grids at frequency 0.021; rock above
  0.70; gravel band 0.55–0.61; rich soil from fertility 0.87; marsh patch where its own noise ≥ 0.7; plants wanted
  at a cell = min(fertility × biome density, 1); trees need 57 % of the expected lower plants within radius 7
  (old decompile, about version 1.0). Biome plant densities 1 / 0.65 / 0.002 are [snip].
- Dwarf Fortress: world tile = 16×16 blocks of 48×48 cells [snip]; 768 cells ≈ 1873 m, so about 2.4 m per cell
  [snip, division ours]; brook 3–4 cells wide [snip]; structures `world_region_details`, `region_map_entry`,
  `region_edge_datast` [part, DFHack df-structures]. The table D13 of the local report mixes the scale names.
- Cataclysm DDA [sum, tag 0.G]: forest trees 1 in 12, thick forest 1 in 5, swamp 1 in 45; shrubs 1 in 10 / 5 / 15;
  groundcover grass 12000 / dead grass 2000 / dirt 1000; forest edge blending uses a border depth (mean 5 tiles)
  hashed at shared corners and a weighted pick between self (×3), a neighbour biome or empty; river bank 1–3 tiles
  dry, shallow to tile 4–6; bubble 132×132 tiles (the local report's "120×120" is wrong).
- Caves of Qud [sum]: zone 80×25 cells, parasang 3×3 zones, world 80×25 parasangs; a wiki example samples noise at
  absolute cell coordinates.
- Tangledeep [read, public repo]: 162 floors, 17 layout types, 244 ASCII room templates; grass probability by
  tileset 0.52 / 0.40 / 0.25 / 0; passes river → mud → pools → grass → decor; one global seed with
  `UnityEngine.Random` in sequence.

Take: ordered passes with their own seed part, the priority waterfall, density = fertility × biome, biome per cell
with hashed borders, tables of components, dependent passes. Do not copy: invented local rivers, sequential RNG,
worlds saved whole, one biome per map.

## Round two: making the detail expressive

### Veloren [read: world/src/layer/scatter.rs, tree.rs, column.rs, sim/mod.rs, util/]

The closest relative: a coarse world simulation with erosion and rivers, then every column is a pure function of
position.

- Stateless chance: `RandomField::new(seed).chance(wpos, p)`, an integer hash of the position.
- River at fine scale: quadratic spline to the downstream chunk with analytic nearest point; width =
  lerp(min, max, t³) × (1 + 0.3·noise(pos/16)), at least 2; bed deeper near the axis; detail relief fades within
  64 blocks of water. `ColumnSample.water_dist` feeds everything else.
- Scatter: 69 entries `{kind, water_mode, permit, f(chunk, col) → (density, patch(base, wavelength, threshold))}`;
  full density where `|noise(wpos/wavelength)| > 1 − threshold`, else density × base; the first entry that passes
  wins. `close(x, target, falloff) = max(0, 1 − |x − target|/falloff)^0.125` gives a wide plateau with a sharp edge.
  Reeds ∝ 1/(1 + (0.4·water_dist)²). Flowers only inside patches.
- Trees: jittered grid, one candidate per 24-block cell (spread 10) with its own seed; accepted if
  byte(seed)/256 ≤ tree_density, not under water, water_dist ≥ 8; the same seed picks species and rarities
  (stump 1/16, apple 1/20).
- Ground colour: three marble noises (wavelengths 3, 12, 48) blend two tones per material.

### Brogue CE [read: Architect.c, Globals.c, Rogue.h, variants/GlobalsBrogue.c]

- A dungeon feature is `{tile, layer, startProbability, probabilityDecrement, ..., propagationTerrain,
  subsequentDF}`. It spreads from a cell to the 4 neighbours with the start probability, which drops by the
  decrement each round. Grass and mud 75/5 (large, ragged); luminescent fungus 60/8; bones 75/23; rubble 45/23;
  foliage 100/33; fungus forest 100/45 (compact).
- Chains: a feature launches another over what it covered (bog = grey fungus → mud → shallow water).
- Four layers with draw priority; grass is blocked by liquid.
- Wreath: deep liquid is ringed by its shallow form within distance 2.
- Auto-generators: count = min((intercept + depth·slope)/100, max). Grass 1000 − 80·depth (max 10) on depths 0–10;
  luminescent fungus from depth 7.
- Area machines with a theme: idyll (grass and ponds), swamp, camp.
- The spreading uses sequential RNG. A stateless version (hashed seeds on a jittered grid, probability falling with
  noisy distance) is [ours] and untested.

### Suitability per species, winner takes the cell (five independent sources)

- Far Cry 5 [read: Carrier, GDC 2018 slides with notes]: abiotic data from the height map (occlusion, flow, slope,
  curvature, illumination, altitude, latitude, wind) plus masks from earlier tools; viability per species = terms
  multiplied or added, plus Perlin noise, minus exclusion masks; the species with most viability wins; priority
  radius tested first. Size follows viability in bands (trees of 40, 30, 20, 10 m). Age = signed distance to the
  edge of the viable area, so tall trees sit in the core. Almost nothing on south faces or on flow lines of steep
  slopes. Plants lean to slope or wind; colour by distance to water; placed entities write litter and a root bump.
  Tool order: terraform → freshwater → cliffs → biomes → points of interest. Offline in Houdini.
- Factorio 2.0 [read: wube/factorio-data trees.lua, decoratives.lua]: tree probability = min(0.45, path cutout,
  min(0, ramp(temperature), ramp(moisture)) − 0.5 + own multi-octave noise ...). Dead trees = 0.2 × max(live) ×
  clamp(1 − small noise). Decoratives subtract a knockout noise of wavelength about 5 tiles to make them patchy.
- Vintage Story [part: vsessentialsmod]: tree accepted if rand ≤ max(0.0025, density²) (the square sharpens forest
  edges; 1 in 400 lone trees); species by normalised distance to an ideal in fertility, rain, temperature, forest
  and height.
- EcoBrush 2017 [part]: vigour = min over temperature, light, moisture and slope of a trapezoid per condition.
- Minecraft [read: misode/mcmeta]: per-chunk placed features with counts switched by a noise threshold; decoration
  seeded from world seed + chunk corner + feature index.
- Ghost Recon Wildlands [read: slides with notes]: derived layers (roughness, crests, wetness, averaged sun, flow
  mask); streams pathfound from hilltops to rivers; "rock will delete vegetation".

### Ranked points: zoom adds things and moves none

- Kopf et al. 2006, recursive Wang tiles [read in full]: every point of a tile carries a rank from dart throwing
  with a shrinking radius, so any prefix is still Poisson-disk; a point exists if its rank is below the local
  target density. Each tile is replaced by n×n scaled tiles of the same set, and the base points are an exact
  subset of the subdivided set. 8 tiles of 2048 points, built offline; code and tile sets published.
- Horizon Zero Dawn [part: van Muijden, GDC 2017, slide text only]: density maps from logic graphs over world
  data; precomputed dither pattern scaled to the footprint; layers of equal footprint share the pattern and take
  disjoint threshold bands; goals "data driven, deterministic, locally stable". No sizes or thresholds in the text.
- For Islands this is what a ladder of zooms needs: the same table paints forest cover from far and single trees
  from near, and a tree stays where it was.

### Landscape rules with numbers

| What | Rule | Source |
| --- | --- | --- |
| Width and depth | w ∝ Q^0.5, d ∝ Q^0.4 (downstream); coefficients not found | Leopold and Maddock 1953, USGS PP 252 [part] |
| Bed in a bend | tan β = K·h/R; K ≈ 7 natural, up to 11 in flumes | [snip] only: tune by eye |
| Pools and riffles | Meander wavelength 7–12 widths, so a riffle every 3.5–6 widths; pools at apices | Leopold and Wolman 1957, USGS PP 282-B [part] |
| Scroll bars | Spacing 0.3–0.5 widths along old courses; relief not found | Strick et al. 2018 [snip] |
| Levees | Concave profile decaying from the bank; h0 ≈ 0.3–0.5 bankfull depth, L ≈ 1–4 widths | shape [part], numbers [ours] |
| Height above nearest drainage | < 5.3 m waterlogged; 5.3–15 m ecotone; > 15 m slope (≥ 7.6 %) or plateau | Rennó et al. 2008 via a 2015 paper [part]; Amazon calibration |
| Savanna tree cover | max cover (%) = 0.14·MAP − 14.2 for 101–650 mm/yr; none below 101; ceiling about 80 % | Sankaran et al. 2005 [read] |
| Banded vegetation | Stripes along contours at 250–750 mm/yr on gentle slopes; observed spacing 70–190 m (trees), 1–40 m (grass); wider when drier; no closed form in the paper | Klausmeier 1999 [read]; a contour-band formula is [ours] |
| Drying sequence | uniform → gaps → labyrinths or stripes → spots → bare | Rietkerk et al. [snip] |
| Treeline | growing-season mean about 6 °C; about 300 m higher on warm aspects | Wikipedia [sum] |
| Patterned ground | circles cm to m; polygons 3–15 m; stripes on 2–7° | Wikipedia [sum] |
| Regular mounds | 3–50 m across, 0.3–2 m high, to 50+ per hectare | Wikipedia [sum] |
| Dune type | one wind: barchan (little sand) or transverse; two: linear; variable: star | Gunn et al. 2022 [part] |
| Beach cusps | spacing ≈ 1.6 × swash length | Coastal Wiki [sum], constant [snip] |
| Repose | dry sand 34°, soil 30–45° | Wikipedia [sum] |

Not found: Ikeda–Parker–Sawai coefficient, width–discharge coefficients (Parker 2007), point bar width, levee
sizes, oxbow fill time, gallery forest width, per-biome tree densities, berm and foredune sizes.

## Proposal (not built)

A pure function `cell(x, y)` in whole world units returning ground type, water depth and object, computed on tiles
fixed to the world. Every pass rolls with a hash of (seed, pass, x, y).

| Layer | Content | From |
| --- | --- | --- |
| 0 Shape | heights, slope, rivers, meanders (exists) | Islands |
| 1 Fine fields | distance to water and height above it, aspect, curvature, accumulated wetness, biome per cell with irregular border | Veloren, HAND, Far Cry 5, DF, CDDA |
| 2 Inside the river | width and depth by discharge, bed by curvature, pools and riffles, width noise, scroll bars, levees | ours, USGS, Veloren |
| 3 Ground type | priority waterfall, about 12 types; colour at three scales | RimWorld, Veloren |
| 4 Cover by suitability | ramps per species, winner takes the cell, patchiness, age by distance to the edge, derived species | Far Cry 5, Factorio, Veloren |
| 5 Ranked objects | fixed rank per candidate point; big suppresses small | Kopf, Horizon |
| 6 Patches and patterns | Brogue-like chained patches; savanna, stripes, mounds, cusps, dunes by biome | Brogue, Klausmeier, Sankaran |
| 7 Authored pieces | villages, ruins, population; later and outside NoiseLab | Qud, CDDA |

Steps, in order: (1) what each cell is, (2) inside the river, (3) small streams, (4) cover and objects,
(5) the cell view of 256×256 cells of 1.19 m, (6) patterns per biome, which can be interleaved from step 4.

Open decisions: the list of cell types (12 proposed); where the code lives (NoiseLab, own files, proposed);
Kopf's published tiles or a hashed jittered grid for ranked points (grid proposed, then measure); which biomes
first (the river plain and a dry one proposed).

Cost: not measured. Layers 1, 3, 4 and 6 are per-pixel formulas (one Burst job by rows). Reference: reading the
ground at 512² takes 10 ms on the PC and 12–14 ms on the S22. Distance to water needs one more pass per tile.

## Step 1, what each cell is: the research that was missing (2026-12-17, later session)

Prototype, not built: `2026-12-17-cell-prototype/` (`proto.py`, `fig.py`, picture `celdas_prototipo.png`). Data from the
probe (jobs `cdump` and `gdump`, added to `2026-12-16-sand-prototype/ClaudeNoiseLabProbe.cs.txt`): six windows of the
test code at 20, 4.9 and 1.2 km, and the tiles of the gullies round them. Everything below is [ours], measured in Python.

**(a) Distance to water and height above it, whatever the window.** Three ways:

| Way | For | Against |
| --- | --- | --- |
| Distance transform of the water of the picture | One code path for every kind of water drawn | Measured: at 1.2 km most windows have no water in them (rivers from 100 m³/s are 1 to 25 km apart), so the nearest water is not in the window |
| Distance to the channels as curves (Veloren) | Exact | Six kinds of water are drawn (rivers, arms, streams, meanders, mouths, lakes), each with its own code |
| **Two sizes** (chosen): far, the level of the water each cell of the gullies drains to; near, a distance transform capped in metres | The tiles of the gullies (cells of 610 m, fixed to the world) already keep where each cell's water goes (`FineTile.dir`, `water`): following it to the first cell with a stream is the HAND of Rennó et al. in one pass, kept with the tile. Near the water, the picture with a margin as wide as the cap gives the same answer in any window | Needs *Gullies* on (else only the near one). A path that leaves the tile's margin (39 km) before meeting water needs a rule: the planet's grid |

- Far: `drain` (level of that water) and the length of the way down, per fine cell; read at the pixels with the curve
  of `GroundReadJob`; height above water = the pixel's height − `drain`. Streams from 1 m³/s (85 cells of rain at
  runoff 1) gave valley floors; from 10 m³/s the mountain window was 38 km from any water.
- Near: capped at 300 m in the prototype. NoiseLab already has an exact transform (`edtF`, `Intersection` in `NoiseLab.cs`).
- Land that gives no water (the dry window, moisture 0) has no streams: its height above water is 1.8 km. Right for a desert.

**(b) Heights in metres, and thresholds of our own.**

- The planet's land (grid of 39 km, test code): mean 0.30 units over the sea, median 0.25, 99 % under 0.81, tallest 1.009.
  Chosen: **1 unit = 8,800 m** (the tallest land is an Everest). The mean is then 2,630 m against the Earth's 840 m:
  the planet is tall on average, so this is a convention, not a calibration.
- With it, the plain of the meanders lies 3.5 m over its river (median, 4.9 km picture; 90 % under 13 m), the plain of the
  large river 2.9 m (90 % under 5 m), the mountain 630 to 850 m. Rennó's 5.3 and 15 m are of the right size here.
- Slopes over 40 m are gentle: plain 0.4° (median), mountain 4.2° (median), 8° (90 %), 11° (99 %). The repose angles of
  the table above (30° and more) never happen. Prototype: gravel from 5°, rock from 7°. To be set by eye.
- The slope must be measured over a fixed length (about 40 m, from the smooth ground), not from pixel to pixel: per pixel,
  gravel was 38 % of the mountain at 1.2 km and 20 % at 4.9 km, because the relief of *Ground* is steeper the closer one looks.

**What the prototype does.** Biome per cell = the package's `BiomeTable.Lookup` with temperature and moisture moved by
noise fixed to the world (600, 150 and 40 m) and by the wetness of low land (moisture + 0.3 × wet × (1 − moisture), wet
falling to 0 at 15 m over the water). Then the waterfall: water (deep from 2 m) → sand (the sand already laid, and a
beach of 25 m) → rock and gravel by slope → mud within 8 m of water → marsh (under 2 m over the water, flatter than 0.6°,
moist) → the cover of the biome, with clearings by its `vegetationDensity`.

**What it showed.**

- The same place gets the same type from two pictures in 96.5–99.6 % of the pixels between 4.9 and 1.2 km, and in
  87–99.6 % between 20 and 4.9 km (the 20 km picture has no relief of *Ground*). A tolerance must be fixed before coding.
- Twelve type colours alone lose the biome: tundra painted as grass is bright green. The cover types need the tint of
  their biome; the mineral ones (sand, gravel, mud, rock) their own colour.
- At 1.2 km there is little to see in a plain: mud banks are one to three pixels wide and there are no bars or old
  courses. That is step 2 (inside the river); the light band of the meanders in today's picture is not in the prototype.
- Round blobs of 600 m show where a single size of noise decides a type. Use more sizes, or the distance to the edge.

**Cost (estimated, not measured):** `drain` per tile of the gullies, one pass over 384² cells, under 2 ms beside the
150–350 ms the tile takes. Near distance: the cover drawn on a picture with margin (768² at 1.2 km for 300 m: 2.25 times
the stamping, the suspect of the 140–200 ms steps) plus the transform, 3–6 ms. Types and colour: one Burst job by rows,
like `GroundDetailJob`, 3–5 ms. A cap of 150 m halves the margin. To be measured on the PC and the S22 when built.

**Built the same day (2026-12-17), and what changed against the prototype.** `NoiseLab.Cells.cs`, `NoiseLab.CellsJob.cs`; changelog entry «NoiseLab cells, step 1».
- The reach of the near distance is 76 m, not 300: no rule reads beyond 40 m, and with 305 m a picture took about twice as long. Raise it when a rule needs it (reeds, gallery forest).
- Noise of three sizes in gradient waves (610, 153, 76 m) in place of the value noise of the prototype; none shorter than eight pixels of the 4.9 km picture.
- Measured in NoiseLab: C# = Burst, a window moved 0 changes. S22: 29 ms for the cells of a 4.9 km picture. PC: 38–65 ms. The estimate above (10–15 ms) was too low: reading the
  ground and drawing the rivers of the margin is most of it.
- Not measured in NoiseLab: the same place from 20 and from 4.9 km (the 20 km picture has no cells).
- Found while making it faster: the 140–200 ms of a step beside a wide river were the old courses of the meanders (99 courses, 129,000 points, most off the picture, painted from the
  weakest), not the width of the brush as supposed.

## Access log

Round one.

- RimWorld: two local reports [read]; rimworldwiki World_generation and Modding_Tutorials/Biomes [sum];
  josh-m/RW-Decompile WildPlantSpawner.cs [sum, old]; Property:Plant_Density and a Ludeon forum post [snip]. The
  decompiled GenStep sources cited in the local report were not reopened.
- Dwarf Fortress: two local reports [read]; DFHack df.region_midmap.xml (lines 1–260) and df.region.xml (three
  ranges) [part]; dwarffortresswiki.org Map_tile, River, Biome, World_generation, Tile: failed, HTTP 429; six
  searches [snip]. No interview by Tarn Adams found.
- Cataclysm DDA: local report [read]; REGION_SETTINGS.md, MAPGEN.md, OVERMAP.md, mapgen_functions.cpp,
  map_scale_constants.h, overmap.cpp (tag 0.G, three ranges), regional_map_settings.json (0.G),
  docs.cataclysmdda.org REGION_SETTINGS [all sum]; a Debian mirror of overmap.cpp failed.
- Tangledeep: local report [read]; public repo MapMasterScript.cs, MapStuff.cs, MapMasterScript_MapGeneration.cs,
  mapgenerator.xml, rooms.xml [read, downloaded and searched].
- Caves of Qud: wiki Modding:Intro_-_Zones_and_Worlds, Zone_Builders, Zone_Procedural_Generation, Worlds,
  Populations, a user sandbox page on zone builders, Zone_tier, World_generation [sum]; a Game Developer article
  [sum, no technical detail]; Bucklew's two GDC 2019 talks: titles only [snip]; the issue tracker asks for login.

Round two.

- Brogue CE (tmewett/BrogueCE): Architect.c, Globals.c, Rogue.h, Grid.c, variants/GlobalsBrogue.c [read].
- Veloren (GitHub mirror): scatter.rs, tree.rs, spot.rs, sim/mod.rs, column.rs, config.rs, util/ [read, in part].
  GitLab, the book and the blog: not tried.
- Factorio (wube/factorio-data): trees.lua at 1.1.110 and master, decoratives.lua at master [read, in part];
  lua-api AutoplaceSpecification and AutoplacePeak [sum]. Friday Facts 200, 258, 390: not tried.
- Minecraft: misode/mcmeta placed_feature JSON files [read]; minecraft.wiki Placed_feature [sum]; yarn javadoc of
  ChunkRandom, a 1.17 snapshot [read].
- Vintage Story (anegostudios/vsessentialsmod): GenVegetationAndPatches.cs, BlockPatch.cs, TreeSupplier.cs [part];
  its wiki page returned 404.
- UnReal World, Ultima Ratio Regum, No Man's Sky talk (McKendrick 2017): not tried.
- Horizon Zero Dawn: guerrilla-games.com GDC 2017 PDF, slide text [part].
- Far Cry 5: media.gdcvault.com ProceduralWorldGeneration.pdf, 145 pages with notes, biome section [read];
  Carrier's post on blog.playstation.com [read]; notes at tools.engineer [sum].
- Ghost Recon Wildlands: the author's PDF, 104 pages with notes [read, relevant slides].
- Papers: Kopf et al. 2006 [read]; Deussen et al. 1998, Gain et al. 2017, Kapp et al. 2020, Cohen et al. 2003,
  Lagae and Dutré 2006 [part]; Hammes 2001: abstract only.
- Landscape: Klausmeier 1999 and Sankaran et al. 2005 [read in full]; USGS PP 252 and 282-B, Gharari et al. 2011,
  a 2015 paper applying Rennó's HAND classes, Crowther et al. 2015, Gunn et al. 2022 [part]; Wikipedia (Meander,
  Riffle-pool sequence, Dune, Barchan, Patterned ground, Patterned vegetation, Mima mounds, Tree line, Angle of
  repose), Coastal Wiki (Beach cusps, Salt marshes), ESRI TPI page [sum]. Failed or paywalled: Adams et al. 2004,
  Filgueira-Rivera 2007, Julien and Anthony, Strick et al. 2018, Johannesson and Parker, Seminara, Parker 2007,
  the Wikipedia page on self-thinning (404). About 25 searches gave only snippets.
