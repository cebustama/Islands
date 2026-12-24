# A night by the fire (PL-14)

Written 2026-12-24, for NoiseLab 0.14.33. Asked for by Claudio after playing 0.14.32 (`2026-12-24-feedback-0.14.32.md`).

## His answers of this session (2026-12-24)
- **Story mode, «no se nota»:** what he did not notice was **that it goes on to the next place** and **that it is a story**: the places feel loose. The area, the arrow and the sentence he did see. Nothing changed yet for it; proposal in 6.
- **The picture when a place is found:** no jerks on the S22.
- **The fire of a whole night costs one full bag:** three sticks to light it and the four of the bag, some 8 hours with the embers.

## 1. The fire
**What was found.** Nothing gives the hours of a small open fire by its wood. The nearest are large hearths under a roof, and only from search summaries: some 5 to 7.4 kg of pine an hour in a Sami tent hut ([winter burn test](https://complete.bioone.org/journals/arctic-antarctic-and-alpine-research/volume-45/issue-3/1938-4246-45.3.372/Surviving-the-Winter-in-Northern-Forests--An-Experimental-Study/10.1657/1938-4246-45.3.372.full)), and some 86 kg of birch a day for a Stállo hut (Liedgren and Östlund, 2011).

**So it is larger than life on purpose.** At 5 kg an hour, a night of eight hours takes some 40 kg; ours takes seven sticks of half a kilo.

| Way | For | Against |
| --- | --- | --- |
| Only a higher cap | Nothing to explain | 24 sticks, six trips with a bag of four |
| **The more wood, the slower; embers at the end (chosen)** | One bag is a night; loading it at once beats feeding it by drops; embers warn that it ends | A fire that is fed by drops burns more wood |
| Large logs that burn for hours | The real way | Needs logs, and an axe or to push them |

**The rule** (`Campfire`, `NoiseLab.Wood.cs`), all of it ours: the hours of flame are (sticks / 3)²; the embers last half of what it has burnt, 3 hours at most; ten sticks fit in it. On embers a new stick catches as on one stick more.

| Sticks | Flame | Embers | In all |
| --- | --- | --- | --- |
| 3 | 1.0 h | 0.5 h | 1.5 h |
| 5 | 2.8 h | 1.4 h | 4.2 h |
| 7 | 5.4 h | 2.7 h | 8.2 h |
| 10 | 11.1 h | 3.0 h | 14.1 h |

Embers warm 0.8 of a fire and light three metres, faintly. The first try was half: in the battery the cold woke one at 04:20 on the snow. 0.8 is ours, set so that a loaded fire lasts the night.

## 2. A fire that is alive
- Only the picture: the light that is already painted loses up to 22 % and gets it back, cell by cell, and the flame is painted again, ten times a second. The heat, and what an animal sees, do not change.
- The beat, 2.1 a second, is that of a fire of half a metre by the usual formula, 1.5 / √D Hz. 💡 From memory: the source was not opened.
- It also moves by turns, by the clock of the screen.
- **Moving shadows: not done.** Today a trunk or a boulder hides the fire (`HeatJob.Sees`), but its shadow does not move. It would need the light made again for each beat: to be measured on the S22 first.

## 3. The splash
Eight square drops of one dot of the picture and one faint ring of less than a cell, 0.7 s. Before: three rings of up to some three cells, 1.1 s.

## 4. The condors
**Why he never found them:** a place was only known once its tile came into the window, some 40 m from who walks. The call from 130 m could hardly ever be given.

Now the tiles around (three to each side) are asked one at a time, only for a puma's kill, whose draw is asked first: one in six has to be made. The call is from 300 m, by day, with the direction and the distance, and a point stays on the edge of the picture while they fly. 💡 Ours, and short of the real: a bird of 3 m of wings is seen from much farther.

## 5. The stick as a staff
**What was found, from search summaries** (PubMed could not be opened):
- On the level, walking with poles takes more energy, not less ([Outside](https://www.outsideonline.com/health/training-performance/trekking-poles-research?scope=anon): 20 to 25 %).
- Uphill it is only slightly more economical, but the effort is felt as substantially lower ([Eur J Appl Physiol, 2019](https://link.springer.com/10.1007/s00421-019-04145-2)).
- They take load off the legs and ask more of the heart ([Hawke and Jensen, 2020](https://pubmed.ncbi.nlm.nih.gov/32980249/)).

**So:** nothing on the level; from a slope of 10 %, or on ground that takes 1.3 times as long as a pavement, the effort is 0.8. Not while running. It is of what is felt, larger than life.

## 6. For the story: a proposal, not built
**What his four runs of 0.14.32 on the S22 say** (`chapter` in the logs): six steps from one place to the next. **Three led to a place of the same kind** (kill to kill, dung to dung, hearth to hearth), two to a loose one, and only one (hearth to kill) was a pair of `StoryPairs`. It fits what he answered: «no se nota». `StoryScore` prefers a pair, but only among what it has found near.

1. **The trail between two places first**, before new places: it is what makes two of them one story, and he has accepted it.
2. **A finding that is told as a step:** its number, its name and what ties it to the one before, in one discreet line at the edge.
3. **The pairs only:** today, if there is no pair near, any other place comes next, and that is a loose one.

## How the sources were read
| Source | How |
| --- | --- |
| Sami hut; Stállo hut; Eur J Appl Physiol 2019; Hawke and Jensen 2020; Outside | search summary |
| PubMed 31020400 and 32980249 | failed (a page that asks for cookies) |

## Measured
Battery `noche` (`noche_173627`, editor, 2026-12-24): eight cases, no exceptions.

| Case | Result |
| --- | --- |
| Night on the snow (2,582 m), 7 sticks | 22:00 to 06:00 without waking, the fire not out; body 36.7 °C at the end |
| Night in the forest (225 m), 7 sticks | the same; body 37 °C |
| Three sticks | embers after an hour, out after an hour and a half |
| Condors | called at 171 m, with a point on the edge for each kill |
| Staff | mean effort 2.306 without and 2.301 with it: the way was almost level, so it proves little |
| Splash | seen frame by frame: eight dots and a faint ring, under a cell |

Panel of rest at 22:00 beside a loaded fire (after some minutes lit): flame until 03:19, embers until 06:00, «le falta 1 palo» to reach sunrise.

**Not measured:** what the flame costs on the S22, and the staff on a long slope.
