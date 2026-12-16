# River mouths: widening, muddy water and bars, for H5d (2026-12-16)

Research note, not authority. For PL-14 H5d (`../planning/active/Hydrology_Module_Design.md` §7c). Asked by Claudio: the three effects at once, with research before, and Burst and parallel work in mind.

Legend: ✓ read in the source or our own run · ~ search summary only.

## What exists, and what was taken

| Effect | Source | What it says | Use here |
| --- | --- | --- | --- |
| Muddy water, shape | ✓ [CSDMS *Plume*](https://csdms.colorado.edu/wiki/Model_help:Plume) (Syvitski, Hutton) | Closed form, no steps: a jet with a core, spread by `C1 = 0.109` (Albertson et al. 1950), bent by the coastal current; the sediment falls as `exp(−λt)` | The idea: time since the mouth decides how much is left. Its formula goes through capes and bars, so the time is found on a grid instead |
| Muddy water, size | ~ [Warrick and Fong 2004](https://pubs.usgs.gov/publication/70027527) | Area of plumes ∝ area of the basin to the power 0.65 on average, over six orders of magnitude | `km² = 4.3 × Q^0.65`. **Ours:** the water in place of the basin |
| Muddy water, one number | ~ [Mississippi plume](https://www.researchgate.net/publication/228433439_Effects_of_River_Discharge_Wind_Stress_and_Slope_Eddies_on_Circulation_and_the_Satellite-Observed_Structure_of_the_Mississippi_River_Plume) | Some 2,700 km² over 20,000 m³/s | Gives the 4.3 |
| Muddy water, what moves it | ✓ (abstract) [Baldoni et al. 2022](https://strathprints.strath.ac.uk/81667/1/Baldoni_etal_ECSS_2022_A_comprehensive_study_of_the_river_plume_in_a_microtidal_setting.pdf) | The river makes it; the wind moves it along the coast | The sea of H5a (wind and swell) carries it |
| Bar, where | ✓ the same *Plume* page | The core of the jet ends at 1 ÷ (√π × 0.109) = 5.18 widths of the mouth | The bar is there. **Ours:** that the end of the core is its place |
| Bar, with waves | ~ [Nardin and Fagherazzi 2012](https://acswebcontent.acs.org/prfar/2012/Paper12128.html) (report of the authors) | Up to 35 % closer; waves at 45–60° bend the mouth | Both, by how much the waves win |
| Bar, how high | ~ [Edmonds and Slingerland 2007](https://agupubs.onlinelibrary.wiley.com/doi/full/10.1029/2006JF000574) | It stops growing with 40 % of the depth or less over it | It stays under the water |
| Widening | ~ [Coastal Wiki](https://www.coastalwiki.org/wiki/Morphology_of_estuaries) and Davies and Woodroffe, by way of it | Width falls by e in a length; that length ÷ the width of the mouth goes from 7 (strong funnel) to 434 (almost none) | 7 |
| Widening, who does it | ~ [Nienhuis et al. 2018](https://research-portal.uu.nl/en/publications/future-change-to-tide-influenced-deltas/) | Tides open the mouths; with rivers or waves alone they are about as wide as the river | There are no tides here: the width is a slider, narrower where the waves win |

Not found: a law of area against water for the mud of small rivers. Two searches gave nothing for the width of a mouth without tides.

## Ways looked at

| Way | Cost | Why, or why not |
| --- | --- | --- |
| The closed formula, per pixel | Least | Crosses land and bars; the mud would show behind a spit |
| Advection and diffusion, step by step | Hundreds of steps per mouth | The map needs the settled state, not the film |
| **First time the water can reach each cell** (chosen) | One pass per mouth | Goes round capes and through the gaps of the bars. With the sea carrying it, the time of a step is that of a swimmer in a river, exact in each of 16 directions |

## Cost, decided before writing it

- One job per mouth, one thread, all at once. The grid is always 128 × 128 and its cells grow with the river, so a great river costs the same as a small one, and the worst thread is never far behind the rest.
- Tied to the mouth and kept: moving the map makes nothing again. The colour is cut out of it by rows, in parallel, only in the rectangle each mouth touches.
- Only + − × ÷ √ in `double`: the same bits in C# and Burst. `pow` once per mouth, in C#, for its size.
- What costs is reading the ground in the main thread (the noise and the erosion, some 10 ms a mouth), not the mud: that is the next thing to look at if it is slow on the phone.

## Measured (PC)

- 1 to 2 ms with Burst for the slowest mouth and 8 to 16 without; 36 mouths in each of ten seeds, 0 cells differ.
- The area made is at most 0.85 to 1.10 times the one asked for: the land takes part of it. At *Mouths* 0.1 / 0.25 / 0.5 / 1 a river of 14,592 m³/s gets 418 / 1,040 / 2,099 / some 4,000 km².
- A step of the map, medians of eight, without and with: 79 and 96 ms at 20 km, 108 and 139 at 78 km, 170 and 174 at 313 km.
- With the slider at 0, 260 of 260 reference pictures are the same bits. Moving the map, or any slider, gives 0 pixels different from a fresh start.
- S22 (report of 22:21, 2026-12-16): 3 ms with Burst for the slowest of 36 mouths, 4 without, 0 cells differ; one new mouth, 43 ms with its ground.

## Limits

- No tides, so no great estuary and no mud going in and out. No flood and drought: it is an average year.
- The bar is a shape, not sand that was counted: it does not take from what *Sand* lays.
- The waves push the mud, not the ocean currents.
- A river whose last bend runs along the shore lets its mud out at its last bend.
