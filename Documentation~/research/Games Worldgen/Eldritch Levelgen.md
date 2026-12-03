# How Eldritch builds its levels

**Eldritch (Minor Key Games, 2013) builds each level in three passes: a 3D maze grown with a tuned version of Prim's algorithm, handbuilt voxel modules dropped into the maze cells, and entities placed by spawners and rules.** It is a **maze-skeleton + module-kit constructive generator**: the maze decides topology, the modules carry all the authored shape and art, and a small set of placement rules turns topology (number of exits per cell) into gameplay. It is the closest relative in this catalogue to Islands' Phase E layouts and to the "path first, then templates" proposal.

Source: David Pittman, «Procedural Level Design in Eldritch», GDC 2015 (https://youtu.be/BYN0PJOdvzs, 50 min), watched in full on 2026-12-02 with frames in the visual catalogue (`referencias-visuales/lotes/2026-12-03.md`, i 3176–3187). Unlike the other files in this folder, this one rests on a single first-hand talk, not on decompiled code or wikis. Marks: **Confirmed (talk, min.)** = the developer says or shows it; **Inferred** = reconstruction by the agent; **Checked** = verified independently on 2026-12-02. Wrapped (Spanish): https://claude.ai/artifact/TMn7emDMmPCnC9LZq8kpkH.

---

## A. Executive summary

Eldritch is a first-person roguelike stealth/action game with a Lovecraftian theme, built by Pittman (previously AI programmer at 2K Marin) in a custom engine. Each world is a short run of levels; each level is a 3D grid of cells, each cell 12 × 12 × 8 m, filled with one voxel module. Development time for the generator was about two weeks of tech plus two weeks of level building (Confirmed, Q&A).

Design goals (Confirmed, 8:25–10:30): coherent but *wrong* spaces, inspired by Lovecraft's "non-Euclidean" geometry and by Piranesi's *Carceri*. Pittman admits the "wrongness" mostly did not come through; the levels read as ruins rather than as impossible spaces.

What is unusual compared with classic roguelike generators:

- The maze is the only graph; there is no separate room-and-corridor step.
- Loops are created by **post-hoc wall removal**, not by a cyclic generator.
- **Prescribed rooms** (shop, exit) are seeded **before** the maze grows, with locked walls.
- The module kit was sized by **statistics over 10,000 generated mazes**, not by guesswork.
- Placement is driven by **cell degree** (number of open exits): the most impactful rule in the game, by the author's own account.

---

## B. Step-by-step pipeline

### Stage 1: Grid and prescribed rooms
**Confirmed (21:01–21:32).** A 3D grid of cells is created. Prescribed rooms (shop, exit) are placed first at chosen cells and their walls are locked so Prim cannot open or close them. Fitting them in after the maze existed was tried first and failed often.

### Stage 2: Maze growth (Prim)
**Confirmed (12:05–18:05).** Randomised Prim grows a spanning tree over the grid. Three knobs bias it:

1. **Expand from the most recent cell** instead of a random frontier cell: long twisting corridors vs. many short branches (a slider between the two behaviours).
2. **Prefer horizontal expansion** before going up or down, so floors fill before stairs/shafts appear.
3. Stage 3 below.

**Checked:** Prim's output is a spanning tree, so it has exactly one path between any two cells and no loops.

### Stage 3: Wall knock-down (loops)
**Confirmed (20:40).** After the maze is complete, random walls between neighbouring cells are removed. This creates loops, alternate routes and open areas. About five minutes of code, and by the author's account the single change that most improved the levels.

### Stage 4: Module selection
**Confirmed (22:15–28:56).**

- Each cell's configuration is its set of open faces: 6 faces → 2⁶ = 64 configurations.
- Rotation about the vertical axis reduces these to **24** distinct configurations. **Checked:** 6 horizontal shapes under rotation (none, one, straight, corner, three, four) × 4 up/down combinations = 24.
- Mirroring is also applied, for perceived variety only (it does not reduce the count).
- Every connecting face has a fixed yellow **safe region** that must stay open; anything outside it is free. Openings outside the safe region that happen to meet a neighbour create serendipitous connections; an opening that meets a wall becomes a dead-end alcove, which gets loot ("loot closet").
- A tool generated **10,000 mazes** and reported how often each configuration appears, which set how many variants to build for each (about 60 modules per world, about 300 in the game).

### Stage 5: Themes
**Confirmed (30:11–30:45).** Each level has a **dominant theme** (a partial module set). Where the dominant set has no module for a configuration, a module from another theme is used as fallback. This turns visual noise into believable contact zones between themes.

### Stage 6: Feature (hero) modules
**Confirmed (32:15).** Special modules (shops, banks, shrines, hero rooms such as a throne room or an eight-cell ziggurat) complement the prescribed rooms. They are never generated elsewhere and appear at most once per level.

### Stage 7: Entity spawning
**Confirmed (35:55–37:00).** Modules contain spawners of three kinds: basic (always), random chance, and weighted random entity (a table of sub-spawners with weights). **Resolve groups** cap how many spawners of a group fire and apply rules such as a minimum distance from the player start.

### Stage 8: Placement by cell degree
**Confirmed (37:51–39:00).** Rules read the number of exits of each cell: **loot in dead ends** (degree 1), **traps in hallways** (degree 2), **enemies at junctions** (degree 3+). The author says enemies-at-junctions did not work as well as hoped.

### What is absent
**Confirmed (Q&A).** No pacing or difficulty curve inside a level ("system soup"), no validation pass beyond construction guarantees. Vertical modules were the weakest rooms. A sequel would add modules of different sizes (multi-cell footprints).

---

## C. Pseudocode reconstruction

**Inferred** from the stages above; parameter names are the agent's.

```
generate_level(seed, theme_set, params):
    rng = Random(seed)
    grid = Grid3D(w, h, d)                            # each cell 12x12x8 m
    for room in params.prescribed:                    # shop, exit
        cell = choose_cell(grid, room, rng)
        grid.place(room, cell); grid.lock_walls(cell)

    # Prim with bias
    start = random_unlocked_cell(grid, rng)
    frontier = [start]; visited = {start} ∪ prescribed_cells
    while frontier:
        c = frontier[-1] if rng.chance(params.newest_bias) else rng.pick(frontier)
        n = pick_unvisited_neighbour(c, prefer_horizontal = params.horizontal_bias, rng)
        if n is None: frontier.remove(c); continue
        grid.open_wall(c, n); visited.add(n); frontier.append(n)

    # loops
    for wall in grid.closed_internal_walls():
        if not grid.locked(wall) and rng.chance(params.knockdown): grid.open_wall(wall)

    # modules
    dominant = rng.pick(theme_set)
    for cell in grid.cells:
        cfg, rot = canonical(cell.open_faces)          # 64 -> 24 by rotation
        pool = modules[dominant][cfg] or modules[any_theme][cfg]
        place(rng.pick(pool), cell, rot, mirror = rng.bool())

    # entities
    for cell in grid.cells:
        degree = count_open(cell)
        tag = {1: LOOT, 2: TRAP}.get(degree, ENEMY)
        run_spawners(cell, tag, resolve_groups, rng)
```

---

## D. Technique-family identification

| Technique family | Used? | Confidence | Note |
| --- | --- | --- | --- |
| Maze generation (randomised Prim) | Yes | Confirmed | Spanning tree over a 3D grid, with two bias knobs. |
| Loop insertion by wall removal | Yes | Confirmed | Post-hoc; cheap alternative to cyclic generation. |
| Prescribed / locked cells | Yes | Confirmed | Seeded before the maze. |
| Module kit with face contracts | Yes | Confirmed | Safe regions = edge contract, like WFC sockets but chosen after topology. |
| Symmetry reduction (rotation, mirroring) | Yes | Confirmed | 64 → 24; mirroring for variety. |
| Monte Carlo content budgeting | Yes | Confirmed | 10,000 mazes → configuration frequencies. |
| Theme with fallback | Yes | Confirmed | Partial module sets per theme. |
| Weighted spawn tables + population caps | Yes | Confirmed | Spawners and resolve groups. |
| Topology-driven placement (cell degree) | Yes | Confirmed | Dead end / hallway / junction. |
| Validation pass, pacing control | No | Confirmed | Said explicitly in Q&A. |
| BSP, cellular automata, WFC | No | Inferred | Nothing in the talk suggests them. |

---

## E. Comparison with Tangledeep

| Aspect | Eldritch | Tangledeep (`Tangledeep and Rogues.md`) |
| --- | --- | --- |
| Layout algorithms | One (biased Prim + knock-down) | ~12, chosen per floor in XML |
| Where authored shape lives | Inside modules (all geometry) | In special-floor templates; layouts are mostly algorithmic |
| Dimensions | 3D grid | 2D floors |
| Special rooms | Prescribed before generation | Side areas and boss floors handcrafted |
| Configuration data | Theme sets, spawner files | `mapgenerator.xml`, spawn tables |
| Validation | None beyond construction | Validation and cleanup passes |

Both keep the "procedural skeleton + authored pieces" split. Eldritch puts almost all authorship in the pieces and keeps the skeleton trivial; Tangledeep varies the skeleton and authors less per piece.

---

## F. Relevance to Islands

Checked against the repo on 2026-12-02; anything marked *proposal* is the agent's idea, not a plan.

- **Phase E layouts** (`Runtime/PCG/Layout/`): `CorridorFirstDungeon2D` (with `ensureRoomsAtDeadEnds`), `RoomFirstBspDungeon2D`, `RoomGridDungeon2D`. None is a maze generator. `RoomGridDungeon2D` is the nearest neighbour (rooms on a grid). *Proposal:* a `MazeGridDungeon2D` with the two Prim knobs and a knock-down ratio, as the cheapest way to get loops before backlog #5 (room graph with cycles, `2026-11-13-pcg-games-proposals.md`).
- **Prescribed before vs. after:** `CorridorFirstDungeon2D` adds rooms at dead ends *after* carving; Eldritch seeds special rooms *before* growing. Both are valid; the before-variant guarantees placement.
- **Degree-based placement:** `MaskNeighborOps2D` already counts cardinal neighbours (`IsDeadEnd4`). Phase N (POI placement) could read the same degree classes (dead end / hallway / junction).
- **Statistics over many seeds:** the 10,000-maze report is exactly the "report first" idea of proposal #3 and of the paused Phase P (validation, paused for lack of a rubric).
- **Path first, then templates:** proposal #7 is the same shape as Eldritch (skeleton, then module kit with edge contracts).
- **Dominant theme with fallback:** *proposal* for PL-21 (same seed before and after): the colonisers' module set enters as fallback at the edges and later becomes dominant (link with `videojuego-colonizacion`).
- **Limits:** a closed dungeon of 2015, without pacing. Fits the cell-zoom scale or interiors, not the world map.

---

## G. Further reading

- Darius Kazemi, «Spelunky Generator Lessons» (tinysubversions.com, 2013): the reference Pittman cites.
- Boris the Brave, «Dungeon Generation in Unexplored» (2021): cyclic generation (Joris Dormans), loops designed first.
- David Pittman, Eldritch postmortem (Gamasutra, January 2014): not read for this file.
