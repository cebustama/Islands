# Catalogue of places with a story

Reference, not authority. The code is `Samples/0.1.0-preview/NoiseLab/NoiseLab.Places.cs` (table `Machines`). Asked for by Claudio on 2026-12-24: recipes for places, fed by the real ones that `/capturar` brings, and Brogue's *machines* in every design of a place to play in.

## The card of a place

A place, real or made up, becomes a recipe by answering nine questions. What cannot be answered is written down as missing; it is not invented.

| Question | Goes to |
| --- | --- |
| **Source.** Video, picture or idea, with its link and minute | this catalogue |
| **What is it?** One line | `name`, `note` |
| **Where can it be?** Ground, climate, distance to water, slope | `from` |
| **What parts has it,** and what is the least without which it is not that place? | `parts`: `puts`, `least`, `most` |
| **How do they stand to one another?** Near, far, around, facing, apart. Never a plan on a grid | `near`, `far`, `apart`, `toWater`, `on` |
| **What calls from afar?** By day, by night, to which sense | signal (`PlacesSeen`, `DrawPlacesOver`, `FrogsLoud`) |
| **What does it change if one touches it or goes by?** | reaction (`PlacesGoBy`) |
| **What for, in the game?** With which system there is does it join | synergy |
| **What function has it?** Reward, key guard or flavour (Brogue's three) | decides how often: `oneIn` |

A place with no signal is not found; one with no reaction or synergy is a picture. Both can be right, but then they are flavour and must be cheap.

## Built (0.14.31)

| Place | Where | Parts | Signal | Reaction, synergy | From |
| --- | --- | --- | --- | --- | --- |
| **Wetland with fireflies** | still water or marsh, trees, > 6 °C | 12–34 lights, 3–6 frogs | lights by night, 90 m; the frogs say so when they go quiet, 60 m | lights go out where something passes: **an alarm one can read**, for or against one. Frogs cover steps, and go quiet | idea of Claudio |
| **Puma's kill** | scrub, forest, off the water | carcass, sticks, bone, puma tracks | condors circling by day, 130 m; they leave when one comes near | sticks and bone; warns of the puma to come | research: Andes, 433 kill sites |
| **Dead of thirst** | hot, open, > 70 m from fresh water | bones | — | reads as «no water this way» | idea of Claudio |
| **Dead of a winter** | cold, beside water | 3–6 skeletons together | — | reads as «here it gets very cold» | research: Lago Cardiel |
| **Lagoon of the giants** | beside still water | 3–5 huge bones | seen from twice as far | a place of memory; flavour. Claudio asked if they are right beside a marsh: yes, on purpose; the Chilean case is Tagua Tagua, gomphotheres beside an old lagoon, some 12,500 years ago (search summary) | `videojuego-colonizacion/historia/2026-11-02-desde-pueblos-del-agua.md`, 25; `2026-11-capturas.md`, 2026-11-25 |
| **Dung heap** | open ground, cool | 8–14 dung, dust baths, tracks | its tracks | **its herd is born near it**: where to wait | research: bosteaderos |
| **Hunter's blind** | open, 8–18 cells from water | half a ring of low stones towards the water, 2–3 stones | — | cover to wait at the place where they drink | research: parapetos of the Puna de Atacama |
| **Old hearth** | under a roof or beside a boulder | ash, 2–4 sticks | — | a fire costs two sticks instead of three and lasts half as long again | rock shelters (`2026-12-18-chile-biomes-and-flora.md` and captures) |

**Added in 0.14.42 (2026-12-26), after «son demasiados iguales seguidos».** General knowledge, no source read yet; none has a signal but the apacheta, seen from twice as far.

| Place | Where | Parts | Signal | Reaction, synergy | From |
| --- | --- | --- | --- | --- | --- |
| **Apacheta** | open, rock or gravel, off the water | a heap, 2–4 stones | seen from twice as far | stones to throw; the piles of the trail are its small sisters | Andes: each traveller adds a stone. Asked by Claudio (2026-12-26), for later: to leave one oneself; what it is for is not designed |
| **Knapping site** | anywhere dry but snow | 3–5 spots of flakes, 1–3 stones | — | hints at the edge that is left at the end | lithic workshops |
| **Bed of branches** | beside a trunk | crushed branches, 1–3 sticks | — | wood in the woods, where only the puma's kill was | ours |

## Real places captured, waiting

| Place | Capture | Recipe it asks for | What is missing |
| --- | --- | --- | --- |
| Playa del Amor, Marietas: a beach inside a crater, by a tunnel of ~24 m | 18-Nov | a small beach shut by rock, one way in by swimming at low tide | ground that is shut from above; tunnels |
| Laguna in the fog: a sanctuary over the clouds | November, day not checked | summit above the fog, seen from below | fog as a layer with a height |
| Cave of the dead (chonos; Huafo) | November, day not checked | shelter near the sea, hard to reach, not to be touched | what touching means: people |
| The gap of 300 years: ruins of a people nobody remembers | 2-Nov, 26 | walls, hearths and heaps of shells, grown over | who lived there: the history of the island |
| Heap of shells with graves | 2-Nov, 21 | shore, white mound, bones | shells as a thing; people |
| Congo pools and gorges | 23-Dec | rapid, then a deep pool | narrows of the river (accepted, not built) |
| Quebrada La Higuera, near Caldera | November, day not checked | dry gorge with a thread of water and all the green in it | reading a dry valley |
| Glacier caves with fossils | November, day not checked | roof of ice, bones, cold | glaciers one walks on |
| Island that hides under the ground | 2-Nov, 55 | flavour, underground | a level below |
| **Bones of the giant of the zone** (accepted 26-Dec) | 26-Dec | the lagoon of the giants, with the animal that was found there: *Megatherium* in the north, gomphothere in the centre and south, *Mylodon* in Patagonia (`../research/2026-12-26-herds-shoals-and-flocks.md`, §8) | what each bone says when looked at; the zones of Chile read as climate, not as a place on the map |
| **Young palms in a line** (accepted 26-Dec) | 26-Dec | see below | the line itself, dung with coquitos; the animal, later |

**Young palms in a line** (💡 the agent's, accepted by Claudio on 2026-12-26; not built).
- **Source:** remains of fruit of the Chilean palm in gomphothere teeth (González-Guarda et al. 2025, read in the note of the UAB).
- **What and where:** a grove of old palms in a mild climate, with fresh still water near; the place of a living gomphothere. Rare.
- **Parts:** old palms; 5–9 young ones in a line that leaves the grove, 8–20 m apart, towards the water; dung; branches stripped at 4 m; an open path.
- **Signal:** the line of young palms. In a common grove the young ones stand at the foot of the old.
- **Reaction:** the dung gives coquitos to eat; the path is easy to walk.
- **Synergy:** water, food, track; the herd keeps away from the giant by the rule by which it keeps away from who plays.
- **Function:** reward for who learns to read it.
- **Check:** over many seeds, the line leads to the place nine times in ten, and there is none without a giant. The numbers are the agent's, to be tried.

## From his own collections (proposed 2026-12-24; 1, 2 and 3 accepted the same day, not built)

He asked which places his captures, references and notebooks suggest. The source of each was opened; nothing was checked on the web. 💡 The parts and numbers are the agent's proposal. ⚠ = remains of real people or sacred things: see and hear, never dig or take.

| # | Place | Source | Parts and signal | Joins | Effort |
| --- | --- | --- | --- | --- | --- |
| 1 | **Stranded whale** | kawésqar camps, `cuaderno-civilizaciones/conocimiento/pueblos/kawesqar.md`; reference i 1162 | 6–10 vertebrae and bones on sand, ash of a camp; birds circling, smell from afar | its smell covers one's own | small to medium |
| 2 | **Three footprints** | Monte Verde II, `cuaderno-civilizaciones/notas/2026-11-02-nunez-et-al-primeros-poblamientos-cap-ii.md` | a few human prints in mud by a hearth, near a stream: three is the reference, not a rule (Claudio) | tracks; the first sign of people | small |
| 3 | **Giant trunk on the beach** | reference i 789 | a long trunk, seen from far; sticks | shelter from the wind, a place to sit; **later, pushed into the water, it floats, and one rides it as a raft** (Claudio) | small; pushing and raft, medium to large |
| 4 | **Heap of shells** ⚠ | `chonos.md` | white mound; it crunches | noise of the ground | small to medium |
| 5 | **Geoglyphs that lead to water** ⚠ | reference i 916 (Azapa); `changos.md` | a row of figures on a slope that points to fresh water | thirst; a sign one can read | medium |
| 6 | **Oasis of fog** | Alto Patache, Paposo: `changos.md` | green on a dry coast, over a height | water where there is none | medium |
| 7 | **Fish trap of stones** | `chonos.md` | a crescent of stones that only low tide shows | waiting for the hour | medium |
| 8 | **Tent of ribs** | `changos.md` | half a ring of ribs against the wind | shelter; sitting | medium |
| 9 | **Spiral well** | reference i 1866 (perhaps a Nasca *puquio*: not checked) | a spiral down to water, in the dry | thirst | medium |
| 10 | **Desert in flower** | references i 265, 2926 | colour from afar, a herd grazing; only some seasons | season, hunt | small to medium |
| 11 | **Shelter of the pine-nut people** | `centro-sur-lagos-y-costa.md` | a roof of rock among araucarias, ash | hearth; food later | medium |
| 12 | **Whale on the hill** ⚠ | Tentén, told by Rosales: `cuaderno-civilizaciones/notas/2026-10-23-caicai-y-trentren.md` | vertebrae on a bare summit | the flood, told without a word | small |

- **First batch, accepted by Claudio (2026-12-24): 1, 2 and 3.** They use parts there are, and each one has a system it joins.
- **Pairs:** whale → tent of ribs; geoglyphs → spiral well or oasis; three footprints → old hearth (the cheapest).
- **Vestibules:** a bar of sand that only low tide opens, to an islet; a shelter on the other bank of a river, with dry sticks, for one who arrives wet.
- **Before him, himself:** a note of 2019 in `banco-ideas-juego/loose-concepts.md`: an egg in a cave, later a hen, later a broken fence. Chained places told by what one finds.
- **Limits:** the tiles keep the sea at its highest, so what the tide covers (7 and the bar of sand) costs more. Fog is not drawn on foot.
- **Left out:** sanctuaries and burial caves of real peoples.

## Synergies to look for first

A recipe is worth more when it joins two systems that did not touch. Which ones do, and where the gaps are: `systems-matrix.md`. Those there are: light, noise, smell, wind, temperature and wet, tide and current, tracks, thirst of the herds, things to throw, fire.

- Fire at a lagoon: warm and dry, but the light puts an end to stealth, and the lights in the trees say who comes.
- Kill of a puma + wind: later, the smell of the carcass covers one's own.
- Blind + dung heap + water in the same ground is a whole hunt without a word of tutorial.
