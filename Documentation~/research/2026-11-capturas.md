# Capturas — November 2026

Ideas, links and videos delivered with `/capturar` that belong to Islands. Most recent first. Research material, not authority. Trace in `../../../_comun/capturas/registro.md`.

## 2026-11-30 · The map answers the objective (*20 Years of RollerCoaster Tycoon*)
- **Type and origin:** video, Silvarret, «20 Years of RollerCoaster Tycoon - A Retrospective», https://youtu.be/nyQ1g1EUcX4 (20:56, 2019-03-31). Full transcript read.
- **What Claudio said:** «Perfecto. Guarda todo».
- **What it is:** a player-expert retrospective of RCT1–3 (a video essay, not a technical source).
- **In plain terms:**
  - **Map ↔ objective (12:01–15:14), the core idea:** in RCT1 each map is built for its goal. *Forest Frontier* is small and open for a one-year tutorial; *Rainbow Valley* forbids removing trees or terraforming, but a river guarantees some open space; *Leafy Lake* has little room around the lake, which is the challenge. In RCT2, *Extreme Heights* and *Lucky Lake* give unlimited money, so you just flatten the hills or the lake and the map stops mattering. Counter-example done right: RCT2 *Rainbow Valley* caps build height and gives huge hills for terrain-following coasters.
  - **Unlock pressure (15:06):** scenarios unlock by playing, and research matters because you start with few rides.
  - **Management and creativity intertwined (5:41–8:02):** more elaborate coasters rate higher and earn more.
  - **Degenerate strategy (8:19):** copy-pasting one shuttle loop beats almost every scenario.
  - **Tech (1:50–3:25):** Chris Sawyer, ~99 % x86 assembly; Simon Foster pre-rendered 3D models to isometric sprites.
- **Field check (as of 2026-11-30):** ✅ ~99 % assembly, ~1 % C ([Sawyer FAQ](https://chrissawyergames.com/faq3.htm), [Wikipedia](https://en.wikipedia.org/wiki/RollerCoaster_Tycoon_(video_game))); 🔸 release «31 March 1999» → NA 22 Mar, EU 12 Apr 1999 (Wikipedia); ✅ pre-rendered 3D sprites ([Sawyer interview](https://medium.com/atari-club/interview-with-rollercoaster-tycoons-creator-chris-sawyer-684a0efb0f13)); ❓ «8,000 images per coaster type» (not found).
- 💡 **Possible use here:** a generation rule, not just terrain: **generate the map against a stated objective/constraint** (the river that guarantees space under a no-terraform rule; hills sized to a height cap). And the RCT2 warning: if the player (or a later layer) can flatten everything cheaply, the generated terrain loses meaning, so constraints and terrain must be designed together. The RCT corner-height view is already in `../planning/exploration/NoiseLab_Views_Catalog.md` and `PCG_Roadmap.md`.
- **Connects with:** ALWTTT (degenerate strategy ↔ BALANCE-1; crowd noise as progress) `../../../ALWTTT25/Docs/reference/ideas/2026-11-capturas.md`; colonization game (outsiders who flatten the land) `../../../videojuego-colonizacion/historia/2026-11-capturas.md`.
- **Status:** seed

## 2026-11-28 · Streaming a semi-procedural city (*Marvel's Spider-Man* tech postmortem)
- **Type and origin:** video, GDC 2019, «Marvel's Spider-Man: A Technical Postmortem», Elan Ruskin (Insomniac Games), https://youtu.be/KDhKyIZd3O8 (63 min). Full transcript read.
- **What Claudio said:** «Genial, guarda todo lo que propones».
- **What it is:** how Insomniac fitted a ~5.5 km Manhattan onto one Blu-ray at 30 fps on PS4.
- **In plain terms:**
  - **Procedural, then hand-edited, then back (10:22–14:15):** Houdini built streets, ground and 8,300 buildings; artists edited by hand in the level editor, and the edits went back into Houdini to regenerate traversal markup (swing points, ledges). It worked because everything was JSON prefabs. Regenerating the city took most of a day (ground ~7 h, each overlay ~40 min).
  - **Zones as the atom of streaming (10:46, 15:02):** districts → neighbourhoods → tiles (~128 m) → zones (a list of objects plus their assets). Each tile stacks overlays: art, gameplay, time of day / plot stage (the hot-dog cart by day, by night, post-apocalyptic, 16:05), traffic (one global zone, <1 MB).
  - **Streaming budget (17:20–21:25):** ~9 tiles loaded; at 32 m/s only the 3 ahead matter, ~1.3 s each → 20 MB per tile. **Delay-load detail:** middle texture mips and storefront interiors arrive only when the player slows down («when you're going really fast everything is blurry»).
  - **Disk vs speed (23:06–29:40):** asset duplication for seek-free reads cost ~10 GB; they un-duplicated big assets and anything used in >400 places. Delta-encoding the index buffers saved ~5 GB with LZ4. Light grids skip empty sky.
  - **Distance (30:42–36:42):** one low-res zone for the whole city (~195 MB); «impostors» = decimated meshes with a cube-map texture, no UVs or normals; **hibernates**: 600,000 water towers, AC units and fire escapes at 40 bytes each (24 MB), block-relative 16-bit offsets, swapped for full instances up close. Reflection probes rendered at runtime, one face per spare frame, 0 bytes on disk.
  - **Crowds (42:10–45:28):** from 30 full-AI peds to 1,000+; far ones are unanimated «sack people» four pixels tall.
  - **Morals (48:30):** simple is good; fit the tech to the context; revisit speed/space trade-offs; have fun.
  - Trivia he states, not checked: 1,200 alleys in the game vs 7 in real Lower Manhattan (13:35).
- 💡 agent · **Use here:**
  - Phase W already gives a world grid where each cell parameterises a local map (`2026-11-05-mundo-finito-o-infinito.md`). This talk is the runtime half: local maps as streamed zones, the neighbours loaded, detail delayed until the player stops.
  - **The round trip is the open problem for Islands:** today there are only per-biome overrides (`BiomeTileOverride`), not hand edits that survive a regeneration. A layer of hand-placed edits stored apart from the seed (JSON, like their prefabs) and re-applied after generation would fit the deterministic pipeline, and pairs with PL-21's alteration layers.
  - Hibernates and sack people are cheap tricks for the mobile target of `mundo-islas`.
  - **Caveat:** these solve a 250-person, fixed-disc problem. Moral 2 applies: don't build streaming in Islands before mundo-islas needs it.
- **Connects with:** [`mundo-islas/ideas/2026-11-capturas.md`](../../../mundo-islas/ideas/2026-11-capturas.md) (mobile, world → cell zoom); photo-mode idea for ALWTTT in [`ALWTTT25/Docs/reference/ideas/2026-11-capturas.md`](../../../ALWTTT25/Docs/reference/ideas/2026-11-capturas.md); PL-21 above (same place at different times).
- **Status:** seed; reference, not a task.

## 2026-11-28 · Same seed, before and after: alteration layers
- **Type and origin:** video, Schaffrillas Productions, «Ocarina of Time – 20 Years of Perfection» (2018), https://youtu.be/NUZKGjXl3eo, min. 6:12–7:31. Main entry (in Spanish) in [`videojuego-colonizacion/historia/2026-11-capturas.md`](../../../videojuego-colonizacion/historia/2026-11-capturas.md).
- **What Claudio said:** «la semilla con capas de alteración (si o si me gustaría tenerlo)».
- **What it is:** a fan retrospective. Its key point for Islands, quoting Matthew Matosis, is that the 7-year time skip works because the player has the *before* in mind when they see the *after*: every place is recognisable, and every one has been changed in its own way.
- 💡 agent · **Use here:** generate the island once from a seed (the *before*), then derive the *after* from the same seed plus **alteration layers** on top of the base layers: deforestation, mines, settlements, straightened or dammed rivers, roads, burnt or abandoned villages. The base terrain stays identical, so every place stays recognisable. Recorded as **PL-21** in [`PCG_Roadmap.md`](../planning/active/PCG_Roadmap.md).
- **Relation:** the Hydrology age field (meanders the colonisers straighten, `2026-11-17-meanders-deltas-hydrology.md`), «La isla que se seca» in `_comun/conexiones.md` (2026-11-01).
- **Status:** seed; a must-have for Claudio.

## 2026-11-27 · Bethesda: generate, then hand-retouch for two years (Noclip)
- **Type and origin:** video, Noclip, «La historia de Bethesda Game Studios» (2018, 88 min, Spanish dub), https://youtu.be/QKn9yiLVlMM. Transcript read in full.
- **What Claudio said:** «perfecto. guarda todo cómo propones.»
- **What it is:** studio history from Arena (1994) to Fallout 4, told by the team (Todd Howard, Emil Pagliarulo, Istvan Pely…), filmed during Fallout 76 with Bethesda's cooperation.
- **In plain words:**
  - **24:07–24:48** Oblivion's forests and terrain came from an algorithmic generator built on SpeedTree templates. «It didn't turn out well»: artists spent **two years** on a hand «terraforming pass» over the generated output, and the environment team had to grow.
  - **35:30, 52:08** «We always start with the map»: map first, then quests that send the player across all of it; new tech is added to build the world; *strike teams* for problem areas (V.A.T.S., dragons).
  - **58:41** Skyrim's cave kit: Fallout 3's LEGO-like 90° pieces replaced by more organic ones; more work for designers, no grid feel.
  - **1:06:48** Cell-based world loading vs. dragons that must be visible from any distance (the heaviest character, always loaded).
  - **1:11:17, 1:13:30** Landmarks you can navigate by without opening the map (Fenway's lights); key accent colours in a grey wasteland to pull the player toward what matters.
  - **52:36** «Seven or eight months before launch everything is a mess»: cut, swap, fake.
- **Field check (as of 2026-11-27; source from 2018):**

  | Claim (min.) | Status | What other sources say | Source |
  | --- | --- | --- | --- |
  | «First game company to use SpeedTree» (24:11) | ⚖️ | Bethesda bought one of the first licences (Dec 2002) and Oblivion was the breakthrough; The Escapist gives *Trials of Atlantis* (2003) as the first commercial use | [Wikipedia](https://en.wikipedia.org/wiki/SpeedTree); [Escapist](https://escapistmagazine.com/?p=53119) |
  | Morrowind «second best-seller on Xbox after Halo» (19:45) | 🔸 Howard's recollection | VGChartz ranks it 5th (2.86 M); it was the only title besides Halo still in the top 10 a year after launch | [VGChartz](https://www.vgchartz.com/article/451502/xbox-turns-20-top-10-best-selling-original-xbox-games/) |
  | Terrain generated, then hand-edited (24:22) | ✅ method · ❓ «two years» | Procedural terrain with erosion plus hand editing is confirmed; the two-year figure only appears here | [PC Gamer](https://www.pcgamer.com/the-evolution-of-the-elder-scrolls/4/) |

  Verdict: reliable first-hand testimony on process; sales figures and «we were first» are recollections. Authorised history: no crunch, no Fallout 76 launch, no Microsoft sale.
- 💡 **Possible use here:** a real cost figure for «generate, then fix by hand». It supports making generated output controllable from the start (constraints, art-directable parameters) and the LLM-as-co-designer rule: the LLM designs and tests, while the package runs on its own. Related: the Daggerfall card in [`banco-ideas-juego/juegos-procedurales/investigacion/pcg-11-15.md`](../../../banco-ideas-juego/juegos-procedurales/investigacion/pcg-11-15.md) §14 (precomputed dungeons).
- **Connects with:** mundo-islas (landmarks, colour guidance, guards that reflect the player, dragons with their own AI: [`2026-11-capturas.md`](../../../mundo-islas/ideas/2026-11-capturas.md)); cuaderno-injusticia (Fallout 3's «hero who makes a better world» in D.C.: [`notas/2026-11-capturas.md`](../../../cuaderno-injusticia/notas/2026-11-capturas.md)); videojuego-colonizacion (Morrowind as «a stranger in a strange land», your premise seen from the other side).
- **Status:** seed

## 2026-11-25 · Rogue waves: superposition, dispersion and crossing seas (Veritasium)
- **Type and origin:** video, Veritasium, «Scientists Said This Wave Was Impossible» (28:03, sponsored by KiwiCo), https://www.youtube.com/watch?v=WbM7GP7QoEM. Transcript read in full.
- **What Claudio said:** «guarda todo, está interesante».
- **What it is:** how rogue waves form and how science denied them for 150 years: Draupner (1995), MaxWave, the height distribution, Russell's soliton, dispersive focusing, the Benjamin–Feir instability, crossing seas, and d'Urville against Arago.
- **In plain words:**
  - **0:25** Draupner, 1 Jan 1995: 25.6 m trough to crest in a sea whose typical wave was ~6 m.
  - **1:18** MaxWave (ESA satellites, ~3 weeks, 2000–01): more than 10 waves over 25 m. Not freak events.
  - **7:19–10:20** Stones as energy units: energy tends to spread, so the chance of one huge wave falls off exponentially. Because energy grows with height², the most common waves are mid-sized («Goldilocks»). The tail never reaches zero. With that maths, Draupner was a 1-in-3,000-year wave.
  - **11:08–16:37** Russell's wave of translation (1834), rejected by Airy and Stokes. It survives because dispersion (long waves are faster) and amplitude (tall waves are faster) balance: a soliton.
  - **16:48–19:04** Dispersive focusing: dispersion run backwards. Short components are sent first and long ones later, so all of them meet at one point and time.
  - **19:13–21:13** Benjamin–Feir (modulational) instability: wave groups bunch up like a traffic jam and one wave «steals» its neighbours' energy.
  - **21:17–23:26** Draupner needed **two crossing storms** (±45°, a checkerboard sea). Where they cross, the water can only go up, so the wave exceeds the single-direction breaking limit. Focusing waves from every direction gives 30–35 m (scaled).
  - **23:31–24:57** 429 events from 2005 to 2021; the Ucluelet wave (2020); the Agulhas current. Optical rogue waves in fibre, plasmas and BECs. «Rogue holes».
  - **25:01** Korzybski: the map is not the territory. d'Urville was ridiculed because his wave was not in the model.
- **Field check (as of 2026-11-25):**

  | Claim (min.) | Status | What the field says today | Source |
  | --- | --- | --- | --- |
  | Draupner 25.6 m, 1995 (0:25) | ✅ consensus | Accepted measurement; significant wave height 12 m | McAllister et al. 2019, *JFM* 860:767–786 |
  | Rogue waves are common (24:29) | ✅ consensus | ~100,000 in >1 billion buoy waves, about one per day at a random spot | Häfner, Gemmrich & Jochum 2023, *PNAS*, doi:10.1073/pnas.2306275120 |
  | Benjamin–Feir as a main cause (19:13) | ⚖️ debated, losing ground | Real in narrow-band, unidirectional tank seas. 27,500 North Sea records (18 years) show no sign of it | Fedele et al. 2025, *Sci. Rep.*, doi:10.1038/s41598-025-07156-6; Fedele et al. 2016, *Sci. Rep.* |
  | Linear superposition / focusing dominates (16:48) | ✅ growing consensus | Dominant factor in the symbolic-regression model | Häfner et al. 2023 |
  | Draupner explained by crossing seas (21:17) | ✅ with nuance | Reproduced only with a large crossing angle; the authors say the mechanisms are «still contentious» | McAllister et al. 2019 |
  | 429 events 2005–2021; Ucluelet the most extreme (23:31) | ❓ no data | Not checked | — |

  **What's new:** a readable rogue-wave risk formula found by symbolic regression (Häfner 2023), being put into a North Pacific forecast. A 2025 preprint (EGUsphere-2025-2031) studies crest–trough correlation as a precursor; it is preliminary and contested by its referees.
  **Verdict:** reliable on the history, the statistics and Draupner. It overstates Benjamin–Feir: in the real ocean, linear focusing and crossing seas do almost all the work. «Scientists said it was impossible» is dramatized, since linear models already allowed such waves, just very rarely.
- 💡 **Possible use here:**
  - **An animated sea surface for NoiseLab or a 3D adapter:** a sum of wave components with the deep-water dispersion relation ω² = g·k (the classic FFT ocean, Tessendorf 2001). This is the surface, not the v8 currents.
  - **Crossing seas as a world feature:** where two swell systems or a current and a swell meet (the Agulhas case), mark «dangerous waters» on the map. It gives navigation risk for the colonization game and mundo-islas.
  - **Same family as Chladni** ([`2026-11-19-chladni.md`](2026-11-19-chladni.md)): the checkerboard of two crossing seas is plain interference of two plane waves, a field you can compose in NoiseLab.
  - **Emergence:** the giant wave comes from interaction, with no single cause; it fits Claudio's main interest.
- **Connects with:** web Labs (an explainer of the stone-counting scene, 7:19–10:20, next to `labs/scenes/mandelbrot`; probable), [`cuaderno-injusticia/conocimiento/saberes-originarios-y-ciencia.md`](../../../cuaderno-injusticia/conocimiento/saberes-originarios-y-ciencia.md) (testimony dismissed by the official model), [`cuaderno-injusticia/conocimiento/clima-argumentos-y-comparaciones.md`](../../../cuaderno-injusticia/conocimiento/clima-argumentos-y-comparaciones.md) (how to use, and not use, «the map is not the territory»), [`cuaderno-civilizaciones/notas/2026-11-capturas.md`](../../../cuaderno-civilizaciones/notas/2026-11-capturas.md) (d'Urville in the Strait of Magellan, a tangent).
- **Further reading:** Tessendorf, «Simulating Ocean Water» (SIGGRAPH course notes, 2001); Fedele et al. 2016, «Real world ocean rogue waves explained without the modulational instability» (*Sci. Rep.*); Korzybski, *Science and Sanity* (1933).
- **Status:** seed. Not a front: after the ALWTTT demo and v8.

## 2026-11-22 · Flowers that vanish with distance (memoryfloater)
- **Type and origin:** video (Instagram reel, https://www.instagram.com/reel/DgAFMl4o27h/), by memoryfloater, «I have some flowers for everyone!». Not opened (Instagram asks for login); built from 8 screenshots.
- **What Claudio said:** «Si guarda».
- **What it is:** a 3D foliage rendering trick. Each flower is a quad with an alpha-cutout texture (cutoff 0.5). Far away the GPU samples a small mip, the thin stem averages below 0.5 and breaks up, so the flower vanishes. Fix: scale each flower up with distance and draw fewer of them (same look, lower cost; scaling alone raises cost and causes flicker). Plus a mesh fitted to the silhouette (6 vs 284 triangles) to cut transparent overdraw; at best, an opaque shader. Ends with a stylized island full of flower meadows.
- 💡 **Possible use here:**
  - **Now, as a lesson for the zoomed-out views:** it is the same thing that happens in World ×4/×16. Averaging cells pushes thin features (a coastal strip, a river) below the threshold and they disappear. Downsampling must preserve coverage, not just average. Applies to H1 rivers in ×16 (link in [`Hydrology_Module_Design.md`](../planning/active/Hydrology_Module_Design.md) §4) and to the future continuous zoom.
  - **Later, with a 3D adapter:** «scale + fewer» as the vegetation placement rule per biome. Unity already has *Mip Maps Preserve Coverage* in the texture importer.
- **To go deeper:** Ben Golus, «Anti-aliased Alpha Test: The Esoteric Alpha to Coverage» (Medium, 2017); Ignacio Castaño, «Computing Alpha Mipmaps» (2010, *The Witness*).
- **Connects with:** web (Flora Lab: flowers after the palm; any 3D scene), mundo-islas (the world in 3D, far off).
- **Status:** seed. Not a front: after v6 and hydrology.

## 2026-11-19 · «One Ocean, One Year»: ocean currents as streaks
- **Type and origin:** image (screenshot) + link (Instagram reel, https://www.instagram.com/reel/Df79KxphZMx/), by Aaron J. Becker, mapped.earth, dated 4 May 2026. The reel was not opened (Instagram asks for login); this note is built from the screenshot. Private reference copy in [`referencias-visuales/nuevas/2026-11-19-corrientes-spilhaus/`](../../../referencias-visuales/nuevas/2026-11-19-corrientes-spilhaus/).
- **What Claudio said:** «Me gusta mucho esta imagen, los colores y la forma en que muestra el movimiento de las corrientes, qué tan factible es incorporar algo así a los mundos de NoiseLabs?»
- **What it is:** the world ocean in the Spilhaus projection (ocean whole, continents cut). Colour = sea surface temperature (0–30 °C, violet → red); brightness = current speed. The texture is made of streaks along the flow with dense mesoscale eddies. The technique looks like LIC (line integral convolution) or particle trails over real ocean data; inferred from the look, not checked.
- 💡 **Use here — feasibility in NoiseLab:**

  | Piece of the image | In NoiseLab today | Effort |
  | --- | --- | --- |
  | Current field | Stommel on a coarse grid (v6 2a), *Gyres* colour from ψ | Done |
  | Colour = SST | *Sea temp* with upwelling (2b) | Done |
  | Brightness = speed | \|∇ψ\| by finite differences | Trivial |
  | Streak texture | — | **New:** LIC in Burst; 256² × ~30 steps each way ≈ 2 M samples, a few ms on the S22 |
  | Animation (reel) | Clouds already animate | Medium: shift the LIC noise phase or advect the texture |
  | **The eddies** | Stommel gives smooth gyres | **The hard part:** fake them with curl noise added to ψ (stays divergence-free, fits the ψ-as-scalar choice in `../planning/active/Fluids_Module_Design.md`), stronger in western boundary currents and thermal fronts. Decoration, not physics: say so. |
  | Spilhaus projection | Flat map (World ×16) | Not applicable until there is a planet |

  The same LIC works for the wind. With it, the west-coast upwelling (Humboldt) would *show* as a slow blue tongue along the coast, as off South America in the image (`../../../_comun/conexiones.md`, 2026-11-04). Added as a row in family A of [`NoiseLab_Views_Catalog.md`](../planning/exploration/NoiseLab_Views_Catalog.md).
- **To go deeper:** Cabral & Leedom, «Imaging Vector Fields Using Line Integral Convolution», SIGGRAPH 1993; *Perpetual Ocean* (NASA SVS, 2012, ECCO2 data); Bridson et al., «Curl-Noise for Procedural Fluid Flow», SIGGRAPH 2007.
- **Connects with:** web (Islands Lab candidate: the pretty result first, then how it works), referencias-visuales.
- **Status:** seed; after v6 with the other views, or as an optional step when closing 2c. Not a new front.

## 2026-11-17 · The Pebas System: a Miocene mega-wetland as a test case for H1
- **Type and origin:** link (Instagram, @egm_bizarros, 2026-10-02: https://www.instagram.com/p/Dd-DAEKsoTN/), a map of western Amazonia ~14 Ma labelled «Pebas system», Northern and Central Andes, Guyana Craton, Purus Arch, East Venezuela Basin and «Atlantic-Proto Caribbean». Read in Chrome (caption and comments).
- **What Claudio said:** «Me interesa sobretodo para el motor de Islands PCG y NoiseLab».
- **What it is:** in the middle Miocene the Llanos basin and western Amazonia held the Pebas System, a huge shallow lake/wetland system with episodic outlets to the Caribbean. The post cites Wesselingh, F. (2008), *Molluscan Radiations and Landscape Evolution in Miocene Amazonia* (Annales Universitatis Turkuensis, AII 232). The author adds in a comment that the ancestors of the Amazon river dolphin came in from the sea and adapted to fresh water as Pebas was cut off.
- **Checked vs. claimed:** the source (Wesselingh 2008) and the Pebas System are real. Not checked: dates and extent (disputed in the literature), and when the Amazon began draining east (~10 Ma vs. much later, debated). The dolphin story is a hypothesis. The map paints the wetland over present-day relief: it is not a palaeogeographic reconstruction (several commenters notice).
- 💡 **Use here (engine + NoiseLab):**
  1. **H1 test case at continental scale:** a rising range (Andes) + a subsiding foreland basin beside it + a cross-arch (Purus) that blocks drainage east = a mega-wetland instead of a river. With H1's lakes-from-fill-depth and the rain − evaporation balance (`../planning/active/Hydrology_Module_Design.md` §4), a NoiseLab recipe with that shape should produce a large lake/wetland; if it doesn't, the drainage model is missing something. Measurable: % of land draining to an interior basin vs. to the sea.
  2. **Outlet switching:** the same basin drains north (Caribbean) or east (Atlantic) depending on which divide is lower. A knob on a low divide (or on uplift) flips the outlet: a cheap way to test that Priority-Flood picks the right spill point, and a good explainer for the web.
  3. **Time as a layer:** with the H2 age field and the planned plates lab, a world could carry a geological age (inland sea → wetland → river) and not only a river age. Fossils/marine shells inland as a derived layer for mundo-islas (the comment about shells and coral in the Médanos de Coro, Venezuela).
  4. **Wetland as a first-class biome:** Pebas was a mosaic of shallow lakes and swamps, not open water. Supports the Q2 `Wetland` feature and a «shallow water» band distinct from lakes in NoiseLab.
- **Further reading:** Hoorn, C. et al. (2010) «Amazonia Through Time: Andean Uplift, Climate Change, Landscape Evolution, and Biodiversity», *Science* 330: 927–931 (synthesis); Wesselingh (2008); the Urumaco fossil beds (Falcón, Venezuela; Carrillo-Briceño).
- **Connects with:** videojuego-colonizacion (a people who remember a sea where the forest is; `../../../videojuego-colonizacion/historia/2026-11-capturas.md`), web Fauna Lab (speculative).
- **Status:** seed (after the v6, with H1).

## 2026-11-17 · Fisk's meander maps → meanders, deltas and water processes
- **Type and origin:** images (three Instagram screenshots, @publicdomainrev) of Harold Fisk's 1944 «Ancient Courses» maps of the Mississippi (plate 22). Copies in `referencias-visuales/nuevas/2026-11-17-fisk-meandros/`.
- **What Claudio said:** «Me encantaría simular este proceso para Islands».
- **Main entry:** [`2026-11-17-meanders-deltas-hydrology.md`](2026-11-17-meanders-deltas-hydrology.md): Fisk's report read (16,000 borings; 20 stages of ~100 years dated by analogy with migration since 1765; he reconstructed courses by projecting curvature), the migrating-centerline model (Howard & Knutson; meanderpy and Paris 2023 code read), DeltaRCM for deltas, FastScape for valleys, and the visualizer proposal. Report text in [`fisk-1944/`](fisk-1944/).
- 💡 **Use here:** web lab first (JS), then NoiseLab (C#/Burst): centerline rasterized to `Rivers` / `Lakes` / wetland; FastScape before Phase L. Scale must be decided first (a meander does not show at 256²).
- **Connects with:** web Islands Lab (startup `../../../web/claudiobustamante-site/Documentation~/planning/active/Meanders_Lab_Startup.md`), cuaderno-injusticia (the 1927 flood and the levees; queue in `cuaderno-injusticia/notas/2026-11-capturas.md`).
- **Status:** seed → web lab startup written (after the v6, behind the ALWTTT demo).

## 2026-11-15 · Sprite stacking: the UI8 fighter over islands
- **Type and origin:** link (Threads, @ui8net: https://www.threads.com/share/_o1S491-u/ → https://remix.ui8.ai/fly, a «Fighter jet scene» made with UI8's Forge). Claude read the demo's source in Chrome.
- **What it is:** a software renderer into a 320×320 buffer scaled ×3. The jet, the islands and the clouds are all *stacks*: horizontal slices drawn 1 px apart and rotated to any angle; the ground has a height and a material per pixel (tileable value noise by octaves, quantised into 8 grass, 4 rock and one snow terrace). Clouds are clusters of puffs with a rank, so the cover slider adds or removes whole clouds. Bayer dithering, distance haze, and one camera that slides between an overhead view and a chase view. «32 KB of code» does not match the ~160 KB of TypeScript sources (at most a compressed figure); no author credited.
- **Wrapped:** https://claude.ai/artifact/9gQ8nFyHVwjpktdgMHb6wU (source `sprite-stacking/wrapped.html`): object stacks, the 7-line algorithm, a stacked terrain with water by quantile and a height cut, limits, comparison with Voxel Space / raymarching / polygons, examples (SpriteStack, *Wee Boats*).
- 💡 **Use here:** stacked relief as a Burst view of the NoiseLab map → first entry of the views catalogue (`../planning/exploration/NoiseLab_Views_Catalog.md`, PL-13). Claudio: «Me gustan mucho las propuestas».
- **Connects with:** web Flora/Fauna Lab (stacked view of the araucaria, palm and pudú; startup in `web/claudiobustamante-site/Documentation~/planning/active/Flora_Fauna_Stack_View_Startup.md`), mundo-islas (cell-zoom style, speculative).
- **Status:** seed → planned (exploration).

## 2026-11-13 · Twenty procedural games → eleven proposals
- **Main entry:** [`2026-11-13-pcg-games-proposals.md`](2026-11-13-pcg-games-proposals.md); page https://claude.ai/artifact/HLxMj8NRPTE7omTNjjswuA.
- **Status:** seed (proposals, nothing applied).

## 2026-11-13 · One-colour tiles for the world → cell zoom (salt_pilgrim)
- **Main entry:** [`mundo-islas/ideas/2026-11-capturas.md`](../../../mundo-islas/ideas/2026-11-capturas.md); images in `referencias-visuales/nuevas/2026-11-13-salt-pilgrim-tiles/`. Claudio wants to try this style for a first version of the cell zoom.
- 💡 **Relevant here:** monochrome glyph tiles tinted at stamp time. One `TileBase` per glyph plus a tint from biome or culture would let `TilemapAdapter2D` / Phase Q2 selection multiply variants without new sprites (Unity `Tilemap.SetColor` per cell, with the tile's colour flags unlocked). Not checked against the adapter code.
- **Status:** seed.

## 2026-11-12 · «Oil paint» by @blendi (painterly three.js), stability rules
- **Main entry in the web captures:** [`web/.../research/2026-11-capturas.md`](../../../web/claudiobustamante-site/Documentation~/research/2026-11-capturas.md) (https://patch.gg/blendi/oil-paint, MIT/CC0).
- 💡 **Relevant here:** every ground stroke belongs to one ground cell for good; LOD where one in four grows to stand for its neighbours and shrinks back in place when nearer, so nothing is ever swapped; draw order never depends on the camera. These are worth reading (`src/oilpaint/ground.js`) for chunked vegetation and the world → country → cell zoom. Not yet compared with Islands code.
- **Status:** seed.

## 2026-11-12 · Supermountains: collision, erosion and what the sediment feeds
- **Type and origin:** video, Mr. Science, «When Earth Had Supermountains» (25:33, ~Oct 2026), https://youtu.be/DUUFOGhMhVQ. Anonymous pop-science channel: cite the papers, not the video.
- **What Claudio said:** (sent the link with `/capturar`) «Guarda en todo lo que propones»
- **What it is:** two "supermountains" known only from zircons. **Transgondwanan** (~650–500 Ma, >8,000 km, up to ~1,000 km wide, stood >100 Myr) from the assembly of Gondwana; **Nuna** (~2.0–1.8 Ga), first supercontinent. Evidence: (1) U-Pb ages of detrital zircons in sandstones on five continents share one double fingerprint → one source (Squire et al. 2006, min. 3:43–7:54); (2) **lutetium-poor zircons** = grew next to garnet, stable only 40–50 km down in doubled crust → proxy for thick crust under big ranges; two spikes in the global database, almost nothing between 1.8 and 0.8 Ga (the "boring billion") (Zhu et al. 2022, min. 19:32–21:17, 23:39). Claim: erosion of a bare (pre-plant) range in the tropics delivered P, Fe and Ca to the sea → plankton → buried carbon → O₂ rise; Ca made skeletons easy (*Cloudina*, min. 13:00) → Cambrian explosion. Correlation only; the video says so (min. 17:08) and lists rivals (snowball Earth thaw, predators, developmental genes).
- **Facts worth keeping as rules:** "super" means length and lifetime, not height: crustal roots flow beyond ~9–10 km of relief (isostasy, min. 9:12). Erosion rate grows steeply with height and slope, and with rain (the monsoon side of the Himalaya erodes much faster than the Tibet side, min. 11:22). Without vegetation, slopes erode like a freshly cleared hillside (min. 11:46). The Himalaya sheds ~1 Gt/yr; given ~100 Myr of tectonic quiet, it becomes low hills (min. 1:40).
- 💡 **Possible use here (plates lab, after v6):**
  - **Range age as a parameter:** height and width rise while two plates converge and decay once convergence stops; a range's shape tells its age (sharp and narrow = young; low and wide = old). Cheap to fake per collision belt without simulating erosion.
  - **Sediment goes somewhere:** what the range loses becomes plains, deltas and shelf downstream (rain side first). Ties to the `FillDepth`/Priority-Flood lakes and to the canyon rule below (depth from relief).
  - **Height cap from isostasy:** clamp relief (~9 km equivalent); long collisions grow in length and width instead of height.
  - **Erosion rate modulated by moisture** (rain side vs. rain-shadow side), using the wind and humidity already in NoiseLab v6.
  - **Web explainer seed:** "the zircon as a clock and a depth gauge", see the web captures file.
- **Connects with:** web Islands Lab (`../../../web/claudiobustamante-site/Documentation~/research/2026-11-capturas.md`), videojuego-colonizacion, Trentren against Caicai (`../../../videojuego-colonizacion/historia/2026-11-capturas.md`), cuaderno-injusticia, climate sheet (`../../../cuaderno-injusticia/notas/2026-11-capturas.md`). Interest: emergence (rock → chemistry → life → rock).
- **Sources to check:** Squire, Campbell, Allen & Wilson (2006), *EPSL* 250, «Did the Transgondwanan Supermountain trigger the explosive radiation of animals on Earth?»; Zhu, Campbell, Allen & Burnham (2022), *EPSL* 580 (supermountains, oxygen and evolution); Raymo & Ruddiman (1992), *Nature* 359 (uplift and Cenozoic cooling).
- **Status:** seed, for the plates lab (after v6).
- **2026-12-08 · second capture (`/capturar -full`):** wrapped «Montañas que ya no están» (https://claude.ai/artifact/BQdUu5uR7MkU86hcpLyp15; source [`2026-12-08_supermontanas_wrapped.html`](2026-12-08_supermontanas_wrapped.html)); 13 frames to the general references, batch `referencias-visuales/lotes/2026-12-08.md` (i 3338–3350). Published 21-sep-2026.
  - **Field check (state at 2026-12-08):** every core claim is ⚖️ debated. Squire 2006 is a hypothesis nobody outside the group has tested. Zhu 2022: supported by the Eu-anomaly proxy (Tang et al., *Science* 2021), but 2024 papers question zircon trace-element crustal-thickness proxies, and the Grenville orogeny (~1.09–0.98 Ga, inside the «boring billion») may have been comparable to the Himalaya (one unreviewed preprint calls it possibly the largest ever). Neoproterozoic oxygenation: Stockey et al. (*Nature Geoscience* 2024) see a moderate rise, not a full event. *Grypania* date (~1.87 Ga) is right, its eukaryote status is not settled; Franceville (~2.1 Ga) is older; multicellular eukaryotes at ~1.63 Ga (Miao et al., *Sci. Adv.* 2024). Plate-tectonics onset is open (Palin et al. 2024). The video describes the papers correctly but overstates certainty.
  - **Engine proposals saved (Claudio, 2026-12-08):** vegetation cover in H2's erosion constant (`Hydrology_Module_Design.md` §5, D-H2-4); coastal nutrient field from H4's sediment (§7, D-H4-2, speculative); collision duration per boundary in Phase K (`PCG_Roadmap.md`, Phase K).

## 2026-11-04 · NASA ocean currents map («ríos invisibles», @desde_la_ciencia)
- **Type and origin:** link, Instagram https://www.instagram.com/p/DfSOVIoHCDW/ (@desde_la_ciencia; read via the embed page; date, full carousel and source not visible without login).
- **What it is:** animated NASA map of surface ocean currents and eddies (Gulf Stream; heat, rain and nutrient transport). Probably *Perpetual Ocean* (NASA Scientific Visualization Studio, 2012, ECCO2 model, 2005–2007), not confirmed. A model, not direct measurement.
- 💡 **Use here:** a second consumer for the flow field (see the potential-flow entry below): **ocean currents** as a stream function ψ damped near land with `CoastDist` (candidate C fits better at sea, where all land is the obstacle). A cold current along a coast gives coastal desert and fog, which would make Atacama a rule instead of the "declared trick" in the web climate page.
- **Connects with:** cuaderno-civilizaciones, Humboldt current and the changos (`../../../cuaderno-civilizaciones/notas/2026-11-02-mchap-2008-pescadores-de-la-niebla.md`); videojuego-colonizacion (currents the sea people know and the outsider doesn't; where wrecks drift).
- **Sources to check:** NASA SVS *Perpetual Ocean* (ID 3827); Menemenlis et al. (2008), ECCO2.
- **Status:** seed.

## 2026-11-03 · Potential flow and a Kármán vortex street (matheorem.s, Threads)
- **Type and origin:** image, screenshot of a Threads post by matheorem.s (2026-11-03): animation of Bernoulli's p + ½ρv² + ρgh = const. Top: Rankine oval (source + sink in a uniform stream). Middle: cylinder shedding a von Kármán vortex street (Strouhal fD/U = 0.2, Kármán spacing h/l = 0.281). Bottom: airfoil with pressure arrows. Post text truncated in the screenshot.
- **What Claudio said:** (no comment; «Ok a todo» to save it).
- **Caveat:** the post calls the cylinder flow "potential flow" that sheds vortices. Potential flow cannot shed vortices (no viscosity, no boundary layer; d'Alembert's paradox). The animation is potential flow plus point vortices added by hand at the Strouhal rate. The numbers are right (St ≈ 0.2 for Re ≈ 300–10⁵; h/l = 0.281 from sinh(πh/l) = 1). Good enough as a game trick, not as physics.
- 💡 **Use here:** (1) wind that goes **around** relief instead of a single sweep direction (`WindField` in NoiseLab, see the Ultra Water entry below): uniform stream + sources per obstacle, or a stream function solved around the land mask; divergence-free, so it pairs with the existing `isCurl` in `Runtime/Surfaces/FlowJob.cs`. (2) **Leeward cloud wakes** behind tall islands, with period from St (f = 0.2·U/D). Real Chilean example: cloud Kármán streets downwind of Alejandro Selkirk (Juan Fernández), NASA Earth Observatory images (not re-checked here).
- **Sources:** Milne-Thomson, *Theoretical Hydrodynamics*; Bridson, Hourihan and Nordenstam, «Curl-noise for procedural fluid flow», SIGGRAPH 2007 (obstacles in a divergence-free field).
- **Connects with:** web Islands Lab (`/labs/islands/climate`, possible "wind around the island" explainer).
- **Status:** seed. Architecture question opened the same day (how flow fits Islands); see the session answer.

## 2026-11-03 · Salt Pyramids of Caldera: yardangs in layered marine rock (Ladera Sur)
- **Type and origin:** 6 Instagram screenshots (Ladera Sur, saved to Claudio's «Islands» collection) + article: Jǒzepa Benčina Campos, «Pirámides de Sal: Las esculturas del viento ubicadas en el corazón del desierto de Atacama», Ladera Sur, 2025-05-29, https://laderasur.com/articulo/piramides-de-sal-las-esculturas-del-viento-ubicadas-en-el-corazon-del-desierto-de-atacama/ (read in full).
- **What it is:** Quebrada La Higuera, 32 km from Caldera. Soft Neogene marine rocks (Bahía Inglesa / Estratos de Caldera, ~11 Ma: sandstone, orange siltstone, bioclastic calcarenite, phosphatic breccia) weakly cemented with salts, carved by sand-laden wind into intermediate-scale **yardangs**, long axes NE–SW along the strongest winds (geologist Badith Muñoz). Hard layers stand out as ledges and caps (mushroom rock, photo 6); terraced pyramids (photos 1, 3). Salicornia in brackish channels (photo 5). Municipal protection since 2018; threats: 4×4s, fossil looting. Photo 4 (circular patterns by the sea) is likely the **orbicular granite** of Caldera (Santuario de la Naturaleza), a different site (inferred, not checked).
- 💡 **Use here:** (1) the **strata layer** already proposed in `playlist-pcg/cards-tier3.md` (tilted strata field), now with a hardness per layer: soft layers erode, hard ones leave ledges and caps. (2) **Wind erosion**: stretch hills along the wind direction (yardangs). Terrace quantisation already exists (`MapTunables2D`) but without hardness. Caveat: yardangs need finer resolution than a world map; maybe a material/visual layer, not a stage.
- **Sources (not checked):** McCauley, Grolier and Breed (1977) on terrestrial and Martian yardangs; Goudie (2007), «Mega-yardangs», *Geography Compass*.
- **Connects with:** videojuego-colonizacion (`../../../videojuego-colonizacion/historia/2026-11-capturas.md`); cuaderno-civilizaciones, changos coast near Caldera (Las Lizas, `conocimiento/pueblos/changos.md`).
- **Status:** seed.

## 2026-11-02 · Ultra Water: an eikonal shore-wave field (`shoreMap.js`)
- **Type and origin:** link, GitHub repo https://github.com/Humpalumps/Ultra-Water (Humpalumps, created 2026-10-28, MIT, three.js / WebGL2). Read from the README and file tree; `shoreMap.js` itself not yet read line by line.
- **What Claudio said:** «me interesa lo de shoreMap, para que lo anotes en las ideas pendientes de Islands. No sé si también servirá para el flujo de las nubes? De acuerdo con el shader, probablemente hay una mejor forma en Unity.»
- **What it is:** a real-time FFT ocean renderer (Tessendorf, 4 cascades), shore breakers, foam, caustics, underwater pass and buoyancy. Performance figures are the author's own (200+ fps on an RTX 3060, 60 fps on a mid-range phone), not measured here. The README says the design was argued out with a second agent and that earlier figures were 2–4× off: young code, treat as unproven.
- **The part that matters for Islands:** `src/water/shoreMap.js` computes a **travel-time field** by fast sweeping from the coast with speed c = √(g·depth), then derives wave direction, front curvature and a ray-tube shoaling factor. Fronts slow down, bunch up and refract around the bathymetry; coasts facing the swell get bigger sets; where fronts from two coast stretches meet (shocks) the waves fade out. It is a grid algorithm, deterministic and GPU-free, the same family as the distance-map validators (backlog n.º 1, `BfsDistanceField`), but with a continuous metric (Eikonal) instead of BFS steps.
- 💡 **Use here:** a **wave-exposure field** after `Stage_Shore2D`: per coast cell, how much swell arrives and from where. It would drive beaches on exposed coasts, sheltered coves and harbours, cliffs and sea stacks where energy is high, and where the sea people would beach canoes. Needs a bathymetry (sea-depth) field; the terrain height below the water level may already serve. Rendering stays out: Unity has its own water (HDRP Water System, flow maps), so the shader is not worth porting.
- 💡 **Clouds / moisture (Claudio's question):** NoiseLab v3's wind (`WindField` in `Samples/0.1.0-preview/NoiseLab/`) is already a sweep: one direction for the whole map, air carried line by line upwind. Fast sweeping is the generalisation when the wind **changes direction per cell** (deflected by ridges, funnelled through passes): solve the arrival time of sea air and carry its humidity along the characteristics, as `shoreMap.js` carries direction and shoaling. Caveats: the eikonal picks the *fastest* path, so air goes around peaks instead of over them (plausible for low air, wrong for orographic rain, which needs the climb); and wind needs an **anisotropic** speed (faster downwind), which plain fast sweeping does not handle without changes (ordered upwind methods, Sethian & Vladimirsky 2003). Moving clouds on screen are rendering, not generation: Unity side.
- **Sources:** Tessendorf, *Simulating Ocean Water* (SIGGRAPH 2001); Zhao, «A fast sweeping method for Eikonal equations», *Math. Comp.* 74 (2005); Evan Wallace, *WebGL Water* (caustics).
- **Connects with:** [`playlist-pcg/backlog.md`](playlist-pcg/backlog.md) (captures section); videojuego-colonizacion, the sea people's diving (`../../../videojuego-colonizacion/historia/2026-10-23-pueblo-del-mar-buceo-y-naufragios.md`).
- **Status:** seed.

## 2026-11-01 · Claudio's YouTube playlist «Geography» (8 videos)
- **Type and origin:** YouTube playlist, Claudio's own, unlisted (https://youtube.com/playlist?list=PLh20uEjObpMaQBpg39Pzikwd99QxUz8IU), ~2 h 43 min.
- **What Claudio said:** «Guarda y continúa con el resto.»
- **Inventory:** (1) *What's the Biggest Canyon on Earth?*, Atlas Pro, 11:46, `Ohb2JgT_SRc`; (2) *Tropical Places That Can Freeze*, Casual Earth, 20:15, `lMrK4_3aoU0`; (3) *A Hole Where You'll Freeze to Death*, Casual Earth, 9:01, `Jjzw2V6rlHw`; (4) *What Were Humans Doing 10,000 Years Ago?*, NORTH 02, 1:02:47, `ggKK93yC1Tg` (sponsored by a mobile game, no sources shown); (5) *Chinampas de México*, Andrew Millison, 17:24, `86gyW0vUmVs`; (6) *Why Half of this Country Lives on One Tiny Island* (Malé), hoser, 14:03, `ogcVrz2L008`; (7) *Creating a Realistic Fantasy Map*, The Fantasy Forge, 25:59, `HawxK2FWm3M` (**already carded** in [`playlist-pcg/cards-tier3.md`](playlist-pcg/cards-tier3.md)); (8) *Hike to Waqrapukara, Peru*, Matt Miller Film, 2:18, `DxtvIL0IHGA` (scenery only).
- **Read in full (transcripts):** 1, 2, 3, 4, 5 and 6; 7 was already carded; 8 has no speech (drone footage only).
- **Card, video 3 (cold-air pools):** at night the ground radiates heat, the air above it gets denser and drains downhill "like water" (1:45–2:05). In closed depressions it cannot leave: limestone sinkholes stay holes because water seeps into the rock and no stream cuts an outlet (2:38–3:30). Result: the Grünloch (Austria) recorded −52.6 °C, up to 30 °C colder than its rim, with a **reversed tree line** (trees shrink downslope until only alpine plants remain at the bottom, 0:42–1:02); Peter Sinks (Utah) −56.3 °C. Semi-closed valleys do it milder (California's Central Valley: orange groves on the upper slopes, valley floor one or two hardiness zones colder, 5:00–6:20). Endorheic basins and lava-dammed plains do the same (7:00–8:35).
- **Card, video 2 (tropical freezes):** cold-air damming: a shallow, dense cold air mass pools against the east side of a north–south range and is pushed toward the equator (5:50–6:45). Works best with a steep range plus a flat plain against it (the Andes and the Chaco: the *friaje*, 11:00–14:20; 2003, ~13,000 cases of severe hypothermia in Peru per the video). After a freeze, epiphytes die; mountain microclimates act as **refugia** for recolonisation (9:12–9:50). Single canopies shield seedlings from radiative frost (**nurse trees**, 18:30–19:30).
- **Card, video 5 (chinampas):** artificial raised beds in a shallow lake of an endorheic basin: willow-stake perimeter, woven reeds, plant matter and lake mud in layers; the willows (*ahuejotes*) root and fix the edge (4:44–5:40). Max ~12 m wide so every side touches water; three canal sizes (barge, canoe, irrigation-only) (7:17–8:20). Today ~2,200 ha left of "more than a hundred thousand" (a claim by the Arca Tierra founder, unverified; 10:07–10:17).
- **Card, video 1 (biggest canyon):** "biggest" depends on the metric: deepest Yarlung Tsangpo (~6,000 m, 500+ km); Colca and Cotahuasi (Peru) over 3,000 m from minor rivers, because they sit inside the Andes (1:55–2:18); longest is under the Greenland ice (750 km); submarine canyons are carved by dense, sediment-laden flows down the shelf (Congo, Hudson 640 km); largest area Bering Canyon (~30,000 km²), largest volume Zhemchug (~5,800 km³; the video says "3,000 kilometers" deep, a slip for ~2.6 km). Lesson for a generator: canyon depth comes from relief available (mountains), not river size.
- **Card, video 6 (Malé):** ~210,000 people on a 1.9 × 1.2 km island, over 40 % of the Maldives (5,000 in the 1920s); density from historical inertia (sultanate seat, first mosques) plus centralised services (hospitals, airport, port). ~1,000+ islands, ~190 inhabited, highest point 5.1 m, 80 % of islands under 1 m; aquifers salted, water from rain, desalination or imports; land reclamation (Hulhumalé) as the plan against the sea (10:40–13:50).
- **Card, video 4 (10,000 years ago, world tour):** geography-relevant bits: post-glacial sea-level rise (~7.5 m in 160 years per the video, 2:43) drowning Doggerland, Sunda and Sahul; a ~1 km stone wall in the Baltic to drive reindeer (4:32); the Green Sahara as a recurring cycle (19:52–20:24). Human-history content goes to cuaderno-civilizaciones.
- 💡 **Possible use here:**
  - **Canyon depth from relief, not discharge** (video 1): when rivers carve in Islands, cut depth should scale with the height of the terrain around the river, so short rivers in high mountains still make deep gorges.
  - **Sea level as a time parameter** (videos 4 and 6): one map at several sea levels (glacial, today, +1 m) is cheap with the percentage water threshold already in NoiseLab; exposes drowned land bridges and low atolls that vanish.
  - **Cold-air pooling term in `Stage_Biome2D`.** Today temperature only falls with height (`biomeLapseRate`, `PCGMapTilemapVisualization.cs:218`). Once `FillDepth` from Priority-Flood exists ([`playlist-pcg/backlog.md`](playlist-pcg/backlog.md) l. 54), subtract `k · FillDepth` (depth of the closed basin under its spill point) from temperature on dry depressions. Visible payoff: frost hollows and a reversed tree line inside craters and sinkholes. Same input as lakes and salt pans, so no new pass.
  - **Refugia / nurse-tree rule** for vegetation: seedlings survive frost under existing canopy; after a disturbance, recolonise from sheltered cells outward. Fits the cellular-automaton item of the backlog.
  - **Cold-air damming** needs air masses and wind direction: park it with the wind/orographic item, low priority.
  - **Chinampa operator** ("lower the low, raise islands" in shallow, closed, sediment-rich basins): settlement layer, not terrain; belongs to mundo-islas when there is a human layer.
- **Connects with:** cuaderno-civilizaciones (chinampas, friaje, Waqrapukara, video 4: `notas/2026-11-capturas.md`), videojuego-colonizacion (Malé, chinampas, north wind: `historia/2026-11-capturas.md`), Injustice_restructured (`05_debate/talking_points_IMP.md:497` uses the chinampas against the "nomadic tribes" talking point).
- **Status:** seed. All eight covered.

## 2026-11-01 · Claudio's YouTube playlist «PCG» (115 videos)
- **Type and origin:** YouTube playlist, Claudio's own, public (https://youtube.com/playlist?list=PLh20uEjObpMbB1qLm7WyLVmvWGIBYrJCH), saved ~2017–2026.
- **What Claudio said:** «Si, guardalo, pero tambien quiero analizar la colección […] Sobretodo me interesa recuperar información, técnicas, algoritmos e ideas que se pueden aplicar a Islands PCG y Noise»
- **What it is:** about half PCG (GDC and Roguelike Celebration talks, dungeon breakdowns, Unity tutorials, WFC, erosion), half world (evolution, speculative biology, geography, ancient cities). Titles and channels only so far.
- 💡 **Possible use here:** inventory grouped by theme, with what is already in research and what is new (Galak-Z, Plot and Parcel, Tom Betts, Nature of Order, Isaac, Nuclear Throne, UnitOfTime, Gun Game…), plus the proposed analysis (cards per video mapped to the technique library, cross-reference against code, ranked backlog) in [`2026-11-01-playlist-pcg.md`](2026-11-01-playlist-pcg.md).
- **Connects with:** web (emergence scene, Islands Lab), mundo-islas (RimWorld, Dwarf Fortress, narrative), videojuego-colonizacion (Kate Edwards, speculative biology).
- **Status:** Tier 1 analysed (2026-11-01) in [`playlist-pcg/`](playlist-pcg/backlog.md); Tier 2 analysed the same day (`cards-tier2.md`); Tier 3 the same day (`cards-tier3.md`: wind and rain shadow, `FillDepth` lakes, floodplains, reaction-diffusion, plates). Wrapped: https://claude.ai/artifact/2ENwKc2kpHJmcVvpCNfexa.

## 2026-11-18 — Final Fantasy VI maps as a NoiseLab view (images, fantasyanime.site)

- **What:** two screenshots of an Instagram/Threads post by fantasyanime.site, «Various maps from Final Fantasy VI (SNES)»: terraced plateaus with south-facing cliff walls, waterfalls and cave mouths; a floating-continent map over a sea of clouds. Images in `D:\Projects\_bandeja\capturas\2026-11-18-ff6-mapas\` (copyright Square Enix; reference only).
- **Claudio's question:** can NoiseLab maps be rendered with an FF6-style tileset?
- 💡 **Possible use here:** yes. Height quantized into a few terraces (the quantile bands), ¾ view where a higher plateau draws a wall of (level difference × k) tiles on its south edge (painted north to south), dual-grid autotiling for edges (~16 pieces per terrain pair), tileset chosen by biome, local rules for waterfalls (river over a wall, after hydrology H1) and caves. Added as a row in family B of [`NoiseLab_Views_Catalog.md`](../planning/exploration/NoiseLab_Views_Catalog.md). The hard part is the tileset, not the code; FF6 tiles only for private tests.
- **Connects with:** mundo-islas (zoom to the tile, world map as a 16-bit JRPG), web (tileset generated from a palette, like the araucaria sprites).
- **Status:** saved; after v6, with the other views. Possible quick web prototype with a placeholder tileset.

## 2026-11-23 — Painterly pixel-art landscape as a target for the local view (image, franek_pixelart)

- **What:** a pixel-art landscape from a Threads post by franek_pixelart (promoting a Steam game, not identified). Top-down with a slight tilt, no visible grid, ~12-colour indexed palette: speckled meadow in 3–4 greens, dark tree clusters with ink outlines and a shadow to the lower right, two cottages, a winding dirt path, water in a corner. Image: [`referencias-visuales/nuevas/2026-11-23-franek-paisaje/`](../../../referencias-visuales/nuevas/2026-11-23-franek-paisaje/README.md) (third-party; reference only).
- **What Claudio said:** «Cómo podemos generar un paisaje con este tipo de artstyle utilizando nuestro motor de generación procedural?»
- 💡 **Recipe with the current pipeline** (the data layers exist; what is missing is a renderer):
  1. **Data:** height + noise, biome (Phase M), lake/river (Phase L).
  2. **Ground:** per pixel, a continuous field (noise + moisture + height) quantized to 3–4 greens of an indexed palette chosen by biome; add high-frequency noise or Bayer dithering before quantizing for the speckle (the NoiseLab quantile bands, at pixel scale).
  3. **Trees:** Poisson/blue-noise points filtered by a low-frequency noise mask, so they form clumps; stamp generated sprites (ink outline, top-left light, cast shadow), sorted by Y. The web Flora generators already give role-based pixel palettes.
  4. **Houses and path:** houses on flat ground near water; path by A* over a cost field (slope + water), drawn with a 2–3 px ragged dirt brush.
  5. **Scale:** generate at ~128×96, upscale nearest-neighbour; fake the tilt by lifting each sprite by its height.
- **Open question:** the art direction (`web/.../reference/art-direction.md` §5) fixes Islands pixel art on a 16/32 grid with ink outlines; this is gridless, painterly pixel art (easier to generate per pixel, harder as tiles). Decide which is the game's style, or this one for the zoom-in and the grid for the world map. Note that the houses and path look hand-placed; the truly generable part is ground and clumps.
- **Connects with:** Phase W (zoom-in to a cell: this is a local view), Phase Q (biome would pick the ground palette instead of tiles), mundo-islas (salt_pilgrim capture of 2026-11-13, same "hand-composed villages" problem), web Flora Lab (tree sprites).
- **Further reading:** Lucas Pope, "Dithering on the GPU" (*Return of the Obra Dinn* devlog, TIGSource); Red Blob Games, "Making maps with noise" and "Poisson disc sampling"; Lospec palette list.
- **Status:** seed. After the ALWTTT demo and v7; a quick web Lab prototype with 2–3 variants (aesthetic gate) is the cheapest first test.

## 2026-11-23 — Western boundary currents, *Perpetual Ocean* style (images + Instagram link)

- **Type and origin:** four phone screenshots (two identical) of an Instagram carousel, https://www.instagram.com/p/DfSOVIoHCDW/, by desde_la_ciencia (2026-11-03; read later via Chrome: credits «la NASA» but does not name the piece). Style of NASA SVS *Perpetual Ocean* (ECCO2); by the regions shown, likely *Perpetual Ocean 2: Western Boundary Currents* (https://svs.gsfc.nasa.gov/5425, 2025; unconfirmed). Original: SVS 3827 (2012). Images in [`referencias-visuales/nuevas/2026-11-23-perpetual-ocean/`](../../../referencias-visuales/nuevas/2026-11-23-perpetual-ocean/README.md).
- **What Claudio said:** nothing beyond sending it (same family as the mapped.earth capture of 2026-11-19, above).
- **What it is:** white streak lines on blue ocean over natural-colour land: Kuroshio and the Indonesian seas, the Gulf of Mexico Loop Current and Gulf Stream, a close-up of eddies.
- 💡 **Possible use here:**
  - **Visual test case for the v6 Stommel currents:** narrow fast western boundary currents (the model gives ~7× the interior; `Fluids_Module_Design.md`) against Kuroshio and the Gulf Stream.
  - **The known limit** (ψ = 0 on all land, no net flow between landmasses): the Indonesian throughflow is the real counter-example and the case for Godfrey's island rule (1989).
  - **Eddies:** Stommel is smooth; rings and eddies would come from curl noise on top (option C) or noisy streamlines.
  - **Palette** for the «currents in streaks» (LIC) view: white on blue with natural land, as an alternative to the SST colouring of mapped.earth.
  - **Web (Islands Lab page on ψ, gyres, Atacama and Humboldt):** contrast western boundary (narrow, fast, warm: Kuroshio) with eastern boundary (wide, slow, cold: Humboldt).
- **Further reading:** Stommel (1948), *The westward intensification of wind-driven ocean currents*; Godfrey (1989), island rule; SVS 5425 versions (temperature, salinity, below 600 m).
- **Status:** seed; test case when currents are revisited (island rule). Credit NASA SVS, not the post, if ever used publicly.
