# Things one picks up and throws, and a torch that burns out (PL-14, NoiseLab 0.14.30)

Asked for by Claudio on 2026-12-24, after playing 0.14.29: pick up stones when none are left, pick up and throw anything (guanaco dung), sticks under the
trees for torches with a time limit, three reaches for each thing. His question: are stones separate objects, a rocky ground that never runs out, or both?

## 1. Numbers, and how each source was read
| What | Number | Source | How it was read |
|---|---|---|---|
| A torch of juniper, birch bark and resin | 40 min on average; lights about 6 m across | [AIP Inside Science, on the replicas of Isuntza I](https://www.aip.org/inside-science/scientists-recreate-stone-age-lamps-and-torches-to-see-how-ancient-artists-illuminated-caves) | whole text, by a helper agent |
| The same torches, one by one | 61, 31 and 21 min | [Medina-Alcaide et al. 2021](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0250497) | only the introduction; the figures come from a summary: not checked |
| A foraged torch | 10 to 20 min | a survival video (CBC) | search summary |
| Stones thrown at large animals | damage up to 25 m | [ScienceDaily 2016, Leeds Beckett](https://www.sciencedaily.com/releases/2016/08/160810090205.htm) | whole text of the press note, not the paper |
| Hand-thrown spears | 5–10 m usual, 15–20 m by experts | Milks et al. 2019 | search summary |
| Isaac 1987, on throwing | – | – | failed: 404 |
| Camelid dung as fuel (taquia) | nothing found | one search | not used |

**Chile first:** nothing was found on throwing or torches in Chile. The plants are the ones the map has; the dung is the guanaco's.
**Ours:** weights, reaches of the stick and the dung, how loud they fall, how much they stun, how many one carries, and every rate below.

## 2. Ways compared
| | How | For | Against |
|---|---|---|---|
| Objects only | each stone is born and kept | one sees each | thousands to keep; a river bank can run out |
| Ground only | gravel always gives | nothing to keep | in a forest there are never stones |
| **Both (chosen)** | gravel without end; loose ones by a draw of the cell | nothing kept but what one took or what fell | a draw for each cell of the window |

## 3. Design
- **Without end:** gravel, and the bed of a river that can be waded and runs at 0.5 m/s or more (the finer ground is washed away).
- **Loose stones**, of each 10,000 cells: 2,000 beside a boulder, 300 on rock, 100 on bare ground, 20 elsewhere; none on snow, mud or marsh.
- **Sticks:** 800 beside a trunk, 100 under a crown. Palms give none.
- Found from 8 cells on a cell one sees; at night, 4. Found, they stay drawn. Taken from one's cell or the eight around, a second each.
- **Dung:** that of the signs, once found.

| | sure | if it does not know | sometimes | stuns | carried | at the start |
|---|---|---|---|---|---|---|
| Stone, 0.3 kg | 6 m | 10 m | 20 m | full | 6 | 3 |
| Stick, 0.5 kg | 4 m | 7 m | 14 m | 0.6 | 4 | 1 |
| Dung, 0.1 kg | 3 m | 5 m | 10 m | no: it runs | 4 | 0 |

- What is thrown stays where it falls; in water it is lost, and dung breaks. The weight is there for a strength that does not exist yet.
- **Torch:** a stick, 40 min of the world (4 min of one's own at ×10). Put out, the rest is kept. It tells at 10 min and when it ends.
- A throw at one that cannot be hit is said first and spends nothing; a second tap throws.
- **Signs off:** the tiles are always kept in colours, so it only changes how the window is painted: no tile is made again.

## 4. Limits
- Swimming does not put the torch out, a burning stick lights nothing, and one cannot burn dung.
- A second herd no longer brings three new stones: one has to find them.
- Changing the view is a button of two states; other ways to draw go through the same place (`plainView`, `NoiseLab.Near`).

## 5. Measured
In the editor, 2026-12-24, final code: the draw of 4,096 cells takes 1.31 ms by itself and the whole step with each picture 0.96 ms; from a window ten cells away, 0 of 3,224 cells differ. In the window of the test, 11 loose stones and no sticks: with no trees near there are none. A stick was 28 steps away in the test of the valley. The S22 was not measured.
