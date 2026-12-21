# What a step costs: slope, ground, water and current (PL-14, step 5d)

Date: 2026-12-21. Status: research, then built and measured in the probe (at the end); waits for Claudio's battery in the editor and for the S22.
Design: `planning/active/Hydrology_Module_Design.md` §5c, step 5d. It is also the milestone H0 of `mundo-islas` (D16: the game walks on this planet).
Stands on `2026-12-20-cell-view-and-walking.md` (the tiles of cells and *Walk*).

Marks: ✓ read in the source · ~ from a search summary, not read · ✎ ours (read in our code, worked out or chosen here).

## 1. The question

In step 5c the walker crossed rivers and trees as if they were not there. Step 5d asks that the ground count: whether a cell can
be stepped on, how, and in how many seconds, decided in one place (the next milestone hands that rule to another assembly).
Asked by Claudio (2026-12-21): deep water does not block, the walker swims; a strong current pushes who swims, by its direction
and its strength; large trees block.

## 2. What exists, and the numbers

**On land.**
- ✓ Tobler's hiking function: W = 6 · exp(−3.5 · |S + 0.05|) km/h, S = rise over run; 5 km/h on the flat, 6 at most, going down
  2.9°; off a path × 3/5 (Wikipedia, read; in Tobler's 1993 report the formula is a picture, and it says the data are Imhof's, 1950).
  Off a path the pace is exp(3.5 · |S + 0.05|) seconds a metre: 1.19 s/m on the flat (0.84 m/s), 1.42 s a cell.
- ~ Its limits: Wood et al. 2023 (88,000 km of GPS tracks) say it is too fast across a slope and going gently down, some 26 % off
  on average. Tobler gives no steepest slope.
- ✓ Seconds over a ground against pavement (de Gruchy, Caswell & Edwards 2017, ten people, 200 m): lawn 1.03, loose beach sand
  1.19, broken quarry ground 1.24, tall grassland 1.35, bog 1.79. They warn that the older coefficients (Soule & Goldman 1972:
  sand 2.1, swamp 1.8, hard snow 1.6) are of energy, not of time, and larger.

**In water.**
- ✓ When an adult loses the footing (Cox, Shand & Blacka 2010, *Australian Rainfall & Runoff* project 10, table 5): depth × speed
  under 0.4 m²/s safe; 0.6–0.8 the working limit of trained rescuers; 0.8–1.2 «dangerous to most»; 1.2 the most ever stood.
  The deepest water an adult wades: 1.2 m. Tests behind it (through that report and Arrighi et al. 2017): 1.0 m at 1.2 m/s,
  0.6 m at 2.0, 0.4 m at 2.6.
- ~ Walking in water: from dry to 0.35 m deep, 39 to 45 % slower; deeper, «progressively less» (Li et al., abstract only).
  No table of speed by depth was found.
- ~ Swimming, sustained, recreational swimmers in cold water: 0.41 m/s unclothed, 0.35 clothed (*Eur J Appl Physiol* 2015, by a
  search summary; the division is ours). So against more than some 0.4 m/s an ordinary swimmer makes no way (✎).
- ✓ Advice (US Fish & Wildlife, «How to cross a river»): if the water runs faster than one walks, do not cross; if carried, do
  not swim against it, make for the inner bank of the bend.

**The current of a river.**
- ✓ Manning: V = R^(2/3) · S^(1/2) / n; n of natural channels 0.03–0.07 (Chow 1959, in a reproduction). ✎ Worked out: a pool
  0.3 m/s, a stream 1.6, a torrent 2.2.
- ✎ Ours need no slope: the cells already give each river its water Q, its width 5 √Q and its mean depth 0.27 Q^(3/8)
  (`RiverBedJob`). The mean speed is the water over the section, **U = Q / (w H) = Q^(1/8) / 1.35**: 0.74 m/s at 1 m³/s, 0.99 at
  10, 1.32 at 100, 1.76 at 1,000. It grows slowly with the river, as Leopold & Maddock's exponent of 0.1 (not read). Across the
  section, faster where deeper, by the root of the depth (Chézy): u = U √(d / H).
- **Chile first:** no measured speed of a Chilean river was found (three searches; only the flow of the Baker, 870–1,100 m³/s).
  With our formula the Baker would run at 1.7–1.8 m/s on average. To be checked against the DGA's gauging data.

**Other games** (✓ their code or wiki, read): Cataclysm DDA, cost of a move: shallow water 5, shallow with current 6, deep 8, deep
with current 10 (dry ground 2), and no push was found in its code. Dwarf Fortress: depth 1–3 of 7 is walked, 4 or more is
swum and no route is made through it. Brogue: in deep water half the turns an item is carried away. Caves of Qud: swimming
takes 50 points of speed. None of the four moves the swimmer with the current: here it is the point.

**The way.** ✓ On a grid it is plain A* over a graph with a cost per direction (up is not down); the heuristic that never lies
is the distance times the least cost of a metre (Amit Patel). ~ In the continuous case: anisotropic fast marching, ordered upwind.

## 3. Ways compared

| | A. A table per type | **B. One rule over what the tile keeps (built)** | C. A cost baked into the tile |
| --- | --- | --- | --- |
| What | walkable or not, a cost per type of ground | mode and seconds from type, thing, depth, current and height | an array of costs made with the tile |
| Slope, depth, current | no | yes | yes, but one direction only (up = down) |
| Work per tile | none | two arrays more where a river runs | eight costs a cell |
| Another assembly asks | the table | the rule and the tile | the array |
| Against | the river is a wall or a floor | the rule runs per step looked at | does not know the direction; the control moves the tiles |

Why B: the cost depends on the direction (Tobler up and down, the current), so it cannot be one number a cell; and the control
*Current* changes it without making any tile again.

## 4. The rule (`NoiseLab.StepRule.cs`)

| How | When | Seconds a metre |
| --- | --- | --- |
| blocked | the cell of the trunk of a large tree (level 0, its middle); any cell of a large boulder | — |
| walking | land, and the dry bars of a river | exp(3.5 · \|S + 0.05\|) × ground × thing; S no more than 1 |
| wading | water under 1.2 m, and depth × speed under 0.8 m²/s | 1.19 × (1 + 1.9 d) × (1 + d u / 0.8) |
| swimming | water from 1.2 m, or depth × speed from 0.8 m²/s | 2.5 (0.4 m/s) |

- Ground (✓ de Gruchy where it has one): bare 1.0, grass 1.03, sand 1.19, gravel 1.24, scrub 1.35, mud, marsh and bog 1.79;
  ✎ forest 1.2, rock 1.3, snow 1.6.
- Thing on the cell, all ✎: a crown overhead 1.0; tussock and cushion 1.1; shrub, cactus, reeds, small boulder and nalca 1.5; puya 2.0;
  **quila 3.0** (a thicket of quila is the worst a walker of the south meets).
- Wading: 1 + 1.9 d gives 0.6 of the dry speed at 0.35 m (Li et al.); the rest of that curve and the term of the current are ours.
- **The current carries who swims:** the current at the cell × the seconds of the step, in cells; whole cells are moved at once,
  what is left is kept for the next step. It ends against land or a block, or when the feet touch a bed that can be waded.
- *Current*: off (still water, nothing carries and nothing takes the footing), x1 (the river's own), x2 (twice). Not in the code of a map.
- Whole milliseconds out, and e^x by a sum of our own with + × ÷ alone: the same result on every machine (the machine's `exp` is not promised to be).

## 5. Cost

- Per tile: `RiverBedJob` (Burst, by rows, as before) writes two numbers more per pixel, **only when a tile of cells asks**; the
  pictures do not ask, and their bits are the same. Kept: 0.5 MB more a tile where a river runs.
- Per step, main thread: the mode of the 4,096 cells of the window (a table lookup each), and A* over the window, planned again
  at each step because the current may have moved the walker. Expected under 2 ms on the PC.
- Nothing new is kept by key: the tiles' key is the same (the current counts when it is read, not when the tile is made).

## 6. Limits known

- The sea, the lakes, the wide water of a mouth and the oxbows are still water: only the inside of rivers and streams runs.
- The speed does not read the slope of the river: a river of the plain and a torrent of the same water run alike.
- The water's own depth is the channel's profile less 0.35 H, so the section holds less than Q / U: the speeds are a little high.
- A* does not plan the drift: it counts swimming dearer the faster the water (× (1 + u / 0.4)), and plans again after each step.
- The way is looked for inside the window (76 m; 38 m with large signs): a way round a lake wider than that is not found.
- A trunk is one cell; one may pass diagonally between two.
- No stamina, no cold, no drowning, no load: gameplay belongs to `mundo-islas`.

## Access log

| Source | How it was read |
| --- | --- |
| Our code (`RiverBedJob`, `CellJob`, `CoverRule`, `NoiseLab.Walk.cs`, `Cells.cs`, `RiverBed.cs`) | original |
| Wikipedia, «Tobler's hiking function» | original |
| Tobler 1993, NCGIA 93-1 | in part: the text by `pdftotext`; the formula is a picture |
| Wood et al. 2023, arXiv 2303.16065 | the abstract; its errors of Tobler, search summary only |
| de Gruchy, Caswell & Edwards 2017, *Internet Archaeology* 45 | original, downloaded with `curl` (sections 1–4, tables 1 and 2) |
| Soule & Goldman 1972; Pandolf et al. 1977 | not opened; through Wikipedia and de Gruchy |
| Cox, Shand & Blacka 2010, AR&R project 10 | original, downloaded with `curl` (the fetch tool got a 403), read with `pdftotext`; table 5 comes out of order and was checked against the text |
| Arrighi et al. 2017, HESS 21:515 | in part: the table of tests only |
| Abt 1989; Jonkman & Penning-Rowsell 2008; Xia 2014; Karvonen 2000 | not opened; through the two above |
| Li et al., *Acta Polytechnica* (walking in water) | abstract only |
| *Eur J Appl Physiol* 2015 (swimming clothed) | search summary only; neither PMC nor Springer opened |
| US Fish & Wildlife, «How to cross a river»; NOAA, rip currents | original |
| Wikipedia, «Manning formula»; Chow's table of n (Ponce's reproduction) | original of the reproduction, with `curl`; the book, not |
| Speeds of Chilean rivers (DGA, Baker, Biobío, Futaleufú) | not found in three searches |
| Leopold & Maddock 1953 | not read |
| Cataclysm DDA (`terrain-liquids.json`, `character.cpp`, `vehicle.cpp`, `avatar_action.cpp`) | original |
| Dwarf Fortress wiki (Swimming, Water); Caves of Qud wiki; UnReal World wiki | original, with `curl` |
| Brogue CE, `Time.c` | original, its first 100,000 characters |
| Amit Patel, «Heuristics» | original |
| Ordered upwind, fast marching (Sethian & Vladimirsky; Mirebeau) | search summary only |

The web search was done by a sub-agent; it downloaded with `curl` what the fetch tool could not open, as marked.

## Built (2026-12-21)

- `NoiseLab.StepRule.cs` (new): `Mode`, `Milliseconds`, `PlanMilliseconds`, `Exp`. A public static class that reads nothing of NoiseLab's state.
- `RiverBedJob`: `flowX`, `flowY` (m/s east and north) and `Run`; `RiverBed` fills `bedFlowX/Y` while `bedFlowWanted`; `CellTypes`
  cuts them to the picture (`cellFlowX/Y`). Only `MakeCellTile` asks.
- `NoiseLab.Walk.cs`: the tiles keep the current; the window has `walkMode` and the current; `WalkOneStep` (an arrow key or a step of
  a walk: the rule, the seconds, the drift); `WalkPlan` (A*); the way drawn as dots; a swimmer's sign; the button *Current*;
  the summary says how one is, the depth and the current, the time on foot and the last step; `WalkCheck` adds a line `step:`.
- Batteries: a test may carry `"current": "off" | "x1" | "x2"`.

## Measured (PC, probe, Burst; outputs in `2026-12-21-walking-cost-water-and-current/`)

- **The pictures of before, the same bits:** 34 fingerprints (17 windows × *Ground* at 1.2 and 4.9 km) with the code of the last
  commit and with the new one, identical.
- Suite 415/415 by the command line, with the new code compiled in the host.
- **A river that carries** (`x=-8.176;y=-5.38;xf=-736,1033`, a forest at 55° south; the river almost 1 m deep, 1.18 m/s: depth × speed
  1.16, so its middle takes the footing). The same walk of 48 cells east and 48 north:

| *Current* | Steps | On foot | Wading | Swimming | Carried | 
| --- | --- | --- | --- | --- | --- |
| off | 65 | 2 min 39 s | 17 | 0 | 0 |
| x1 | 95 | 3 min 24 s | 5 | 14 | 42 cells (50 m), 2 to 4 a stroke |
| x2 | 131 | 4 min 47 s | 24 | 8 | 42 cells, 4 to 6 a stroke |

  With the current off the walker wades straight across. With it, the water takes the walker 31 cells south and round the
  bend, to the other bank, and the walk comes back up through the forest (`cross-x1-000.png`, `cross-x1-046.png`).
- **A shallow river** (`x=5.141;y=0.156`, 0.73 m at 1.07 m/s): never swum. To 10 east, 45 north: 45 steps and 1 min 39 s with the
  current off; 56 steps and 2 min 1 s with it, by a ford farther east where the water is shallower (the plan counts the current).
- **The mouth of a large river** (`x=6.124;y=5.809`): 12.6 m deep, 2.8 m/s; the first stroke carried the swimmer 7 cells.
- Nalca window: 9 cells blocked of 4,096; the walk of 45 cells goes round them. Coirón window (large signs, 32 cells): none blocked.
- **Looking for the way:** to the far corner of the window, median 0.4–2.8 ms in the editor's plain C# (Mono); along a walk, mean
  0.2–1.7 ms a step, the slowest 5.6. A step with its picture, 1.4–4.8 ms.
- e^3.5 by our sum 33.115451958686, by the machine's 33.115451958692.

Not measured: the S22; the steps by hand (arrows, taps, the dots of the way, the button *Current*); the cost of the two arrays in
a new tile (the tiles took 43–132 ms in these runs, as before within the noise); a walk with *Tap: reads* on; streams; a lake
wider than the window.

## Claudio's battery in the editor (2026-12-21, 13:06)

`step-5d`, 8 of 8 ran, ends «done» (`NoiseLab-outputs/2026-12-21/step-5d_130616/`; `battery.txt` pasted by Claudio, frames read by the agent).
- The walks are the probe's to the step and to the tenth of a second: the river that carries, 65 steps and 2 min 38.8 s with the
  current off, 95 and 3 min 23.7 s at x1, 131 and 4 min 46.5 s at x2; the shallow river, 56 steps (2 min 0.5 s) and 45 with the
  current off (1 min 39.0 s); nalca 45 steps, coirón 30.
- In the frames: the swimmer's sign in the middle of the river, in colours (test 3, step 36) and with small signs (test 4, step 34).
- The last step of each walk, with its picture, 1.3–3.3 ms (9.3 in the test that made two tiles).

Claudio: «Listo!». His verdict on how it looks and on the steps by hand (the button *Current*, the dots of the way, arrows and taps): not said.

## What blocks has to show (2026-12-21, after Claudio's steps by hand)

Claudio, in the editor: «Está muy bien el Walk, es justo lo que quería. Current funciona bien.» And: an arrow stopped at a cell that
neither a sign nor *Tap: reads* told apart from its neighbour (both «forest · broadleaf (large)»: both under the same crown, one of
them its trunk). His captures: `Islands Audiovisual\Capturas\2026-12-21\5d_tronco-bloquea_*.png`.

Changed: a cell that blocks carries a sign of its own in the window, in colours and with signs (a brown disc for a trunk, a grey
one for a boulder); *Tap: reads*, while walking, has a line «on foot» (blocked and by what; or how one is, the seconds of a step on
the level and, in water, the current and depth × speed); a thing's line says «its middle» on that cell.
Suite 415/415 by the bridge (13:22). Seen by the agent in two pictures of the probe (the river window, colours and small signs): a
brown dot in the middle of each large crown. Not seen by Claudio yet.

## The S22 (2026-12-21, afternoon)

Build 0.14.6 (code 6) made by the agent through the new build bridge of the host (`Assets/Editor/ClaudeBuildBridge.cs`; a whole
build, 20 minutes) and installed by adb at 14:22; the battery pushed by adb before. Read by adb.
- Claudio saw the sign of the trunks in the editor («se ve bien») and gave **PASS to the line «on foot»**.
- ***Run all tests*** of 15:03 (`app: NoiseLab 0.14.6`, the code of the test): every Burst check 0 differences. `walk:` 0 types
  and 0 things differ of 4,096, a step 1.0 ms (the slowest 2.8). `step:` **the same cells as the PC**: 3,412 walked, 204 waded,
  469 swum, 11 blocked; the fastest current 1.18 m/s; the way to the far corner 46 steps, looked for in 1.61 ms; e^3.5 by our
  sum, the same digits as on the PC.
- **Battery `step-5d`** of 15:03 (`2026-12-21/step-5d_150356`): 8 of 8, «done». **The same steps as the editor in the seven walks**
  (65, 95, 131, 56, 45, 45, 30) and the same time on foot, but for 0.1 s in the walk with the current at x2 (4 min 46.6 s
  against 46.5; cause not looked for: the current is kept as `float` and the cells of x64 and ARM differ at some thresholds).
  The last step with its picture, 0.8–1.1 ms.
- Seen in a screenshot of the phone (the agent can take them: `adb exec-out screencap -p`): with *Walk* on, the row had five
  buttons and they were cut («ap: move», «urrent:»). *Walk* and *Current* now have a row of their own; not built for the S22 yet.
