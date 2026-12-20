# Cover and objects: plants and stones one by one (PL-14, step 4)

Date: 2026-12-18. Status: research and prototype; **nothing built**. Design: `planning/active/Hydrology_Module_Design.md` §5c, step 4.
Earlier research this builds on: [`2026-12-17-detail-at-walking-scale.md`](2026-12-17-detail-at-walking-scale.md), sections
«Suitability per species» and «Ranked points» (Far Cry 5, Factorio, Veloren, Vintage Story, Kopf 2006, Horizon). Not repeated here.

## The question

From 4.9 and 1.2 km the ground is flat colour: a forest is a green stain. Step 4 puts things on it one by one (trees, shrubs,
reeds, boulders), so that (a) the same thing is at the same place of the world from any picture and at any zoom, (b) getting
closer adds things and moves none, (c) moving the window changes nothing of what overlaps, (d) Burst and plain C# give the same
bits, and (e) it costs a few milliseconds on the S22.

## What exists (from the earlier note, and what it means here)

- **One pass, no simulation.** Every source places plants with a closed rule per point: a stateless hash of the position against
  a density (Veloren), or a fixed rank per candidate point against a density (Kopf, Horizon). Nobody grows a forest step by step
  for this. So there is no simulation to consider.
- **Which plant:** suitability per species from the fields of the place, the most suitable wins (Far Cry 5, Factorio, Vintage
  Story, EcoBrush).
- **Zoom:** a point carries a fixed rank; it exists where its rank is under the local density (Kopf 2006). A farther picture
  shows only the largest things.

## Three ways to place the points

| Way | How | For | Against |
| --- | --- | --- | --- |
| A. Hash per fixed cell, no jitter | one candidate in the middle of each world cell | cheapest: 1 hash per level | the grid shows (prototype, middle panel of `river12_methods.png`) |
| **B. Jittered grid with rank, three sizes** | one candidate per world cell of 19, 9.5 and 4.8 m, with hashed place, rank and size | pure function of the place; 4 candidates per level and pixel; no data files; the look is natural (right panel) | not true blue noise: two things of neighbouring cells can touch |
| C. Kopf's recursive Wang tiles | 8 tiles of 2,048 ranked points made offline | true Poisson-disk at every density | a data file and its loader, tile borders to check, more code than the look asks for |

**Chosen: B.** The prototype decides: at 2.4 m a pixel the difference between B and true blue noise is not visible, and B needs
no data. If step 5 (cells of 1.19 m, walking) shows clumps, C stays open (D-HZ-12).

## The rule proposed

- **Candidates:** three world grids, of 32, 16 and 8 units (19.1, 9.5 and 4.8 m). Each cell has one candidate: place inside the
  cell, rank in [0, 1), size and a number for its species, all from a hash of (seed, level, cell).
- **Exists:** rank < density of its level at the place. The density comes from the cell type and the fields step 1 already has
  (temperature, moisture, slope, metres over the water it drains to, metres to the water), times a patch noise about 150 m long.
- **Which thing:** suitability per species from the same fields; the most suitable wins.
- **Per pixel, with the pixel's own fields.** A pixel asks the four nearest candidates of each level, largest first, whether one
  covers it and exists *with the fields of this pixel*. So nothing outside the picture is ever read: moving the window cannot
  change a pixel. The price: a crown that crosses the edge of a type is cut there (no crowns over the river, which is welcome;
  at the edge of a clearing, half crowns). For a game, the truth of an object is the rule at its own centre; the picture is the
  same rule read at each pixel.
- **Large over small** by order of drawing. True suppression (no shrub under a tree) needs the large thing's own existence,
  which is outside the pixel: left for step 5, where the zone is computed with a margin.
- **Zoom:** at 1.2 km (2.4 m a pixel) the three levels; at 4.9 km (9.5 m) only the largest, one pixel each. The rank is fixed, so
  what is seen from far is still there from near.
- **Signs (D-HZ-17):** a square shows the sign of an object only when it says something its ground does not (a conifer or a palm
  in forest, a lone tree on grass, a boulder, a cactus); otherwise the sign of the ground, as today.
- **A control, *Cover* (`cv=`):** 0 = nothing, the same bits as today (the 70 reference pictures hold); 0.5 = the densities of
  the table below; 1 = twice.

## Real numbers

Tags: [read] the original was opened and the number read there; [sum] from an automatic summary of the opened page; [snip] only a
search-result snippet; [ours] our arithmetic or choice. Searched by a sub-agent on 2026-12-18.

| What | Number | How it was read |
| --- | --- | --- |
| Tropical moist forest, trees ≥ 10 cm | median about 650 per ha, middle half 450–980 | [read] by eye off a boxplot, Crowther et al. 2015, Fig. 1b |
| Temperate broadleaf forest | median about 390 per ha (200–620); old growth 438 (97–1,835) | [read] Crowther Fig. 1b; [read] Burrascano et al. 2013, Table 3 (mixed thresholds) |
| Boreal forest | median about 800 per ha (450–1,320) | [read] Crowther Fig. 1b |
| Temperate conifer forest | median about 370 per ha (210–580); two old-growth plots 520 and 537 (stems > 5 cm) | [read] Crowther; [read] North et al. 2004 |
| Savanna and woodland (forested plots) | median about 270 per ha (150–420); miombo 255 ± 21 | [read] Crowther; [sum] a 2025 miombo paper |
| Shrubland | chaparral about 10,000 shrubs per ha (one plot); creosote bush 440–960 per ha, 1.8–2.4 m apart | [snip]; [snip] FEIS; [sum] Gearon and Young 2020 |
| Gallery forest | 1,530–1,630 per ha with stems ≥ 5 cm; ≥ 10 cm not found | [sum] |
| Gallery forest, width | one site 80 m in all; "hardly over 100 m a side"; species change at 120 m from the river | [sum], [snip], [sum, abstract] |
| Crown against trunk | open-grown oak: 6.1 m across at 30 cm of trunk, 11.4 m at 60 cm, so about 20 × the trunk; forest crowns are smaller | [sum] Hemery's table after Hemery et al. 2005; the ratio is [ours] |
| Crown against trunk, world | crown radius ∝ D^0.62 and ∝ H^0.70 (498,838 trees); no intercepts in the text | [read] Jucker et al. 2022 (Tallo) |
| Classes by cover (IGBP) | forest > 60 % of trees; woody savanna 30–60 %; savanna 10–30 %; closed shrubland > 60 % of shrubs; open 10–60 %; barren < 10 % | [sum] the MCD12Q1 page |
| Pattern of the trunks | small stems and each species: clustered; the large trees: random to regular under 15 m | [read] North 2004; [snip] Condit et al. 2000; the reading is [ours] |
| Boulders per area | not found. Talus at 28–36°; median blocks of 0.08 to 13 m³ at four sites, larger downslope | [sum] Wegner et al. 2021 |

**Not found:** crown sizes per biome, spacing to the nearest neighbour, boulders per hectare, a general width of gallery forest.

**What it means for the defaults [ours]:**
- The three grids hold at most 27 + 110 + 439 = 576 candidates per hectare (cells of 19.1, 9.5 and 4.8 m). A temperate forest
  (about 390 trees per ha) and a tropical one (about 650) fit; a boreal one (800) and chaparral (10,000 shrubs) do not: the
  smallest level stands for several plants there, or a fourth grid of 2.4 m is added in step 5.
- *Cover* at 0.5 should give about 390 trees per ha in temperate forest, 270 in savanna woodland, and shrubs 2 m apart in dry scrub.
- Gallery trees: within 50 m of the water, by default.
- Crowns: 9–14 m the large, 5–8 m the medium (an oak of 45–70 and of 25–40 cm of trunk by the open-grown rule, an upper bound).
- Large trees placed without clumps and small things in clumps is what the plots show: the patch noise goes on the small levels.
- Boulders: no number; by eye, more and larger at the foot of rock.

## Cost (estimated, to be measured)

- Work per pixel of land: 3 levels × 4 candidates = 12 hashes and a few comparisons, in the job by rows that already paints the
  cells (or one after it): parallel by rows, nothing kept, nothing copied but the picture's own arrays. Nothing in the main thread.
- At 4.9 km only one level: 4 hashes per pixel.
- Expected: PC 2–6 ms and S22 5–15 ms per picture at 1.2 km; a third of that at 4.9 km. Today the cells take 25–28 ms (PC) and
  35 ms (S22). An estimate; the river was estimated at 1–3 ms and came out at 2–7.
- Same bits: only integer hashes, + − × ÷ and comparisons in `double`; no powers.

## Prototype

`2026-12-18-cover-prototype/cover.py`, in Python over types and pictures dumped from the app (probe jobs `big` and `tdump`).
It knows only the type of each cell and the distance to the water, not the climate; densities and colours are ours, by eye.

- `river12_before_after.png`, `plain12_before_after.png`, `steep12_before_after.png`: 1.2 km, before and after.
- `river12_methods.png`: before · way A (the grid shows) · way B.
- `river_zoom.png`: 4.9 km with the largest level only · its middle enlarged · the 1.2 km picture of the same place.

Counted by the prototype in the river window: 14 large, 71 medium and 145 small things per hectare of land.

What it does not show: suitability from climate (it has no climate), signs, the cut of a crown at a type's edge (it draws whole
crowns and removes small things near large ones, which the rule proposed does not do).

## Limits and open points

- Not blue noise (above). Crowns cut at edges. No suppression of small by large.
- The stand of conifers has a hard edge in the prototype (a threshold on one noise); the real rule gets it from suitability.
- The second biome (a dry one with a river, D-HZ-13) has no window chosen yet.

## Access log

Prototype and code: read here. Earlier sources: as logged in `2026-12-17-detail-at-walking-scale.md`.

Numbers, by a sub-agent with web search and fetch:
- Opened and read (PDF pages or extracted text): Crowther et al. 2015 (Nature; Fig. 1b read as an image, by eye), Burrascano et al.
  2013 (Table 3 as an image), Jucker et al. 2022 (Tallo), North et al. 2004. Three of them with `pdftotext` over the PDF the
  fetch tool had saved.
- Automatic summary of the page: Glick et al. 2016, Hemery's blog, Shenkin et al. 2020, the MODIS MCD12Q1 page, FAO FRA, the
  miombo paper (MDPI 2025), two gallery-forest papers, Azihou et al. 2013 (abstract), Wegner et al. 2021, Gearon and Young 2020,
  a University of Washington press note on Condit et al. 2000.
- Search snippet only: Lewis et al. 2013, the chaparral plot, FEIS on creosote bush, Condit et al. 2000, ICMBio and Wikipedia
  on ciliary forest, Yosemite boulders.
- Could not be opened: Condit 2000 (403), Lewis 2013 (verification screen, 403, timeout), Jucker 2017 (403, 503), Bechtold 2003
  and the chaparral report (403), FEIS (403), the IGBP PDF (expired certificate), Azihou 2013 in full (paywall).
- `curl` was tried on five PDFs after the fetch tool failed; all answered 403 or 404, so no number here comes from `curl`.

Links: Crowther https://cdanfort.w3.uvm.edu/csc-reading-group/crowther-nature-2015.pdf · Burrascano
https://uvm.edu/giee/pubpdfs/Burrascano_2013_Forest_Ecology_and_Management.pdf · Tallo https://par.nsf.gov/servlets/purl/10357180 ·
North (northlab.faculty.ucdavis.edu, 2004) · Hemery https://gabrielhemery.com/blog/2011/06/15/how-big-will-this-tree-grow/ ·
MODIS https://developers.google.com/earth-engine/datasets/catalog/MODIS_061_MCD12Q1 · Wegner
https://nhess.copernicus.org/articles/21/1159/2021/ · gallery forests https://pmc.ncbi.nlm.nih.gov/articles/PMC5018118/ .

## As built (2026-12-18, afternoon; before Claudio's test)

`NoiseLab.Cover.cs` and `NoiseLab.CoverJob.cs`; the asking is in `CellJob.Thing`. Decisions D-HZ-12 and D-HZ-27 to 31, as recommended.

- The candidates of a picture are made first, in a table (`CoverPointsJob`, one row of cells per index, one run per level): place,
  rank over its clump noise, size, stand noise and a number to choose with. The noises are read at the candidate's own place, in
  whole units of the world, so that every pixel a thing covers sees the same thing. This was not in the proposal: asking the
  noises per pixel would have cut crowns wherever a clump ends.
- Then every pixel of land asks the four nearest candidates of each level, largest first (`CellJob.Thing`), with its own type,
  temperature, moisture and distance to the water (`CoverRule.Kind`). No candidate reaches farther than 0.65 of its cell.
- Places are `double` and absolute, so the distance from a pixel to a thing is the same number from any window.
- Eight kinds: broadleaf, conifer, palm, riverside tree, shrub, cactus, reeds, boulder. A byte per pixel: kind, level, and
  whether the thing's middle is in this pixel (that is how the summary counts things).
- Signs: a square shows a thing's sign when it says what its ground does not (`SquareThing`); the legend lists the eight.
- Control *Cover* (`cv=`), 0 to 1; it only redraws the picture.

## What was measured (probe, PC; before Claudio's test)

- **With Cover at 0, the 70 reference pictures are identical** (`2026-12-17-stream-prototype/hb_hashes.txt`).
- `cells:` check with Cover at 0.5: plain C# against Burst, 0 of 262,144 cells differ (types, colours and things); moved a
  quarter, 0 types and 0 things or colours change; 14,437 things in the picture.
- Suite 415/415 (13:02, by the bridge).
- Counted per hectare of land with Cover at 0.5 — river window at 1.2 km: 15 large, 72 medium, 155 small (broadleaf 34 %, shrub
  55 %, reeds 9 %, riverside 2 %); plain with marsh: 8, 42, 212; cold grass slope: 0.3, 3.5, 31. A forest window gives about
  240 things per hectare, under the 380 aimed at: marsh and water edges are in the count, and the small level loses to clumps.
- The table of candidates: 0.8–4.5 ms in most pictures; twice it took 31–32 ms (not explained: to measure in the editor and
  on the S22). The asking per pixel is inside «types» and was not measured apart.
- **Not seen in a picture:** palm and cactus (no hot window found yet), and a conifer forest; they are only in the check, whose
  climate is made up. The second, dry biome with a river (D-HZ-13) still has no window.
- At 4.9 km the large trees are a pixel each at 0.6 of their colour over a forest of nearly the same green: they barely show.

## Window finder and what it found (2026-12-18, afternoon)

Asked by Claudio: a way to find windows with given features for the tests. Built as a tool of the probe, not of the app.

- **How:** 32 pictures of 4 views (probe job `cdump`, zoom 4) cover the planet at 1/128 of a view (9.8 km a pixel) with the temperature
  and moisture the cells read, the height and the share of river. `2026-12-18-window-finder/find.py "<condition>" [n]` stitches them and
  lists windows as `x=…;y=…` (the middle of a patch first, the most river first). A picture's code `x`, `y` is its lower left corner in
  views; the close picture is centred at `x + 0.5`, `y + 0.5`. The sweep took about 3 minutes on the PC; each question after it, a second.
  The 39 km grid of the rivers (`riverRain`) does not serve: it is not the moisture the cells read.
- **Checked** with pictures at 1.2 and 4.9 km (Cover 0.5) at the windows it gave:
  - conifer: `x=-12.410;y=-6.590` (69°S, t 0.31): conifer 10 % of the things at 1.2 km, 47 % of the large ones at 4.9 km. Seen in numbers, not by eye.
  - palm: none in three windows of t 0.75–0.76, m 0.44–0.55 (`x=-3.895;y=-0.223`, `x=6.051;y=-0.332`, `x=-4.309;y=-0.879`).
  - cactus: none anywhere.
- **Why (read in the code and the numbers, not yet fixed):**
  1. This planet has no hot desert: 0 of 2,007,045 land pixels with t > 0.75 and m < 0.2. Land temperature: median 0.39, 95 % under 0.69, highest 0.82.
     `CoverRule.Kind` asks t 0.65–0.80 for the palm: its thresholds were set from the Earth, not from this scale.
  2. The dry and warm land there is (t > 0.6, m < 0.2: 0.59 % of the land) is all low, and `CellJob` adds moisture to land under 15 m over
     its water (`WetGain` 0.3, step 1). In the warm row of `BiomeTable` the dry column is Grassland and the next TemperateForest, so a dry
     coast comes out as forest: `x=0.145;y=-3.270` (t 0.61, m 0.00) is forest 100 %. An Atacama coast cannot come out today.
- **Open, for Claudio:** thresholds of palm and cactus on this planet's scale; whether the sea counts as water that wets the land;
  and whether the test planet should have a hot desert (climate sliders), which is a different planet and other reference pictures.

## Step 4b, «que salga Atacama» (2026-12-19): the diagnosis above was wrong in two points

Prototype and pictures: `2026-12-18-atacama-prototype/` (`antes_despues_4b.png`, `prototype.diff`). Decisions D-HZ-32 to 34.

- **The cactus did come out.** In dry coasts without a river (`x=1.684;y=-3.480`, `x=-5.754;y=-3.176`) the ground was grass with 85–93 % of
  cactus before any change. It was not seen because the finder lists the windows with most river first, and beside a large river the
  soil is watered (`Watered`, the *Fertile* control): `x=0.145;y=-3.270` is a river plain, not a dry coast.
- **The sea was not the cause.** A prototype in which land that drains to the sea gains no moisture changed no type in 13 windows.
- **The cause:** flat dry land far from any river came out as forest (`x=0.402;y=-3.324`, t 0.53, m 0.00: forest 100 %, conifers),
  because any stream of the gullies wets all the land under 15 m over it. Built: the gain is 0 where the climate's moisture is under
  0.10 and full from 0.25 (`WetFrom`, `WetFull` in `CellJob`).
- **The palm could not win** at any temperature: with moisture over 0.5 its weight (at most 0.59) was under the broadleaf's (at least 0.6).
- **Chile first for the thresholds:** the Atacama is a cool desert. Cactus from t 0.30–0.40 (was 0.50–0.60), mixed with shrubs; palm from
  t 0.38–0.46 (was 0.65–0.80), in stands where the stand noise is under −0.05 to −0.35, and in a hot climate (t over 0.62–0.72) also in
  the wettest forest. The scale to degrees is ours: t 0.25 = 5 °C (the treeline), t 0.75 = 23 °C.

Measured with the code of the repo (probe, PC, Cover 0.5):

| Window | Before | After |
| --- | --- | --- |
| `x=0.402;y=-3.324` dry interior, 1.2 km | forest 100 %; conifer 34 %, shrub 66 % | grass 100 %; cactus 78 %, shrub 22 % |
| `x=-4.887;y=-3.348` cool desert, 1.2 km | bare 64 %, grass 36 %; conifer 8 %, shrub 66 %, boulder 26 % | same types; cactus 58 %, shrub 16 %, boulder 26 % |
| `x=1.684;y=-3.480` dry coast, 1.2 km | grass 100 %; cactus 93 %, shrub 7 % | grass 100 %; cactus 79 %, shrub 21 % |
| `x=-3.895;y=-0.223` hot and wet, 1.2 / 4.9 km | no palm | palm 7 % of the things / 17 % of the large trees |
| `x=5.141;y=0.156` the river window, 1.2 / 4.9 km | no palm | palm 10 % / 18 % |

- With Cover at 0 the 70 reference pictures are identical. `cells:` check in two windows: plain C# against Burst, 0 of 262,144 cells
  differ; moved a quarter, 0 change (19,320 and 17,588 things). Suite 415/415 (2026-12-19 14:39, by the bridge).
- **Limits:** a cactus is 1–2 m across and a pixel at 1.2 km is 2.4 m: in colour it is a faint dot; it shows in Signs. Nobody has seen
  these on a screen but the agent, in the probe's pictures. A dry window with a river (D-HZ-13) is `x=1.176;y=-2.309`: an oasis, forest
  88 % by the watered soil; the desert beyond it was not looked at.
