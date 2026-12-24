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
| **Lagoon of the giants** | beside still water | 3–5 huge bones | seen from twice as far | a place of memory; flavour | `videojuego-colonizacion/historia/2026-11-02-desde-pueblos-del-agua.md`, 25; `2026-11-capturas.md`, 2026-11-25 |
| **Dung heap** | open ground, cool | 8–14 dung, dust baths, tracks | its tracks | **its herd is born near it**: where to wait | research: bosteaderos |
| **Hunter's blind** | open, 8–18 cells from water | half a ring of low stones towards the water, 2–3 stones | — | cover to wait at the place where they drink | research: parapetos of the Puna de Atacama |
| **Old hearth** | under a roof or beside a boulder | ash, 2–4 sticks | — | a fire costs two sticks instead of three and lasts half as long again | rock shelters (`2026-12-18-chile-biomes-and-flora.md` and captures) |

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

## Synergies to look for first

A recipe is worth more when it joins two systems that did not touch. Those there are: light, noise, smell, wind, temperature and wet, tide and current, tracks, thirst of the herds, things to throw, fire.

- Fire at a lagoon: warm and dry, but the light puts an end to stealth, and the lights in the trees say who comes.
- Kill of a puma + wind: later, the smell of the carcass covers one's own.
- Blind + dung heap + water in the same ground is a whole hunt without a word of tutorial.
