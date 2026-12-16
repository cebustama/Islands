# River delta simulation: state of the art for H4b (2026-12-15)

Research note, not authority. Asked by Claudio before deciding H4b (PL-14, `../planning/active/Hydrology_Module_Design.md` §7). Builds on
[`2026-11-17-meanders-deltas-hydrology.md`](2026-11-17-meanders-deltas-hydrology.md).

Legend: ✓ read in the paper, code host or our own run · ~ abstract or search summary only · ? not checked.

## Answer

1. No ready-made delta generator fits. Nothing found for Unity/Burst, and no GPU DeltaRCM.
2. The best idea is ✓ Ke, Shaw, Mahon & Cathcart (2019): water over a delta front follows **Laplace's equation**. Our prototype had already got there
   by trial; now it has a source.
3. On that water surface no random parcels are needed. Its level has no loops, so the water can be shared from cell to cell in one ordered pass
   (method C below): deterministic, 4 times faster than the parcels in our test.
4. The meander work helps as a **second layer** (bends on each arm), not for splitting.

## Models

| Source | What it does | Use here |
| --- | --- | --- |
| ✓ [DeltaRCM, Liang et al. 2015](https://esurf.copernicus.org/articles/3/67/2015/esurf-3-67-2015.pdf); [pyDeltaRCM](https://github.com/DeltaRCM/pyDeltaRCM) (MIT, active) | Parcels of water and sediment on a grid; channels, splits and jumps emerge | Reference. [Its paper](https://joss.theoj.org/papers/10.21105/joss.03398.pdf) gives ~2 h for one run of 4000 steps. Our literal port: 2–5 min and almost no land at 2.4 km cells |
| ✓ [Ke et al. 2019](https://www.osti.gov/servlets/purl/1598314), *JGR Earth Surface* | Channels are the inside of a moving boundary. Laplace outside; the boundary advances with stress to a power (1–2.5). Higher power or threshold: fewer channels | **Theory for H4b.** Solved with boundary elements; sediment is not followed after it is torn off. The authors call it exploratory |
| ✓ [Seybold, Andrade & Herrmann 2007](https://arxiv.org/pdf/0711.3283), *PNAS* | Water level and ground on a lattice; conductivity from depth; one erosion/deposition law with two thresholds | Grid, local rules, suits Burst. Needs many steps; gives bird-foot and other types. Second option if we want sediment for real |
| ✓ [RAFEM, Ratliff et al. 2021](https://par.nsf.gov/servlets/purl/10252503) ([code](https://github.com/katmratliff/rafem), MIT, last push 2020) | One channel that rises over its plain and jumps; coupled to waves (CEM) | For lobes through time and for H5b. One channel only: no splits |
| ✓ [Fischer et al. 2022](https://cgvr.cs.uni-bremen.de/papers/cgi22/TR.pdf), graphics | The only graphics paper read with explicit deltas: a local flow map from a river cell, several coast cells as outlets, paths back to it | Cheap fallback: a tree drawn backwards. No water or waves |
| ~ [Valencia-Rosado et al. 2022](https://doi.org/10.1109/access.2022.3140226) | L-system skeletons and a neural network for the picture | No: trained on data; no code found |
| ~ [Schott et al. 2024](https://h-schott.github.io/p/mserosion) ([code](https://github.com/H-Schott/MultiScaleErosion), MIT, C++) | Multi-scale erosion and deposition on the GPU | For relief and fans (HZb). Deltas not mentioned |
| ~ [Kim et al. 2007](https://gamma.cs.unc.edu/FRAC/laplacian_small.pdf) | Fast Laplacian growth (lightning), power η controls branching | The graphics twin of Ke. Useful if method B is taken up |

## Code to look at, videos

- ✓ [silt](https://github.com/ramenprotokol/silt) (MIT, Zig/WASM, [live](https://silt-62k.pages.dev)) and [delta-sim](https://github.com/chasebuilds/delta-sim) (MIT,
  WebGL2): virtual pipes (Mei 2007). Good toys; silt's README calls its deltas «modest», 15–20 cells of new coast.
- ✓ [Hydraulic-Erosion](https://github.com/SebLague/Hydraulic-Erosion) (MIT, C#) with its [video](https://www.youtube.com/watch?v=eaXk97ujbPQ): droplets on land, no deltas.
- ~ [SimpleHydrology](https://github.com/weigert/SimpleHydrology) (GitHub shows no licence: do not copy) and [soillib](https://github.com/erosiv/soillib) (LGPL-3.0): momentum makes meanders;
  [the post](https://nickmcd.me/2023/12/12/meandering-rivers-in-particle-based-hydraulic-erosion-simulations/) only mentions deltas in passing.
- ? Videos not watched: [Fluvial Erosion: Delta](https://www.youtube.com/watch?v=5dC1dTi1YDY) (Aitzol Muelas, 2015, GPU pipes) and
  [river delta with World Machine](https://www.youtube.com/watch?v=ZGdhfzMoTA0) (Geekatplay, 2013).
- No step-by-step tutorial for splitting channels was found.

## Numbers to check ours against

- Angle where a channel splits: mean ~ [70.4° ± 2.6°](https://scholarworks.uark.edu/etd/1890) in ten deltas, theory 72°; ✓ [74.0° in 40 deltas against 55.0° in 40 inland fans](https://esurf.copernicus.org/articles/14/211/2026/esurf-14-211-2026.pdf).
  ~ Over longer reaches the arms bend toward each other and [the angle falls](https://arkansasresearch.uark.edu/geologists-research-will-help-government-agencies-plan-for-sustainable-development-in-sensitive-areas).
- Distance to the first split ~ [ten channel widths](https://data-ww3.ifremer.fr/BIB/Jerolmack_Swenson_GRL2007.pdf) for mouth bars; the same source says that does not explain the large arms. At our scale (cells of 4.9 km) we only draw those.
- Waves: ✓ [Broaddus et al. 2022](https://efi.eng.uci.edu/papers/efg_244.pdf): the number of mouths only falls once waves pass **~10 % of the sediment flux**; wave-dominated deltas have on
  average less than half the mouths and smoother coasts. *Ours, without tides:* share = 1 / (1 + R), so 10 % is **R ≈ 9**. The flux balance explains only 35 % of the variance: the rest is local.

## What we measured (same data of the test map, largest delta, cells of 4.9 km; Numba, one thread, PC)

Pictures: [`2026-12-15-delta-prototype/H4b_metodos.png`](2026-12-15-delta-prototype/H4b_metodos.png). Scripts beside it (inputs came from the probe, `mdump`).

| Method | Time | For | Against |
| --- | --- | --- | --- |
| A. Parcels on the Laplace surface | ~600 ms | Full fan | Random; noisy network that has to be cleaned |
| B. Moving boundary on our grid (after Ke) | ~1200 ms, up to 2800 | Clearest tree | Slowest; with the final coast fixed the arms can run along the shore; smaller rivers are left out |
| **C. Ordered sharing with memory** | **~150 ms** | Fan; all rivers; no randomness; one power goes from many arms to few | No sediment; arms split near the apex and angles look narrow (not measured) |

C: solve Laplace once (rivers in, sea 0, no flow through old land); sort the cells by level; 40 times: hand each cell's water to its lower neighbours by slope × depth^θ, then
depth grows where water passed. Land is opened in steps, from the rivers outward. **Not in these times:** the Laplace solve, drawing, Burst, the S22.
Of the water, 0.1 % was lost; probably at the edge of the cut-out (not checked).

## In Burst

- One job per delta, all deltas at once, as the tiles of *Gullies*. One delta is one thread; that is enough at 150 ms.
- Laplace: red-black sweeps (each colour only reads the other: same bits in any order) from coarse to fine. Cost to be measured.
- Sharing: one ordered pass; `double`; ties broken by cell index. No `pow`: mix `q` and `q·√q`, so C#, PC and phone agree.
- Keep the result per delta; pictures only draw curves.

## Meanders

`meander.js` / H3 moves **one** line and cannot split it. What serves: resampling and smoothing of curves, neighbour search, and the migration itself on each arm with its ends
fixed, to give bends and oxbows in the 78 km picture. That is H3 on the arms, after H4b.

## Open

- Split angles and number of mouths of C against the numbers above. · The map of R to θ (proposal: full branching from R ≈ 9 up, few arms at R ≤ 1). · Coast movement in km.
