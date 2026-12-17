# Closer than 20 km: places to the unit, and the 4.9 km picture (HZc, PL-14)

Research before the technique, as `project_instructions.md` asks. 2026-12-16. Design: `planning/active/Hydrology_Module_Design.md` §5c.

Marks: ✓ read in the source · ~ from a search summary, not read · ✎ ours (measured or chosen here).

## The problem

- ✎ A `float` steps by 2.4 m beyond x = 16 (2⁻¹⁹ of a view of 1250 km). A pixel of the 4.9 km picture is 9.5 m; of the 1.2 km one, 2.4 m.
- ✎ The noise of `Runtime/` takes `float` positions (out of scope), so heights cannot be asked for at exact places closer than that.
- ✎ Nothing in the pictures was shorter than 610 m (a cell of *Gullies*). At 4.9 km the 20 km picture, read at more points, is flat stains (picture in the session of 2026-12-16).

## What exists

- ~ Large terrains are cut in tiles, each with local coordinates, and positions inside a tile stay in single precision (Lindstrom et al. 1997, Reddy et al. 1999, as cited in a survey found by search).
- ~ Godot and Terrain3D offer builds in double precision; shaders stay in single. Unity has no built-in answer (forum).
- ~ *Procedural Riverscapes* (Peytavie et al. 2019, CGF 38(7), DOI 10.1111/cgf.13814): river beds carved by elevation modifiers of compact support along the course; width, depth and shape from the terrain and the kind of river. Only the abstract was read. PDF: https://www.cs.purdue.edu/homes/bbenes/papers/Peytavie19CGF.pdf
- ~ Natural levees: from a fraction of the width of the channel to over 10 times; their height is set by the flood stage, not by the width (Adams, Slingerland & Smith 2004; Smith et al. 2009; PMC7780550).
- ~ Dunes: height and spacing go together, linearly (Lancaster 1982, Skeleton Coast, r = 0.89); linear dunes of the Kalahari 6–20 m tall, 110–1050 m apart. Simulation: *Desertscape Simulation* (Paris et al. 2019, DOI 10.1111/cgf.13815).
- ✓/~ Cell of a walking view in other games: in `2026-12-16-sand-along-the-coast.md`, «Scale of a view to walk in».

## Ways compared

| Way | For | Against |
| --- | --- | --- |
| `double` in everything that reads heights | One code path | Eight modules and their jobs change, the approved bits are at risk, and the noise is still `float` |
| Floating origin (move the world, keep small numbers) | Usual in games | The noise hashes world positions: moving the origin moves the noise |
| **Tiles of the 20 km stack on 38 m cells, read with a curve at whole units; new detail on a lattice of whole cells** (chosen) | No module changes; 2⁻¹⁵ of a view is exact in `float` up to x = 32; the detail is exact anywhere and wraps round the planet | What the stack draws under 38 m (a bank) is blurred, so banks are added apart; what is painted over the heights still reads the `float` corner |

## What was built

- Unit: 2⁻²¹ of a view, 0.596 m. The planet is 2²⁶ units round. The ladder ×4 gives 20 km → 4.9 → 1.2 → 0.305 km; at 256 cells the last is 1.19 m a cell (chosen by Claudio over 1 m exact, which would shrink the planet by 16%).
- The view keeps `offset` (float, 1/1000 of a view) and a remainder in units (`xf=` in the code). Old codes have none: 31 hashes of the view and of the 313, 78 and 20 km pictures, six windows, identical before and after ✎.
- Tiles: 256 cells of 38 m (9.8 km) plus a margin of 16 (one cell of *Gullies*). Heights, raw, sand, bars. 16 kept, about 1 MB each.
- Shore: where land ends in a step, the curve's line between land and water followed the squares of the cells. The side of each pixel is read apart, from the side of the cells, smoothed.
- Relief of *Ground* (`gd=`): gradient noise on whole cells, waves of 1.2 km down to eight pixels, each half as tall as the one before (same slope at every size). Taller on slopes; none under water; fades at the shore. Amplitudes by eye, from the sizes of *Gullies*.
- Banks: for the shading only, land is raised over the water of the rivers drawn.
- Shading of the 4.9 km picture ×4 against the rule of the others (by eye); closer, the same slope keeps the same shade.

## Measured ✎ (PC, probe project, Burst; 2026-12-16)

- 4.9 km picture: 4 tiles in 58–63 ms once the rivers' caches exist (492 ms for 2 tiles when sand and mouths are new); read at the pixels 8–12 ms with Burst, 280–310 ms in plain C#; 0 of 262,144 points differ.
- Moved a quarter with the tiles made again: 0 heights change. Moved 128 pixels: 0 pixels of the picture change.
- Arrow keys: 71–95 ms a step, all of the picture.
- Largest step across the edge of a tile 0.000113, just inside 0.000118: no seam.
- Relief of *Ground* 0.5 on a plain: mean 0.00004, at most 0.0008; 0 points change between land and sea.
- The 1.2 km picture (added the same night): moved 128 pixels, 0 pixels change; 168–195 ms a step of the arrow keys beside a river 800 m wide, most of it stamping the river. Shading: the same slope gives the same shade at 4.9 and at 1.2 km.
- Not measured: the S22.

## Limits

- Painted layers (rivers, old courses, muddy water, climate, lakes) read the `float` corner. Checked afterwards: the corner is a whole pixel (16 or 4 units) and a `float` holds every even unit up to x = 16, so at 4.9 and 1.2 km it is exact, and so are the middles of the pixels. At 305 m (pixels of one unit) the middles are not: those readers need whole units before that picture.
- At 1.2 km the old courses of the meanders show the straight sides of their polylines.
- The relief is noise, not erosion: no small valleys that drain. Levees, dunes and the banks as height (not only as shading) are not made.
- No relief on land at the level of the sea (deltas, sand): the fade at the shore takes it.
- With *Ground* at 1 a faint weave shows on steep land (eight slopes per corner).
