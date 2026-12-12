# Erosion at planet scale: preliminary scan (2026-12-12)

Asked for by Claudio before H2a (PL-14): is our plan near the state of the art, and which parameters give
looks that differ? Reference material, not authority. What was built: `NoiseLab.Erosion.cs`.
Made by a search agent in one pass; the **status** column says what was really read. No videos were watched.

## Verdict
- The core (implicit stream power law, `n = 1`, from the coast upward) is the standard scheme: Cordonnier 2016 without uplift; the `F` form checked by us in Barnes 2018, Algorithm 6.
- Closest published thing to our *Age*: Tzathas 2024 (time is a direct parameter, no uplift needed). Not adopted: changing the time can move the valleys, and deposition is hard to add (their own limits).
- Our old report `PCG Techniques/Reports/2a…erosion.md` covers droplets, thermal and shallow water: close-up terrain, not a planet of 39 km cells.

## Taken now (H2a)
| Idea | Source | Ours |
| --- | --- | --- |
| Receiver chosen at random, fixed per cell | Tzathas 2024 | *Wander*: each slope × (1 − wander · random). No `pow`, same bits with and without Burst |
| Age as kept moments of one run | own inference | 9 moments of 16 steps |
| Exponent of the water as a look | own inference | *Canyons*, m 0.125–1, scaled to 1 at 1,000 m³/s |
| Rock hardness | Schott's 2023 shader | *Rock* (regions) and *Layers* (beds by height) |
| Cap on sharp ridges | Cordonnier 2016 | a small wearing-down toward the neighbours' mean (simplified; never raises a cell) |
| Nothing is cut under a lake | Landlab (summary of its code) | yes; its way out is cut, so lakes drain |

## For later
1. **Base level as a parameter:** erode with a lower sea and raise it again = rias and drowned valleys; a falling sea = canyons. Cheap, high surprise. Needs the fixed coast (D-H2-6) to be reopened.
2. **Fine gullies on the slopes** (Johansen 2026 filter): what 39 km cells cannot show.
3. **Deposition** (Yuan 2019, term G), or first lakes filled with sediment.
4. **Uplift**, with the plates. 5. Water split among several neighbours (Schott's shader; Freeman, p = 1.1). 6. New routes only every k steps (no source tests it).
7. Fjords: true glaciers are heavy (Cordonnier 2023); a fake one by latitude is possible.

## Sources
| Source | Gives | Status |
| --- | --- | --- |
| [Barnes 2018](https://arxiv.org/pdf/1803.02977) | the scheme, restated | method read |
| [Cordonnier et al. 2016](https://www.cs.purdue.edu/homes/bbenes/papers/Cordonier16CGF.pdf) | uplift + stream power, slope caps | nearly full |
| [Tzathas et al. 2024](https://www-sop.inria.fr/reves/Basilic/2024/TGSC24/Analytical_Terrains_EG.pdf) | analytical age, random receiver | nearly full |
| [McDonald & Cordonnier 2026](https://erosiv.studio/assets/geotransport/2026_siggraph_geomorphological_transport.pdf) | limits of stream power on grids; 1–10 min a run | partial |
| Schott [2023](https://github.com/H-Schott/StreamPowerErosion), [2024](https://github.com/H-Schott/MultiScaleErosion) | rock noise, multi-flow, detail by levels | methods read (see below) |
| [Johansen 2026](https://blog.runevision.com/2026/03/fast-and-gorgeous-erosion-filter.html) | gully filter per point | most |
| [FastScapeLib](https://fastscape.org/fastscapelib-fortran/) | equation with deposition | docs partial |
| [Frozen Fractal 2025](https://frozenfractal.com/blog/2025/6/6/around-the-world-23-hydraulic-erosion/) | diary of erosion on a world map | nearly full |
| [McDonald 2023](https://nickmcd.me/2023/12/12/meandering-rivers-in-particle-based-hydraulic-erosion-simulations/) | momentum makes meanders (H3) | partial |

## The three papers Claudio got (2026-12-12): methods read, results sections only in part
Files in `D:/Projects/_bandeja` (not in the repo): `2022-uplift-author.pdf`, `2024-MultiScaleHydro-Author.pdf`, `ContinentalDeposition.pdf`.

- **Yuan et al. 2019 (deposition).** One more term and one number, G: what is worn upstream settles downstream, `h_i = (b_i − G/(p·A_i) · Σ_up h_j + F_i·h_rec) / (1 + F_i)`, repeated (Gauss–Seidel) in the same order of cells. G = 0 is our scheme. About 1 pass for small G, up to ~12 for G = 2 (their Fig. 2); it always converges for G/p ≤ 1. Deposits can be softer than rock (their K_fs). **Fits us best:** same order, same receivers; gives plains, fans and filled lakes. Cells would rise, so the «nothing rises» check changes into «the land's mass balances».
- **Schott et al. 2024 (detail).** Raise the resolution ×2 at a time and, at each size, a few passes of stream power (slope and water capped, so there are no slits), talus slope and deposition; hardness as fractal noise against self-similar valleys; finally restore the peaks. It runs on the GPU, with thousands of passes: not portable as it is. The idea is: one or two levels over the **view** only, guided by the planet grid's rivers. Water split with exponent 1.3.
- **Schott et al. 2023 (uplift).** Do not draw the mountains: draw where the ground **rises** and let the rivers carve them. Asymmetric ranges, faults, warps. For us: uplift from the convergent borders of the plates (already in NoiseLab). With uplift the relief tends to a balance instead of to a plain, so Age stops meaning only «worn down».

Proposed order: deposition → base level (rias) → uplift from the plates → detail in the view (with PL-7).

## Worth getting by hand, in order (1 to 3: got)
1. Schott 2023, [HAL](https://hal.science/hal-04049125/document) (free; blocks automatic readers).
2. Schott 2024, [HAL](https://hal.science/hal-04565030v1/document) (free; same): best guide for fine detail.
3. Yuan 2019, [HAL](https://hal-univ-tlse3.archives-ouvertes.fr/hal-02136641) (probably free): deposition.
4. Braun & Willett 2013, *Geomorphology* 180–181 (paywalled): not needed any more to go on.
