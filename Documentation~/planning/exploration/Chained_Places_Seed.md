# Chained places (seed)

Exploration, not authority. 2026-12-24. Accepted by Claudio as a seed: «Me encanta el concepto como semilla. Vamos a desarrollarlo.» All that follows is a proposal of the agent; nothing is built. From the captured talk on Brogue (`../../research/2026-12-capturas.md`, 2026-12-24); the places are those of `../../reference/places-catalog.md`.

## The idea
In Brogue one machine holds the key of another. Here nothing can be locked: the map is open and nobody has to pass by a place. So **the first place does not open the second; it lets one read where it is, or arrive better prepared.** Three rules:

1. **The second can be found without the first.** One who comes by chance loses the story, not the reward.
2. **The link is seen on the ground:** tracks, bones, smell, a line of something. Never an arrow of the interface.
3. **If the pair does not fit, the first stays alone,** as today. A chain never takes a place away.

## Pairs with what there is
| Pair | What the first gives | What the second asks for | Link | Missing |
| --- | --- | --- | --- | --- |
| **1. Puma's kill → old hearth** | 2–3 sticks, a bone, and the way to a shelter | two sticks for a fire | the puma's tracks, that today end at 18 m, go on to the roof | tracks along a path |
| **2. Dung heap → hunter's blind** | which herd is here, and where it walks to drink | knowing whom one waits for | prints from the heap to the water, by the front of the blind | the same |
| **3. Dead of thirst → lagoon with fireflies** | a warning: no water here | being thirsty | bones in a line, each nearer to the water; the last did not arrive | several bones in order; thirst, that is of Survival |
| **4. Something of worth behind dry grass** | a stick to carry fire | burning it first, or crossing with care | the grass itself | fire that spreads |

**First: pair 1.** Every part exists, the count is even (the kill leaves the sticks that the hearth asks for) and the story is told alone: who killed, where it sleeps. When the puma is built, the shelter is its den and the same chain turns dangerous.

## How it would be written
A table more, beside `Machines`: `first`, `second`, `near` and `far` in cells between the two, `trace` (which sign, one every so many cells, older towards one of the ends) and `oneIn`. In a tile of 305 m:

1. The first is placed as today.
2. The second is tried, up to ten times, between `near` and `far`. It must be reachable on foot from the first inside the tile.
3. The trace follows that path, with gaps: a sign every 4 to 8 cells, none on rock or water.
4. If any step fails, the second and the trace are undone.

Places are at least 45 cells apart (54 m) and a middle at least 17 from the edge, so the two are between 54 m and some 370 m, corner to corner. One pair for each tile at most.

**Check:** in a thousand tiles, how many pairs come out, how many can be walked, made twice with 0 different, and the cost of a tile against the 10.3 ms of today. **By hand:** does one who finds the kill get to the shelter without being told?

## Rewards that even out (accepted the same day)
The place belongs to the world, not to the game, so nothing may be counted as one plays. A **bag for each region**: in a square of tiles, the seed deals out which ones try a reward, in place of a draw for each tile alone. The tile still depends only on the seed and its position. It evens out the tries, not what fits on the ground: the thousand games of the check say whether that is enough.

## Regions with character (accepted the same day)
From *Spelunky* (`../../research/2026-12-capturas.md`): now and then a whole level has one trait, told in one line. Here the seed marks **a few regions** and changes which places abound there and how many parts they have, with the pieces there are: «el valle del mal invierno», «la noche de las luciérnagas». One line on entering.

- **Same square of tiles as the bag of rewards:** the two are built together. The trait leans the draw (`oneIn`, today fixed for each machine in `NoiseLab.Places.cs`); the bag deals the rewards.
- **A knob, with 0 = as today,** since it changes the places of seeds already known.
- **Most regions have none:** a trait met every day is a rule (as in D-LINK-3).
- **Check:** a thousand tiles, places by kind; and twenty regions in a row: can one tell them apart?

## Where it goes (Claudio, 2026-12-24, after playing 0.14.32)
The trace on the ground is **accepted**: «me parece importante. Después la idea es que el jugador no necesite los marcadores guías y pueda guiarse solo con la información en el mundo del juego». So the arrow and the circle are a crutch: each sign of the world that works (trace, condors, smell, smoke, stars) lets one of them go. **Check by hand:** the same chapter with the markers off.

## To decide
| # | Question | Options | Proposal |
| --- | --- | --- | --- |
| D-LINK-1 | Which pair first? | 1 kill and hearth · 2 dung heap and blind · 3 thirst and lagoon | **1** |
| D-LINK-2 | How clear is the trace? | A) followed at a glance · B) with gaps, one has to look · C) by difficulty | **C**, with B in the middle |
| D-LINK-3 | How often? | A) rare, one in some 30 tiles · B) usual, one in 8 | **A**: a story met every day is a rule |

## What 0.14.32 already does
The story (`NoiseLab.Story.cs`) leads from one place to the next, by these pairs when they are near, and tells the link in a line of text. **Still missing:** the trace on the ground, the pair placed on purpose, and the bag for each region. So D-LINK-1..3 are still open.
