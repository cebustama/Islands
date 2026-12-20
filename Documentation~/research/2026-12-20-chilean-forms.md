# The forms Chile asks for: tussock, cushion, bamboo, tillandsia, nalca, and the swamp forest (2026-12-20)

Chosen by Claudio (2026-12-20) among the next steps of PL-14. The nine things of step 4 stood for too few plants of Chile
([`2026-12-18-chile-biomes-and-flora.md`](2026-12-18-chile-biomes-and-flora.md), «Missing forms»). Sample only: `NoiseLab.CoverJob.cs` (the rules),
`NoiseLab.CellsJob.cs` (the fog and the band, given to the rule), `NoiseLab.Cover.cs` (names, colours, signs), `NoiseLab.Cells.cs` (a cushion says
nothing on a bog). No new control and no new type of ground: with *Cover* at 0 every picture has the bits it had.

Tags: [read] in the source; [sum] the fetch tool's automatic summary; [snip] a search snippet; [mem] memory; [ours].

## 1. Real numbers

| Form | Size | Cover, pattern | Where |
| --- | --- | --- | --- |
| Tussock: paja brava (*Festuca orthophylla*), coirón (*F. gracillima*, *F. pallescens*) | 20–50 cm tall, to 1 m [read; sum]; *F. pallescens* to 80 cm [snip] | 15 % of the ground; 20–23 % on sandy slopes that face the pole, 2 % on rocky ones that face the sun; all plants 35 % [read, Lambrinos et al. 2006, Parinacota, 4,400 m, 321 mm] | puna 3,600–4,680 m [snip]; steppe of Magallanes: not found |
| Cushion: llareta (*Azorella compacta*) | 3–4 m across, to 6 [snip; sum] | 10 % on rocky slopes that face the sun, 3 % on those that face the pole, none on sand [read, same]; half of them below a boulder [snip, Kleier & Rundel 2004] | 3,200–5,250 m [sum]; grows 1.4 mm–2 cm a year, hundreds to thousands of years old [snip] |
| Cushions of a bofedal (*Oxychloe*, *Patosia*, *Distichia*) | not found | over 70 % of the ground, with pools, lawns and hummocks [read, Squeo et al. 2006] | 18.5–31°S, 3,200 to near 5,000 m; strips tens of metres wide along valley floors, basins to a few hundred [read] |
| Bamboo: quila (*Chusquea quila*), colihue (*C. culeou*) | canes to 6 m [sum] | pure stands under the forest (quilantales) [sum]; canes per m², size of a clump: not found | quila under 500 m, colihue over [snip]; flowers and dies every 10–30 years (quila), to 60 (colihue) [sum] |
| *Tillandsia landbeckii* | groups to 0.5 m tall [sum]; living band 0.3–0.4 m [snip, garbled] | bands across the wind of the fog, not across the slope (correlation 0.98 with the wind, 0.1 with the slope) [read, Hidalgo-Ogalde et al. 2024]; 8–10 m of bare ground between bands [snip] | 18°20'–21°25'S, 800–1,250 m, 3–45 km from the sea, rain under 25 mm [sum; read] |
| Nalca (*Gunnera tinctoria*) | to 2 m tall, leaves of 1–1.5 m [sum, GISD] | dense colonies [sum] | stream banks, coastal cliffs, wet ground; Coquimbo to Magallanes [snip] |
| Hualve (swamp forest of pitra and temu) | one layer of trees under 20 m [read, Tiznado-Granzotto 2022, one plot] | 4,422 poles per hectare [read] | 30°–41°28'S, hollows flooded in winter [read] |
| Ñadi, pomponal | — | — | soils over an iron pan, 38–43°S [sum]; moss on forest burnt or cut, Chiloé [read, Díaz et al. 2008]. **Not made** |

## 2. Ways compared

| Way | For | Against |
| --- | --- | --- |
| **A. New kinds in the rule of the things (`CoverRule.Kind`). Chosen.** | No new array, no new control; a byte of a thing holds 15 kinds and 9 were used; the same bits with *Cover* at 0 | A form is at most a pixel or a small disc at 1.2 km, and none shows at 4.9 km but the trees of the swamp forest |
| B. New types of ground (coironal, llaretal, quilantal) | Seen at 4.9 km and with signs | Touches the types, their colours and every check; a tussock field is still grass |
| C. Patterns per biome (step 6): rings, stripes, mosaics as fields | The banding of the tillandsia done properly | A step of its own; only the bands are done here, as a stripe of the grid |

## 3. The rules as built (all thresholds ours, on this planet's climate)

This planet's high dry land has t 0.35–0.43 (some 9–11 °C on our scale) and moisture under 0.20: milder than the puna. A rule with
the Earth's 0–5 °C would never come out (the rule learned on 2026-12-18), so «puna» is t under 0.40–0.46 and moisture under 0.30–0.40.

- **Tussock** (small): on bare, grass and scrub, where t is under 0.40–0.46 and the moisture 0.03–0.10 to 0.45–0.55; half as likely on a slope
  that faces the sun. It exists in up to 0.55 of the cells of 4.8 m (a fifth of the ground on the Earth; a pixel each here).
- **Cushion.** Llareta (medium, 2.5–5 m): on rock and gravel of the puna, on the slopes that face the sun; a few on flat rock, so that it is
  there with *Aspect* at 0; nearly none on the slopes that face the pole. Bofedal: on a marsh with moisture under 0.30 and t under 0.45 (the
  climate the wet meadow asks for), three small cells in four are cushions and one stays reeds. Bog: its small things are cushions (they were shrubs).
- **Bamboo** (small, a clump of 3–5 m): under a forest with moisture over 0.55–0.70 and t 0.28–0.34 to 0.52–0.60, away from the stands of conifers
  (the same noise of 610 m, the other sign): in patches that fill the understory.
- **Tillandsia** (small): where the fog a slope can get is over 0.15 (in full at 0.40) and the climate's moisture is under 0.20, not in a forest,
  and only on a band: 4.8 m wide every 19 m, north to south and one in eight oblique, since the fog comes from the west. Twice the spacing and
  ten times the width of the Earth's, to be seen at 2.4 m a pixel (D-HZ-38). With *Fog* at 0, none.
- **Nalca** (small): within 12 m of water, moisture over 0.40–0.55, t 0.22–0.28 to 0.52–0.60; also by the streams of a bog.
- **Swamp forest** (hualve; riverside trees, large and medium): on a marsh with moisture over 0.50–0.60 and t 0.30–0.36 to 0.55–0.62, in stands
  (the noise of the conifers), up to 0.30 of the large cells and 0.55 of the medium ones. The only one seen at 4.9 km.

## 4. Cost

Nothing new is kept or copied. `CoverRule.Kind` gets two more values per call (the fog of the pixel, already computed, and the band: two
floors, a shift and a mask per candidate asked). Expected: under 1 ms more in the types.

## 5. What was measured (2026-12-20, probe, PC, Cover 0.5, Aspect 0.75, Waterlogging 0.5, Fog 0.5)

Things whose middle is in a 1.2 km picture, before → after:

| Window | Ground | Before | After |
| --- | --- | --- | --- |
| `x=-1.871;y=0.949` (16°N, t 0.41, m 0.15) | scrub 79 %, gravel 12 %, marsh 8 % | shrub 83 %, reeds 9 % | tussock 59 %, shrub 21 %, cushion 11 %, reeds 2 % |
| `x=-1.684;y=-1.848` (15°S, t 0.43, m 0.17) | bare 64 %, rock 18 %, gravel 16 % | boulder 84 % | boulder 62 %, tussock 19 %, cushion 10 % |
| `x=-10.926;y=-3.988` (39°S, t 0.35, m 0.08) | scrub 100 % | shrub 97 % | tussock 90 %, shrub 7 % |
| `x=-10.301;y=-4.480` (45°S, t 0.16, m 0.14) | grass 100 % | — | tussock 98 % |
| `x=-12.496;y=-6.168` (64°S) | bog 87 % | shrub 95 % | cushion 95 % |
| `x=-4.277;y=-6.699` (70°S, t 0.40, m 0.82) | forest 62 %, bog 38 % | — | broadleaf 29 %, shrub 29 %, bamboo 25 %, cushion 16 % |
| `x=5.301;y=-3.160` (30°S, fog) | grass 69 %, forest 31 % | shrub 57 %, palm 18 %, cactus 16 % | shrub 39 %, tillandsia 34 %, palm 12 % |
| `x=-14.941;y=-7.355` (77°S, a marsh plain) | marsh 91 % | reeds 94 %; 0.8 large per hectare | reeds 87 %, riverside tree 11 %; 3.8 large per hectare (2.9 at 4.9 km, 0.4 before) |
| `x=14.621;y=2.879` (38°N) | scrub, gravel, forest | — | 271 nalcas of 32,867 things, by the stream |

- **Unchanged** (same summary): the palm grove, the river of always, the dry coast, the dry interior, the oasis, the puya window, and every
  4.9 km picture but the marshes of 77°S, 69°S and 64°N.
- Picture moved east, north and diagonally at 1.2 km, four windows: 0 types and 0 colours differ. `cells:` check, four windows: plain C#
  against Burst, 0 of 262,144 cells differ; moved a quarter, 0 change. Types in Burst 10–12 ms (9–11 before).
- Suite 415/415 (12:54, by the bridge, with this code).
- **First versions that did not come out:** the llareta (a threshold of 0.55 that the puna of this planet, at t 0.43, could not pass: 0.3
  now) and the nalca (it asked for moisture over 0.50 and t over 0.27, and the windows with a stream were drier or a bog).

## 5b. Second version, the same day (asked by Claudio after the first battery)

The llareta hardly showed, the tussock was lost on its ground, the swamp forest was a few dots, and the nalca was under 1 % of the things:
Claudio remembers the Carretera Austral full of them, and very large. Why there [mem, but the habitat, which GISD gives in its summary]: it is a
pioneer of wet, broken ground (landslides, talus, road cuts, banks), it feeds itself nitrogen through a cyanobacterium (*Nostoc*), and the road
is one long cut on steep slopes under 2,000–4,000 mm of rain. Why few here: the rule asked for water within 12 m, made only small things, and
the land has no broken ground.

- **Nalca:** also a medium thing (a colony of 3.6–6 m); within 30 m of water; and on all gravel and rock (the steep ground: it stands for the
  landslides the land does not have) of a cool and rainy climate. Up to 0.5 of the medium cells and 0.75 of the small ones.
- **Llareta:** large ones of 3.6–6.6 m (always a disc at 1.2 km), up to 1.6 times as many, and small ones around them (many small and few very
  large: Kleier & Rundel 2004 [snip]).
- **Tussock:** a darker gold (`A87E22`), to stand out from the ground. **Swamp forest:** up to 0.65 of the large cells and 0.90 of the medium.

Measured (probe; things whose middle is in a 1.2 km picture): `x=-4.363;y=-6.605` (69°S, gravel 30 %, forest 48 %, bog 21 %): nalca 17,045, the
most of any thing (45 % in the battery's summary). `x=-1.684;y=-1.848`: cushion 6,457, boulder 3,901. `x=14.621;y=2.879`: nalca 2,709 (271
before): its slopes that face the pole are wet enough. `x=-14.941;y=-7.355` at 4.9 km: 6.1 large trees per hectare (2.9 before). Picture moved,
three windows: 0 types and 0 colours differ; plain C# against Burst, 0 of 262,144; types in Burst 11–13 ms. Suite 415/415 (13:30, by the bridge).

**S22** (build of 13:56, *Run all tests* of 14:07, read by adb): `app: NoiseLab 0.14.5`, `code:` the TestCode, `cells:` plain C# 99 ms against
Burst 24 ms, 0 of 262,144 cells differ, moved a quarter 0 change. Battery `chile-forms` of 9 tests (14:07): 9 of 9, median 96–124 ms between
steps, 129 at most; with *Aspect* from 0 to 1 at 15°S the cushion goes from 32 % to 49 % of the things and the tussock from 46 % to 4 %. Joined
on the PC. This second version was not run as a battery in the editor.

## 6. Limits

- **Claudio's battery** (`2026-12-20-chilean-forms/battery-chile-forms.json`, editor, 13:17): 8 of 8, with the same summaries as the probe; with
  *Aspect* from 0 to 1 at 15°S the tussock goes from 48 % to 4 % of the things and the cushion from 7 % to 11 %. How each form looks: not judged
  by him yet. The S22 not tried. Explained in https://claude.ai/artifact/VxF3pxMBBpjQVWS1ZLhLUn (source: `2026-12-20_formas_chile/`).
- A band of tillandsia is a row of dots. The steep ground of every cool rainy land is nalca, also far from any road or landslide.
- At 4.9 km only the swamp forest shows. Bamboo only at 1.2 km (small things): a quilantal is not seen from far.
- The stands of the swamp forest use the noise of the conifers: where one gathers, so does the other.
- Quila against colihue (under and over 500 m) is not told apart: the rule has no height. Ñadi and pomponal are not made: the first needs
  the length of the dry season, the second a history of fire. Tree fern not made (one kind is left: 15).
- No density of plants per hectare was found for any form; the densities are ours and larger than the Earth's.

## 7. Access log

Research by a sub-agent (2026-12-20), web only. **Original PDF, in part:** Squeo et al. 2006 (RCHN 79:245–255, pages 245–251); Lambrinos,
Kleier & Rundel 2006 (RCHN 79:233–243, pages 233–238); Tiznado-Granzotto 2022 (pages 39–47); Díaz et al. 2008 (RCHN 81:455–468, pages 455–459);
Hidalgo-Ogalde et al. 2024 (Sci. Rep. 14:14635, pages 1–4, from the copy at cec.uchile.cl). **Automatic summary:** GISD on *Gunnera tinctoria*;
Wikipedia (Yareta, *Chusquea culeou*, *Chusquea quila*, Ñadi, *Gunnera tinctoria* in Spanish); the record of Monteiro's thesis (edoc.unibas.ch/26013);
the abstract of Pinto et al. 2006; The Conversation on *Tillandsia*; a truncated page of Rundel et al. 1997. **Snippet only:** Kleier & Rundel 2004;
Kleier et al. 2015 (403 at PeerJ, browser check at PMC); Koch et al. / Oyarbide (Springer login); Pearson et al. 1994 (Springer login); Monteiro &
Körner 2013 (503); INTA's coirón manual; Harpel 2021. **Failed:** CIREN / INIA Kampenaike on coirón (empty page); Gerding on ñadi soils (403);
Hispanopedia on hualve (bot check). **Not reached:** Veblen 1982, Luebert & Pliscoff, Chilebosque, Fundación Philippi, CONAF. The sub-agent
marks as doubtful, and they are not used: a basal area of 377.8 m²/ha (hualve), a clump of quila «200–350 mm broad», a nalca «over 4 m».
