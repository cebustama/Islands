# The story, the hands and the rest (0.14.32)

Research and design, not authority. 2026-12-24. From what Claudio asked for after playing 0.14.31: `2026-12-24-feedback-0.14.31.md`, his words.

## What was asked, and what was chosen

| Asked | Ways | Chosen | Why |
| --- | --- | --- | --- |
| **Things thrown into water** splash and vanish; sticks float | a rule for sticks · a property of each thing | `floats` in the table of things | the next thing that floats is one word |
| **To sit** | another button like resting · a posture | a posture: time goes on as before, and it changes what the time gives | it joins resting, waiting and hiding without new rules |
| **To wait some hours** | jump the clock · let the world run fast | the world runs, 2 to 5 minutes at a time | herds, tide, cold and fire go on; what ends a rest ends it |
| **«Oído» and «Olfato» are not clear** | new words · new words and what they do | «Mi ruido», «Mi olor», in a panel that folds, each with a line | they draw how far one is heard and smelt; the senses never stop |
| **To tell that it is you who smells** | a ring · a word · threads in the wind | threads that come from where the wind comes, and a note with the direction | the wind already means smell in this game |
| **One story, its marks lead to an area** | places put on purpose · the places there are | those there are, in the tiles around | the world stays the seed's |
| **Hands** | slots with rules of their own · two pointers to the bag | two pointers | nothing to move, nothing to lose |
| **Craft** | each recipe a button in the bag · a table | a table with what each asks for | room for what comes |

## Numbers

| What | Value | From |
| --- | --- | --- |
| Drift on still water | 3 % of the wind | Wagner and others, 2022: most floating things go at some 3 %, from 2 to 4 ([abstract](https://escholarship.org/uc/item/938088dx)). Nothing found for logs |
| Sitting quietly | ~1.0 MET; standing ~1.3; lying ~0.9 | a search summary of the [Compendium](https://pacompendium.com/); the one of standing is not from it |
| Strength that comes back sitting | ×2, by a fire ×3 | **ours, larger than life.** No study found that compares sitting with standing. The nearest: 14 men, lying down their pulse came back in 11 min, walking in 31 (search summary) |
| Wading with a stick | 0.85 of the effort | **ours.** Guides ask for a staff as a third point ([US park service](https://www.nps.gov/locations/alaska/river-crossing.htm)); no measure found |
| Smell of a carcass, of a dung heap | 90 m, 70 m down a good wind | ours, so that it reaches past what one sees |
| Area of the story | 20 cells, 24 m; its middle up to 12 cells from the place | ours; the idea of a middle that is moved, `2026-12-24-machines-in-other-games.md` |
| Next place | 54 to 480 m, best at 200 | ours |

## The story, step by step
1. Looks at the tiles around, in a spiral: nine, and up to 25 if there is nothing.
2. Takes first the pairs that tell something (`../planning/exploration/Chained_Places_Seed.md`), then the kinds seen least, then those at about 200 m.
3. Keeps the first that can be reached on foot, with the same search as the goal.
4. Marks a circle that always holds it, and says one line.
5. When it is found, goes on from there. One that is found by chance counts too.

**Not done of the seed:** the trace on the ground between the two (signs every 4 to 8 cells). Today the line of text does its work. It is the next step of chained places.
**Evening out:** by where one is led, not by what the world has. The bag for each region is not built.

## Cost
A tile takes some 40 ms on the PC to make (nine tiles and the way, 370 to 390 ms). The story looks at one each 0.35 s while one plays, on the main thread: short stops each time a chapter is found, longer on the S22 (not measured there). At the start all are looked at together. If it is felt, the way out is to make tiles outside the main thread.

## Limits
- Nothing attacks, so to defend oneself has no use yet: it comes with the puma.
- Sitting shows less, as crouching: no more is known of it than that rule.
- The smell of a fire and of animals is not there for the person.
