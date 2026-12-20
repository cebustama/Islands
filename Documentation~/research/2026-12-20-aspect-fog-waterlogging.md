# Aspect, fog and waterlogging: three fields Chile asks for (PL-14)

Date: 2026-12-20. Status: research, not implementation authority. **Nothing here is built.** Asked by Claudio (2026-12-20):
«investigar, diseñar e implementar orientación de la ladera, niebla y encharcamiento». Chile first
(`2026-12-18-chile-biomes-and-flora.md`).

Searched by three sub-agents with web search and fetch, the same day. Tags: [read] the original text was read; [part] opened, only
part read; [sum] automatic summary of a fetched page; [snip] search-result snippet only; [mem] the model's memory, not checked;
[calc] computed in this session by a script, not a source; [ours] our choice or inference.

## 1. Aspect: which way the slope faces

### What exists

- **Central Chile.** Armesto and Martínez 1978 (four slopes: N, E, W, S): the north-facing slope stands alone at the dry end, with
  summer-deciduous and spiny plants; **south, east and west are alike**; grazing and cutting may have made the north slope drier
  than the sun alone would [snip, abstract]. Badano et al. 2005: equator-facing slopes with spiny shrubs and cacti, pole-facing
  with evergreen sclerophyll trees [sum, abstract]. Species: pole-facing *Cryptocarya alba*, *Lithraea caustica*, *Kageneckia
  oblonga*; north-facing *Colliguaja odorifera*, *Puya*, *Echinopsis chiloensis*; **flats are open like the north slopes** [snip].
  Cover in per cent, and the slope angle from which the contrast shows: not found.
- **The sign flips where cold is the limit.** *Polylepis tarapacana* (queñoa) in south-west Bolivia grows only on the sunny north
  slopes [sum]; in the Argentine altiplano 95 % of the plots were on north aspect, mean slope 21° [snip].
- **Treeline.** «About 300 m higher on warm aspects» (the note of 2026-12-17, from Wikipedia) was **not confirmed**: Paulsen and
  Körner 2001 (Swiss Alps) and Wang et al. 2013 find no effect of exposure [snip]. Leave the treeline alone.
- **Formulas.** McCune and Keon 2002 [read], eq. 3, latitudes 30–60°: Rad = 0.339 + 0.808·cosL·cosS − 0.196·sinL·sinS −
  0.482·cosA·sinS (MJ cm⁻² yr⁻¹, direct beam, no cloud). Heat load folds the aspect about NE–SW; in the south the warmest slope
  faces **north-west** [read, McCune's 2004 supplement]. «Northness» = cos(aspect)·sin(slope) [mem].
- **Games and tools.** Ghost Recon Wildlands uses «sun direction» as one layer of its placement rules [sum]; EcoBrush (Gain et al.
  2017) keeps monthly sunlight maps [snip]. Far Cry 5's illumination map: not confirmed in this round (it is [read] in the note of
  2026-12-17). Nothing found for Horizon, Veloren, Gaea or World Machine.

### Real numbers

Direct radiation of the year over that of flat ground, hourly integration without atmosphere [calc, `rad.py` of the sub-agent]:

| Latitude | Slope | Facing the equator | Facing the pole | East |
| --- | --- | --- | --- | --- |
| 33° | 5° | +4.6 % | −5.3 % | −0.1 % |
| 33° | 10° | +8.5 % | −11.2 % | −0.5 % |
| 33° | 20° | +13.8 % | −24.7 % | −1.9 % |
| 50° | 10° | +15.2 % | −17.3 % | +0.1 % |
| 50° | 20° | +27.3 % | −34.4 % | +0.2 % |
| 20° | 20° | +5.5 % | −16.8 % | −2.7 % |
| 0° | 20° | −5.7 % | −5.7 % | −2.8 % |

East and west get what flat ground gets, which agrees with Armesto. Degrees or evaporation per point of radiation: not found.

### Three ways

| Way | For | Against |
| --- | --- | --- |
| McCune and Keon eq. 3 | Published, fitted to tables | Valid for 30–60° only; three terms more than needed |
| Northness (the component of the normal towards the pole) | One product | Knows nothing of the latitude: the same at the equator and at 50° |
| **Noon sun of the equinox against the normal** (chosen): sun = (1 + g·tanφ) / √(1 + gx² + gy²), g the rise towards the pole | Only + − × ÷ √ per pixel; tanφ once per row, in C#, so Burst and plain C# read the same number; fades to nothing at the equator by itself | Overshoots the integration by 15–20 % at 33° (0.85·tanφ matches) [calc]; clear sky, no shadow of other hills |

### Limits

Our land is gentle: the slope over 38 m has a median of 4° in a mountain and 99 % under 11° (step 1). At 33° that is ±5 % of sun:
real and weak. **A gain over 1 is a choice of look, not physics**, and must be said so. The effect goes to the moisture (less on
the sunny side) and to the temperature (more), never to one «goodness»: in central Chile the sunny side is poorer, in the altiplano
richer.

## 2. Fog: the camanchaca

### What exists

- **The law of the cloud deck.** Garreaud et al. 2008 [read]: the base of the inversion falls from about 1,100 m at 22°S to about
  450 m at 33°S; the cloud base follows it, so the deck stays about 200 m thick. **Fog oases exist only where the coastal hills
  reach the cloud base, on the side of the sea.** Between 30° and 26°S there is a gap because no coastal hill is tall enough.
- **Tarapacá, 20–21°S.** Cereceda et al. 2008 [read]: cloud base 652 ± 80 m, top 960 ± 130 m; best catch at 750–850 m; under 450 m
  nothing worth counting. Low cloud in August: 60–85 % of the time over the cliff, 20–50 % over the coastal range, 15 % at 50 km
  inland; in January the belt is gone. Fog goes inland by corridors, 12 km at Cerro Guatalaya.
- **How much water.** Alto Patache (850 m, 3.5 km from the sea): 7.0 L/m² a day, with under 1 mm of rain a year. Cerro Guatalaya
  (12 km inland): 0.8. Falda Verde (600 m): 1.46 [all read]. El Tofo: about 3 [snip]. Fray Jorge: fog adds at least 200–400 mm a
  year to 147 mm of rain [sum]; forest from 500 m to the ridge, within 10 km of the sea, in patches of 0.1–22 ha [read].
- **Plants.** Alto Patache [read]: 300–700 m, herbs of El Niño years only; 700–800 m, lichens, shrubs and cacti; about 800 m,
  *Eulychnia iquiquensis* on the steep slopes with most fog. *Tillandsia landbeckii*: fields at 900–1,200 m, at the top of the
  band and inland [read]; bands across the wind, on slopes of 5.5–12.5°, cover 24 % on average [snip]. Spacing of the bands: not
  found. Lomas cover under 2 % of the coastal desert [sum].
- **Elsewhere, the same rule** (windward slopes inside a cloud band): lomas of Peru at 200–1,000 m [sum]; Namib, 100–700 m and to
  80 km inland; Canaries, laurisilva at 500–1,500 m on the north-east side; Dhofar [all snip].
- **Games and tools: none found** that keeps fog or a cloud band as a field for the plants.

### What it needs, as rules

A cold sea under warm sinking air (the inversion); a deck some 200 m thick under it; relief that reaches the cloud base within
10–15 km of the shore, facing the wind; and a dry climate, so that the fog is the water there is.

### Three ways

| Way | For | Against |
| --- | --- | --- |
| A field of the planet only (9.8 or 39 km) | Cheap, kept with the planet | The band is 300–600 m of altitude: a cell of 9.8 km cannot hold it |
| All in the cell | No new field | A cell does not know where the sea is beyond 76 m, nor how cold it is |
| **Two sizes** (chosen): the planet says *how much fog could be* here (cold sea near, the wind from it, the latitude of the dry belt) and *which way the sea lies*; the cell says *whether it is in the band* (its altitude) and *whether it faces the sea* (its slope) | Each part where its data are; a formula, no steps; kept with the planet's climate | A new field of the planet with its key; a corridor in the hills is not modelled |

Sketch [ours, from the sub-agent's proposal]: top = 1,100 − 59·(|lat| − 22) m, held in 450–1,200 (59 m per degree is fitted to
Garreaud's two ends); base = top − 250; fog = band(altitude) × facing × could-be. The gain in moisture, from Fray Jorge: 1.5 to
2.5 times the rain of the place.

### Limits, and what the planet has

Measured on the test planet (the sweep of 9.8 km, `planet.py`): land with climate moisture under 0.2 within 50 km of the sea is
**0.38 % of the land**, and at 200–1,000 m of altitude 0.24 %, at latitudes 23–34°. Fog would show in very few places, as on the
Earth (lomas: under 2 % of the coastal desert). Whether the cold of the sea reaches those coasts on this planet is not looked at yet.

## 3. Waterlogging: ground that does not drain

### What exists

| Type | Where | Climate | Shape | Fed by |
| --- | --- | --- | --- | --- |
| Magellanic cushion bog (*Donatia*, *Astelia*) | south of 48°S, outer coast; sites under 300 m | to 10,000 mm; mean about 6 °C, cool summers [read, Kleinebecker 2007] | a blanket over hillsides and hollows [snip] | rain |
| *Sphagnum* raised bog | under 100 km east of the above [read] | 500–1,500 mm [snip]; winter frost | domes in basins, peat over 1 m [read] | rain |
| Mallín (fen of the steppe) | east again, under 500 mm [read] | 150–300 mm [snip] | low points; a few to hundreds of ha; 3.5 % of the land [snip] | groundwater |
| Bofedal and vega | 18.5–31°S, 3,200 to near 5,000 m [read, Squeo 2006] | 50–250 mm; evaporation five times the rain [read] | along steep valley floors, km long and **tens of metres wide**; behind moraines, to a few hundred metres; cover over 70 % against under 22 % around [read] | groundwater, thaw |
| Ñadi | 38–43°S, central valley [sum] | not found | flat; an iron pan («fierrillo») holds the winter rain [sum] | rain on the pan |
| Pomponal, hualve | Chiloé; Coquimbo to Puerto Montt | — | forest burnt or cut on soil that drains badly; swamp forest in hollows [snip] | rain |

- **A closed rule for the rain-fed bog.** PeatStash (Gallego-Sala et al. 2016, after Gallego-Sala and Prentice 2013) [read]: mean
  of the year over −1 °C, **warmest month under 14.5 °C, and rain over 2.1 times the evaporation it could have**. Only rain and
  temperature. Blanket bog is about 0.1 % of the Earth's land and 6 % of the United Kingdom [read].
- Not confirmed: Lindsay 1988 (1,000 mm, 160 wet days), the steepest slope that carries blanket peat (20–25° is [mem]), and the
  classes of height over the nearest drainage (5.3 and 15 m, [mem] here and [part] in the note of 2026-12-17). Zoige (Tibet):
  slope under 2° [snip].
- **The groundwater kind cannot come from the climate:** the dry puna has rain at 0.2 of its evaporation and carries peat [read].
  What places it: valley floors, hollows, springs, small streams.
- **Games.** Dwarf Fortress: a field of *drainage* of its own; marsh and swamp where drainage is 0–32 of 100 and rain is medium or
  high [snip]. RimWorld: swamp from «swampiness» 0.5 and rain of 600 mm [sum]. Minecraft: flat, near sea level, wet [sum].

### Three ways

| Way | For | Against |
| --- | --- | --- |
| Wetness index, ln(area upslope / slope) | The hydrologists' standard | No threshold holds across map sizes [snip]; the area upslope exists only on the 610 m grid |
| A drainage field of noise alone (Dwarf Fortress) | One line | Blind to the land: bog on a ridge |
| **Climate envelope × slope × a noise of drainage, and for the dry kind the valley floor** (chosen) | Uses what a cell has (moisture, temperature, slope, height over its water, distance to water); the published envelope gives the thresholds | Our moisture and temperature must be mapped to «rain over 2.1 times evaporation» and to 14.5 °C: ours; the reach of 76 m leaves out the basins of some hundred metres |

### What the planet has

Measured (`planet.py`, 9.8 km): cool and wet land (moisture from 0.6, t 0.25–0.40) is 4.3 % of the land, and with moisture from
0.75, 2.0 %; high dry land (moisture under 0.25, over 3,000 m) is 21 %, median t 0.27. Both kinds have room.

## Cost (estimated, to be measured)

- **Aspect:** one product and one division per pixel of land inside `CellJob`, with `gx`, `gy` it already has; one number per row
  (tanφ) passed in. Under 1 ms at 512². Nothing kept, nothing copied.
- **Waterlogging:** one more wave of noise per pixel and a few comparisons, inside `CellJob`. About 1 ms (a wave is the dear part:
  the job reads six today).
- **Fog:** on the planet, one pass over the grid, once, kept with the climate and with its key (about the cost of the climate
  sweep, tens of ms, off the pictures); per picture, one read of the planet as `NearClimate` does (three today, some ms), and per
  pixel a ramp and a product.
- Today the cells of a picture take 31–33 ms on the PC and 48 ms on the S22: expected under 2 ms more for the first two.

## Access log

**Aspect.** Read: McCune and Keon 2002 and the 2004 supplement (saved by the fetch tool, read as files). Summary: Badano et al.
2005 (abstract), McCune's errata page, a paper on *Polylepis* (PMC4023064), an article on Wildlands. Snippet: Armesto and Martínez
1978, species lists, Daniels and Veblen 2003, Paulsen and Körner 2001, Wang 2013, EcoBrush, Far Cry 5. Failed: Badano's PDF (bot
check), Buffo 1972 (403), EcoBrush PDF (timeout), repositorio-az.uc.cl (no DNS). No `curl`; one script, `rad.py`.

**Fog.** Read: Cereceda et al. 2008 (whole), Garreaud et al. 2008 (introduction, sections 2–3, table 1), Larraín et al. on Falda
Verde (abstract, results). The three PDFs were saved by the fetch tool and their text taken out with `pdftotext`; no `curl`.
Summary: an ACP paper on Alto Patache, Frontiers in Plant Science 2015 (Fray Jorge), Wikipedia «Lomas». Snippet: El Tofo, the
*Tillandsia* review, Rundel 1997, Borthagaray 2010, Namib, Canaries, Dhofar, redwoods. Failed: del-Val 2006 and Rundel 1991 (403),
a Springer paper (login), two PMC pages (browser check). Not opened: Pinto 2006, Westbeld 2009, Latorre 2011, Muñoz 2016.

**Waterlogging.** Read (PDF pages saved by the fetch tool): Kleinebecker et al. 2007 (pp. 363–368 of 20), Squeo et al. 2006
(pp. 245–252), Gallego-Sala et al. 2016 (pp. 129–131), the summary of Kleinebecker's thesis. Summary: Wikipedia (Ñadi, Magellanic
moorland), an abstract on ñadis, RimWorld and Minecraft wikis. Snippet: Mazzoni and Rabassa 2013, Chimner 2011, Díaz 2008,
Gerding, Dwarf Fortress tables, Zoige. Failed: the Dwarf Fortress wiki (429, five times), Gerding (403), Díaz 2008 (503, 403),
Chimner 2011 (timeout), the Flow Country PDF (too large). Never opened: Pisano, Arroyo 2005, Nobre 2011, Rennó 2008, Lindsay 1988.
No `curl`.

## Aspect as built (2026-12-20, morning; before Claudio's test)

Code: `NoiseLab.Cells.cs` (the control *Aspect*, key `as=` of a code, `SunTangents`), `NoiseLab.CellsJob.cs` (the sun of the slope,
inside `CellJob`), `NoiseLab.CoverJob.cs` and `NoiseLab.Cover.cs` (a ninth thing, the puya). App 0.14.5.

- **The rule.** sun = (1 + rise to the north × 0.85 tan latitude) / √(1 + gx² + gy²) − 1, with the slope the cells already had
  (over the smooth ground of 38 m). The tangent is worked out once per row of the picture, in C#, from the row's own place, and
  capped at 60°. The moisture of the climate loses 0.6 of it and the temperature gains 0.2 of it; it counts ±0.4 at most (a
  band of moisture nearly whole, and 0.08 of temperature, some 3 °C on our scale). **All of these numbers are ours.**
- **The control.** 0 = off; 0.5 = what the sun gives; from there to 1, up to five times. Over 0.5 it is a look, not physics.
- **The puya** (small things only): on sunny slopes (from 0.02–0.10 of sun), t 0.35–0.45 to 0.62–0.72, moisture of the climate
  0.05–0.15 to 0.40–0.50, not in forest. With *Aspect* at 0 there is none.

Measured (probe, PC, Cover 0.5):

- With *Aspect* at 0 the 70 reference pictures are identical, before and after the change. Suite: see the changelog.
- `cells:` check in two windows: plain C# against Burst, 0 of 262,144 cells differ; moved a quarter, 0 change. A picture moved
  128 pixels east, 128 north, and 96 west with 160 north, at 4.9 and 1.2 km with *Aspect* 0.75: 0 types and 0 colours differ.
- Types in Burst: 9–11 ms for a 4.9 km picture (the whole of the cells 26–27 ms): no cost that shows.

| Window, 4.9 km | *Aspect* 0 | *Aspect* 0.75 |
| --- | --- | --- |
| `x=14.621;y=2.879` (38°N, t 0.47, m 0.50) | scrub 70 %, forest 2 % | scrub 35 %, forest 36 % |
| `x=-1.355;y=2.824` (37°N) | scrub 71 %, forest 0 % | scrub 41 %, forest 30 % |
| `x=-11.363;y=-3.574` (35°S) | scrub 48 %, forest 52 % | scrub 16 %, forest 84 % |
| `x=-11.512;y=-3.668` (36°S), *Aspect* 1 | scrub 92 % | bare 56 %, grass 15 %, scrub 21 % |
| `x=-14.547;y=5.453` (61°N, steep), *Aspect* 0.5 / 1 | grass 77 %, snow 0 % | snow 9 % / 41 % |

At 1.2 km with *Aspect* 0.75: puya 5 % of the things in the first window, 84 % in `x=-11.512;y=-3.668` (one sunny hillside), 4 %
in `x=-11.363;y=-3.574`; none in the dry interior nor in the cool desert (too dry: cactus).

**Limits.** With *Aspect* at 0.5 next to nothing changes in most windows: the land is gentle. On gentle land the edge between
forest and scrub still follows the noise more than the relief. A window of 1.2 km is often one hillside, and changes whole.
The biome table has bands of 0.25: a sunny slope of scrub falls to bare desert at once, where central Chile has scrub with
cactus. In the cold, the shady side turns to snow (61°N) with the control high. No shadow of one hill on another. Seen by the
agent only, in the probe's pictures.

## Waterlogging as built (2026-12-20, morning; before Claudio's test)

Code: `NoiseLab.CellsJob.cs` (a thirteenth type of cell, *bog*, and the two rules), `NoiseLab.Cells.cs` (the control
*Waterlogging*, key `wl=`; colour, sign «tufts», name), `NoiseLab.CoverJob.cs` (what stands on a bog: low shrubs and a few small
conifers, for the ciprés de las Guaitecas).

- **Bog, fed by rain.** Only where the ground would be bare, grass, scrub or forest. wet = ramp of the climate's moisture
  0.60–0.75; cool = t over 0.08–0.14 and under 0.36–0.44 (PeatStash's −1 °C and 14.5 °C of the warmest month, on our scale: ours);
  flat = slope under 2° at the dry end and 5° at the wettest; drains = a noise of 2.4 km and 610 m. Bog where
  wet × cool × flat × (0.1 + 1.4 × drains) × twice the control is over 0.5.
- **Wet meadow, fed by the ground** (bofedal, vega, mallín): it is the marsh of before, in a dry (moisture under 0.30) and cool
  (t under 0.45) climate, on slopes under 6°, where the ground is a hollow: 0.3 m or more under the mean of four points 76 m away
  (the reach the cells already read), less where it drains badly. Also beside a stream, under 1.5 m over it and within 15–60 m.
- **Changed against the first version:** the meadow asked for a stream, and in the high dry land of this planet no window had
  one: the rule could not come out. The hollow was measured on two such windows (5 % of their land is 0.3 m or more under its
  surroundings). The first weight of the drainage (0.4 + 0.8) gave bog in 98 % of a window; the noise stays within 0.25–0.75.

Measured (probe, PC, Cover 0.5, *Waterlogging* 0.5 unless said):

| Window, 4.9 km | Off | On |
| --- | --- | --- |
| `x=-12.496;y=-6.168` (64°S, cool, wet) | forest | bog 87 %, forest 13 % |
| `x=-16.480;y=5.223` (64°N) | forest | bog 84 %, forest 15 % |
| `x=-14.941;y=-7.355` (77°S, a marsh plain) | marsh 75 %, forest 24 % | marsh 75 %, bog 24 % |
| `x=-1.871;y=0.949` (16°N, 3,700 m, dry) | gravel 56 %, scrub 42 % | marsh 2 % (4 % with the control at 1); at 1.2 km, 8 % |
| `x=-1.684;y=-1.848` (15°S, 3,900 m) | no marsh | marsh 3 %, in strips along the valley floors |
| `x=-10.926;y=-3.988` (39°S, 2,700 m, m 0.08) | scrub 100 % | marsh 4 % (11 % at 1) |

- With the three controls at 0, the 70 reference pictures are identical. Suite 415/415 (06:14, by the bridge).
- `cells:` check (it turns *Aspect* and *Waterlogging* on): plain C# against Burst, 0 of 262,144 cells differ, in two windows;
  moved a quarter, 0 change. A picture moved east, north and diagonally at 4.9 and 1.2 km, in three windows with the controls
  on: 0 types and 0 colours differ. Types in Burst: 9–11 ms, as before.
- **A false alarm:** in `x=-4.738;y=-8.215` every pixel changed when moved, with the controls off too: y under −8 is beyond the
  pole and the view is clamped. Not a window; do not use it.

**Limits.** The moisture a close picture reads is not the planet sweep's: four «wet» windows of the finder had 0.29–0.39 close up
and gave no bog. So the share of the planet that is bog is not known. Flat and very wet, it is a blanket: 87–99 % of a window.
The meadow has reeds for plants: the cushions of a bofedal are a form that is missing. Ñadi, hualve and pomponal are not made.
The hollow is read on the smooth ground, 76 m to each side: basins wider than some 300 m are not seen as hollows. Seen by the
agent only, in the probe's pictures.

## Fog as built (2026-12-20, morning; before Claudio's test)

Code: `NoiseLab.Cells.cs` (the control *Fog*, key `fg=`; `EnsureFog`, the field of the planet; `FogTops`), `NoiseLab.CellsJob.cs`
(the band and the facing, inside `CellJob`), `NoiseLab.Rivers.cs` (`RiverSeaAnomaly`, the lines `RiverClimate` had, as a method).

- **On the planet** (grid of 39 km, once, kept with the key of the climate and the sea level; plain C#, a loop over 524,288
  cells): a cell of land beside sea colder than its latitude's keeps the way to that sea, as long as the fog it could have: the
  coldest of its eight neighbours over 3 °C (ours), times a belt of latitude, 4–12° to 33–40° (ours, from the lomas of Peru at
  5°S to Santa Inés at 32°S). Currents off: no fog. The wind is not asked: the way to the sea stands for it.
- **In a picture:** the two numbers are read from the planet as its climate is (two reads more, only with *Fog* over 0).
- **In a cell:** the top of the deck by the latitude of its row, 1,100 − 59 × (latitude − 22) m within 450–1,200 (the two ends
  are Garreaud's, the line is ours); in the band from 400 m under the top to 150 m over it, in full from 200 m under; a slope
  that faces the sea in full, flat ground 0.35 of it; what the planet gives counts twice, so the first 20 km from the coast have
  it all. The fog gives up to 0.45 of the moisture the place lacks, to the ground only: the cactus reads the climate's.

Measured (probe, PC, Cover 0.5, *Fog* 0.5):

- The planet: 1,396 cells of land with half the fog or more, at latitudes 14–34° (10 to 90 % of them). On the sweep of 9.8 km:
  land with fog is 0.98 % of the land; in the band too, 0.25 %; and dry too (moisture under 0.2), **0.08 %**.
- Eight dry windows with fog and relief in the band, 4.9 km: forest 0 % without fog in all; with it, 38 %, 91 %, 61 %, 45 %,
  44 % and 2 % in six, and none in two (flat, or under the band). `x=5.301;y=-3.160` (30°S, 490 m, top of the deck 630 m):
  grass 100 % → grass 62 %, forest 38 %; at 1.2 km, forest 24 %, with conifers, palms, shrubs and cactus.
- With the three controls at 0 the 70 reference pictures are identical. Suite 415/415 (06:29, by the bridge).
- `cells:` check (it turns the three controls on, with all the fog from a sea to the west): plain C# against Burst, 0 of
  262,144 cells differ; moved a quarter, 0 change. The fog window moved east, north and diagonally, 4.9 and 1.2 km: 0 types and 0
  colours differ. Types in Burst 10 ms. The cost of the planet's field was not timed.

**Limits.** In the warm row of the table of biomes the step after the dry one is forest: the fog makes woods, as Fray Jorge, not
the low lomas of the north; tillandsia and the plants of the lomas are forms that are missing. The edges of the band are level
lines, and show as straight edges. With the control at 0.5 a flat place gets too little to change. No corridors inland, no
season. The planet's field is not Burst (it runs once). The first search of windows was wrong (the planet's grid starts at
x = 0, the sweep at −16): a rolled array. Seen by the agent only, in the probe's pictures.
