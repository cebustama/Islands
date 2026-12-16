# Sand moved by the waves: what exists, and two prototypes for H5b (2026-12-16)

Research note, not authority. For PL-14 H5b (`../planning/active/Hydrology_Module_Design.md` §7b). Status: B chosen (Claudio, 2026-12-16), with the bay heads of A as a second round; in the app as `NoiseLab.Sand.cs`.

Legend: ✓ read in the source or our own run · ~ search summary only.

## What exists

| Source | What it does | Licence | Use here |
| --- | --- | --- | --- |
| ✓ [CEM](https://github.com/csdms-contrib/cem) (Ashton and Murray), C, read in `cem/cem.c` | Grid of 100 m cells with a fraction of sand. Shadow by walking against the wave; transport by angle, held at its maximum (45°) where the coast turns from low to high angle; a bar narrower than 350 m is pushed inland | MIT | Reference for method A |
| ✓ / ~ [ShorelineS](https://github.com/danoroelvink/shorelines) (Roelvink et al. 2020, [paper](https://www.frontiersin.org/articles/10.3389/fmars.2020.00535/full)) | The coast as lines of points; spits, splits, merges; minimum bar width measured along the wave (100–200 m in its tests) | LGPL-3.0 (GitHub) | Ideas only, no code copied |
| ~ [COVE](https://cove-model.github.io/Documentation/) (Hurst et al. 2015) | Lines of points; bays between headlands | GPL | Ideas only |
| ~ Graphics | No paper found that makes spits or lagoons (one search) | | |

Number to check against, ~: [2149 barrier islands, 20,783 km of coast, some 10 km long on average](https://bioone.org/journals/journal-of-coastal-research/volume-27/issue-2/09-1190.1/Open-Ocean-Barrier-Islands--Global-Influence-of-Climatic-Oceanographic/10.2112/09-1190.1.full) (Stutz and Pilkey 2011).

## Prototypes (real coasts of the test map, `2026-12-16-sand-prototype/`, picture `H5b_propuesta.png`)

- **A. Step by step, after CEM** (`a1.py`; our own code, cells of 2.4 km, 1500 steps). Sand leaves each river, goes along the coast by the 16 directions of H5a, with shadow. Sand is conserved.
  It fills the heads of the bays. **No spits** in our runs. 28–51 s per window of 940 km (Numba, one thread). This is our version: CEM itself was not run.
- **B. The beach line between headlands** (`b3.py`, cells of 1.2 km). The line is the edge of the sea where a disk of 90 km fits (a closing of the land). Sand fills it from each river, easily with the drift and with
  effort against it, until it is spent; it stops in deep water. Little sand: loose spits. More: bars that close lagoons. 2–3 s per window in Python; not measured in Burst.
  Sand is counted cell by cell (laid = asked to within 0.03 cells × height while there is room).

**Amounts.** `waveSwept` is 11.3 cells × height on the planet at `dl=0.8;wv=1`. All of it is far more than the beaches hold: the useful range is ~0.5 to 5 % of it. The rest would be mud for the deep sea (the share is
our choice, not checked).

**Limits of B.** The place of the line is geometry, not waves: the waves decide how much sand, which way it goes and how wide the beach is. The instability that makes flying spits on a straight coast is not there.
Mouths of lagoons come from noise fixed to the window (the app would fix it to the world).

## Shading at 78 km (D-HZ-8)

`sh=1`, `2` and `3` on the plain of the test map are almost the same picture: there is no slope to shade. More strength does not fix the flat green there.

## In the app (2026-12-16, PC)

Disk 78 km, beach up to 6.3 km wide, 39 km from the old coast at most. 30 ms of Burst per river and some 50 ms to read its ground. km² of sand on the test planet (`s=88775`, `dl=0.8;wv=1` unless said):
*Sand* 0.2 / 0.4 / 0.6 / 0.8 / 1: 5,701 / 21,821 / 47,618 / 80,339 / 117,436. At *Sand* 0.4, *Waves* 0.5 / 2 / 3: 5,616 / 58,366 / 82,186; *Deltas* 0.4 / 1: 6,325 / 33,165.

## Scale of a view to walk in (asked by Claudio)

From 1250 km, six steps of ×4 give 305 m across: at 256 cells, 1.19 m each. No standard: ✓/~ Dwarf Fortress about 2 m, D&D 5 feet, Factorio 1 m, Cataclysm DDA «roughly» 1 m (a developer, in its forum).
Before going under 20 km: `float` world coordinates step by 2.4 m (2⁻¹⁹ views of 1250 km) beyond x = 16, a pixel of 4.9 km across at 512 is 9.5 m. So positions have to be whole cells plus a remainder, or `double`.
