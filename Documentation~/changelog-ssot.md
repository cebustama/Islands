# Changelog — SSoT

> **Coverage gap, recorded 2026-08-18 (EXT-3).** Entries below run from Phase F6 to
> Phase N6 (2026-04-09) and then jump to W-aux.b (2026-08-18) and the W-aux.c…W-aux.g /
> X1.a run (2026-08-19/20). Phases L, L→M, L-fix.a,
> M, M-fix.a/c, M2.a, M2.b, V.a, V.b, Q (+ Q-fix.a, Q-aux.a), W.a and W-aux.a were
> implemented and closed without a changelog entry. Their implemented truth is recorded
> in `CURRENT_STATE.md` and in their design documents under `planning/active/`. The
> absence is recorded here so this file is not read as a complete history; backfilling
> it was not in scope for the documentation-application session.

## NoiseLab: the end of the world, and four things seen while playing (sample only)
Date: 2026-12-26 (0.14.43). No runtime code changed. PL-14. Claudio played 0.14.42. Causes and measures: `research/2026-12-26-feedback-0.14.42.md`.
- **Fixed:** a game could start on the last row that can be walked, with its next place beyond it. Starts, places and goals now stay inside, and the end of the world says so. The apacheta, drawn upside down, is a new drawing. The ash of a hearth is not painted over its fire. Gravel behind one darkens instead of going out.
- **Changed:** what happened in a place is told from 4 to 9 cells, by its size, and only when it is on the screen (it was ten cells for all).

## Design rule: many games, not one (documents only)
Date: 2026-12-26. No code changed. Accepted by Claudio on the wrapped «El bosque que se cae» (`research/2026-12-capturas.md`).
- **Rule** in `project_instructions.md`, «Many games, not one».
- **Reference:** `reference/systems-matrix.md`, «Traits, not names»; **design:** `research/2026-12-24-one-ecosystem.md`, §4b.
- **Planning:** a step 0 in «Tanda 5», a ceiling and a refuge in «Tanda 7», and one line in «Hecho cuando» of 6 and 7. The order of the sessions does not change.

## NoiseLab: what he said of the story, and a photo of the world (sample only)
Date: 2026-12-26 (0.14.42). No runtime code changed. PL-14. Claudio played 0.14.41 and understood that somebody had gone by. Point by point, causes and measures: `research/2026-12-26-feedback-0.14.41.md`.
- **New:** *Foto* and *Grabar* (`NoiseLab.Film.cs`): the world and the walker, without the interface. Three kinds of places (apacheta, knapping site, bed of branches). Bones of a guanaco that are lifted and break. The stone with an edge is an item, in *Herramientas*. A leg of each story without an arrow. What to do against the heat, told once.
- **Mended:** the far tap at ×0.5, the condors, the lines over the walker, the piles of stones, the same place several times running.
- **Known limits:** the twelve new sentences are a draft ✦ IA. No source was read for the new places.

## Design rule: systems listen to one another (documents only)
Date: 2026-12-26. No code changed. Accepted by Claudio on the one-pager of the capture (`research/2026-12-capturas.md`).
- **New:** `reference/systems-matrix.md`, the living matrix of who listens to what, with the rule of what burns. Read from the code of 0.14.41, not played.
- **Rule** in `project_instructions.md`, «Systems listen to one another»: row and column before building, cells at the close.
- **Planning:** the belief about someone enters «Tanda 4»; the common rule opens the session of the fire that spreads; the order of the sessions does not change (`NEXT_SESSION.md`, `NoiseLab_Backlog.md`).

## NoiseLab: somebody went this way before (sample only)
Date: 2026-12-26 (0.14.41). No runtime code changed. PL-14. Session 2 of the route. Design and numbers: `research/2026-12-24-story-threads.md`, «Built».
- **A thread for each story** (`NoiseLab.Thread.cs`): five places told by who went by before, with one want, a turn and one of two ends. By the seed, the game and the number of the story. Forty-eight sentences, draft ✦ IA: Claudio has not marked them as ready.
- **On finding a place:** its number, its name and the sentence, for as long as it takes to read. The way on is told after it.
- **The trace:** footprints on the way that the search of the next place already finds, leant by the thread and fresher at each leg; on rock and gravel, stones piled by hand.
- **Which place comes next** (`StoryScore`): not a kind that the story has had, while there is another; a rest after a hard leg; farther (800 m, 49 tiles) when there is none near.
- **At the end, a stone with an edge**, that cuts branches by *Interactuar*.
- **Mended, there since 0.14.32:** the way to the next place was looked for from a far tile and not from where one stood.
- **Checks (editor):** suite 415 passed, 0 failed; *Run all tests*, the same counts, and ten thousand stories told twice, 0 differ, 0 with a sentence twice, all with a turn and an end; screens, 186 notes, 0 without Spanish; six games of five places (`hill.trigger`, `threads`): 24 trails, none empty, the longest gap 9 cells; no exception in the log.
- **Known limits:** in the editor, the search of a far leg holds a frame for up to 0.8 s; not measured on the S22. Not played.

## NoiseLab: the rocks one sees are rocks (sample only)
Date: 2026-12-26 (0.14.40). No runtime code changed. PL-14. Claudio played 0.14.39: going down, the message and the stone, «me gusta»; the rock, not one to be lifted.
- **Cause:** the pale rocks of a hillside are cover, and only `RockAt` (some 25 in 10,000 cells, drawn almost as a stone) could be lifted. In his game, 413 steps on rock without one.
- **Fix** (`RocksOf`): the rocks of the ground give one, as gravel gives stones; those that block say that they weigh tonnes. The words of the ground tell it.
- **The rock is carried over the head**, larger; with it in the hands, no chip offers stones.
- **Declined by him:** the view that follows a rolling stone (only of interest for tests).
- **Checks (editor):** suite 415 passed, 0 failed; *Run all tests*, the same counts; screens, 140 notes, 0 without Spanish; battery `rodar`, 12 cases as expected; `hill.trigger` with `lift`: lifted from the ground on three hillsides by its own box (the fourth had none near). On the S22, code 39; played by Claudio the same day: «perfecto, arreglado».

## NoiseLab: slips going down, and things that roll (sample only)
Date: 2026-12-26 (0.14.39). No runtime code changed. PL-14. Session 1 of the route accepted by Claudio that day. Measures, sources and decisions: `research/2026-12-26-slides-and-rolling.md`.
- **Why one slips** (`SlipCause`): climbing without a staff; going down walking without one (in stealth, no); running, always, even with it. One message for each, and what to do. The red sides and arrows count the way down too. The furrow fades in an hour of the world to a fifth.
- **A way planned takes care by itself** (`CarefulGait`): a step that would slip is taken walking or in stealth, the first that holds, and its time is counted.
- **What rolls** (`NoiseLab.Roll.cs`): a stone or the rock goes on down from where it lands by an energy line (0.14 m of height for each metre, 1 m of head at most), with inertia where the ground levels. It sounds, and stops against trunks, boulders and animals. Seen cell by cell, with its dust.
- **The rock**, 20 kg, lifted by *Interactuar* with both hands: no staff, torch nor running. A fifth `Item`, never in the bag (`BagKinds`).
- **What falls counts too:** a stick or dung thrown on a fire feeds it; what falls or rolls hushes frogs and fireflies.
- **Checks (editor):** suite 415 passed, 0 failed; *Run all tests*, the same counts as before the change; screens, 140 notes, 0 without Spanish; battery `rodar`, 12 cases, all as expected; 693 rolls from two windows on six hillsides, 0 end elsewhere (`hill.trigger`, `check`; in *Run all tests* the same check falls on level ground and proves nothing); no exception in the log.
- **Known limits:** on a bare hillside a stone rolls up to 80 cells, out of sight. The river still carries in one go. Not played.

## NoiseLab: a slip goes down cell by cell (sample only)
Date: 2026-12-26 (0.14.38). No runtime code changed. PL-14. Claudio on 0.14.37: how a slope is shown, «muy elegante»; the slip still looked like a jump, and it should go on down to where one would not slip. Measures: `research/2026-12-26-reading-a-slope.md`; what was learnt: `reference/readability-lessons.md` (new).
- **The rule and the picture are one:** the steep cell is stepped on, and then one goes down a cell at a time (`SlipDown`, `SlideOne`), camera, time and furrow with it. It was two cells worked out at once and acted out afterwards.
- **It ends** where the ground is gentle enough, against what bars the way, or on a plant or a rock (`HoldsHere`). Without the last, falls were of 68 to 183 cells.
- A planned way takes such a step only if there is no other.
- **Checks (editor):** EditMode suite 415 passed, 0 failed; battery `ladera`: every try without a staff slips (1 to 54 cells), none with it; six falls played, cell by cell. *Run all tests* not repeated.
- **Known limits:** on bare hillsides a fall can last some 7 s.

## NoiseLab: reading a slope (sample only)
Date: 2026-12-26 (0.14.37). No runtime code changed. PL-14. Claudio's notes after playing a slope in 0.14.36; sources and measures: `research/2026-12-26-reading-a-slope.md`.
- **A slope says which way** (`NoiseLab.Relief.cs`): the sign of steep ground was one same stroke whatever its direction; now its points look downhill. The sides of the walker's frame and the arrows of the cross by which one would slip are red, and the words say by which way one can climb. New view *Relieve*: ground coloured by slope.
- **A slip is seen:** the figure goes down, with dust, and leaves two furrows. A planned way that goes slantwise says why.
- **Words:** those of the story in one gold, the rest white; they shrink until they fit; the first text stays until the player acts. **«Datos»** is a tab over the map.
- **Starts with their kit** (`StartKit`): a staff in the hand on a slope and by a rapid; wood for a fire on a summit and under a shelter.
- **Every tree has its trunk** (`NoiseLab.Trunks.cs`), as thick as its crown is wide. **Condors** with open feathers at the tips.
- **Home** (`NoiseLab.HomeMap.cs`): sea level from 0 to 100 %, six layers, five zooms (40 000 to 78 km), drag and tap. With no land the temperature says so, and the game does not begin.
- **Checks (editor):** EditMode suite 415 passed, 0 failed, and *Run all tests* (`noiselab-tests-20261226-033335.txt`) the same but for the times, both before the last change (the words are not drawn under the open box of *Interactuar*); screens after it: 131 notes, none without Spanish. Battery `ladera`: ten slips of ten without a staff, none with it. New bridge of the host, `ClaudeHillLab.cs` (`hill.trigger`): layers, zooms, drag, seas of 0, 3, 97 and 100 %, a slip and a planned way.
- **S22:** build 0.14.37 (code 36), 0 errors; installed over Wi-Fi on 2026-12-26.
- **Known limits:** with a sea of 0–3 % the world takes some 6 s to be made on the PC; the first picture at 313 km took 1.4 s once. Nothing measured on the S22. Not played.

## NoiseLab: the world, made on Home (sample only)
Date: 2026-12-25 (0.14.36). No runtime code changed. PL-14. Asked for by Claudio after showing the app to someone. Measures and decisions: `research/2026-12-25-world-on-home.md`.
- **A tab «Mundo» under the planet** (`NoiseLab.World.cs`): seed (written, or *Al azar*), size of the continents, sea level, temperature, time; and behind «Más clima», moisture and poles. In the order of how much each one changes the planet, measured. Open, it takes the place of the choices of the game; *Jugar* stays.
- **The same fields as the tools.** Made again when the finger lifts. The device keeps the world until a build brings another test map; *Original* goes back.
- **A game in a world without a mild place** began in the sea: now it begins in the least harsh one and says so (`FindHarsh`, only where the search found nothing). With no dry land it does not begin, and Home says why.
- **«La misma»** only in the world of the last game (`NoiseLab.gameLastWorld`); it looked at the seed alone.
- **Checks (editor, final code):** EditMode suite 415 passed, 0 failed; screens: 131 notes, none without Spanish, and what the tools had is given back; *Run all tests* (`noiselab-tests-20261225-135946.txt`): the same numbers as those of 0.14.35 but for the times. New bridge of the host, `ClaudeWorldLab.cs` (`world.trigger`): the tab, a knob, the keys of the seed and *Original* by simulated touches, and games in eight worlds, six of them at the ends.
- **Known limits:** the main thread waits while the world is made: 0.7 to 4.8 s on the PC; not measured on the S22 (it logs `World made in … ms`).

## NoiseLab: choose, and then touch (sample only)
Date: 2026-12-24 (0.14.35). No runtime code changed. PL-14. Claudio's answers after playing 0.14.34 on the S22, the measures and the sources: `research/2026-12-24-feedback-0.14.34.md`.
- **Interactuar is a mode, as Mirar** (`NoiseLab.Act.cs`, rewritten): what is within reach is marked, a tap chooses, and a small box beside the thing has its options; the picture is not darkened. *Mirar* → *Interactuar* → neither. Stones of the gravel only so. A fire has its box: fuel, *Avivar*, *Descansar*. Chips by context: a fire that goes out, an old hearth, a thing lying there.
- **The bag has a limit:** 8 kg; over 4 every step and stroke costs up to half as much again. The chip says what the thing weighs and what fits; if it does not fit, red and shut. *Soltar* in the bag.
- **Slopes that count** (`NoiseLab.Slope.cs`): felt twice as steep, for the strength only. From 0.18 straight up one slips two cells without a staff, and is told why; those cells have a faint hatch; a planned way goes round them, and slantwise one gets up. The staff halves the effort uphill. The start *cuesta* asks for 17 % before it takes 10 %.
- **Zoom ×0,5** (`NoiseLab.Far.cs`): 152 m across, with shaded hills. Condors are seen flying there; their call says so and the button lights up. On the map of 1.2 km they fly too.
- **By default the view *Mixta*.** The hours of a fire in the colour of fire.
- **Design rule** of the interface, asked for by him: `project_instructions.md`, «Interface».
- **Battery:** legs `to steep`, `straight`, `slopes`, `near 0.5`. Log: `slips`, `leave`.
- **Verified (editor):** ten tries straight up without a staff, ten slips of two cells; with it, ten steps of ten. The same climbs leave the strength at 55–57 % without and 83–100 % with it (two slopes). A step in the far view, some 25 ms on the PC against 18–20.
- **Checks (editor, final code):** EditMode suite 415 passed, 0 failed; screens: 130 notes, none without Spanish; batteries `peso-y-cuesta` (16 cases), `resbalar` (6), `ladera` (4) and `videos` (4). *Run all tests* (`noiselab-tests-20261224-203859.txt`): senses, things, places and heat 0 different, the story the same twice; run before the last change, which only touched two texts and what *Mirar* says too far off.
- **S22:** build 0.14.35 (code 34), 0 errors; installed over Wi-Fi on 2026-12-25, it opens with no errors in the log. Not played.
- **Known limits:** the far view and slipping, not tried by hand; the far view not measured on the S22. *Mirar* does not reach beyond the window of 76 m.

## NoiseLab: what is at hand (sample only)
Date: 2026-12-24 (0.14.34). No runtime code changed. PL-14. Asked for by Claudio after playing 0.14.33 on the S22 (`research/2026-12-24-feedback-0.14.33.md`: «bien», without stutter; «La historia, primero» accepted and still to do).
- **Interactuar** (`NoiseLab.Act.cs`): *Mirar* pressed again opens a panel with what is within reach: a fire (how much of each fuel, how long it would last, rest), a thing to take, an old hearth, an animal to strike, a place to read. A fire with under 20 min of flame offers *Avivar* by itself, first.
- **Fire:** within 6 m (*Fire tells*, 0 to 20) the words under the picture say what it has left. Standing on it burns: +0.25 °C and −5 % of strength each second of one's own, half on embers, never the last tenth of strength. A planned way goes round it.
- **Bag:** no limit by kind, for now.
- **Data:** the biome by name and the metres over the sea.
- **View *Mixta*:** only the ground without a sign.
- **Condors:** the shadow is larger and darker, with a pale rim, and it no longer goes away when one comes near. The birds stay on the map of 1.2 km (his choice, 0.14.31).
- **Start *cuesta*:** the foot of a climb of 76 m at 10 % or more. At 150 m and 12 % none was found in eight tiles: this land is gentle. The words under the picture say when the staff helps.
- **Verified (editor, final code):** EditMode suite 415 passed, 0 failed; screens: 127 notes, none without Spanish; *Run all tests* (`noiselab-tests-20261224-190530.txt`): senses, things, places and heat 0 different; battery `interactuar` of twelve cases: two seconds on a fire, +0.55 °C and −10 %; four slopes of four found; walking 40 m uphill (7 m of height), strength 96 % without the staff and 100 % with it, in two of the four (in the other two it never fell).
- **S22, 0.14.33:** his own *Run all tests* (`NoiseLabPerf/S22/noiselab-tests-20261224-183311.txt`): the same zeros; 3.8 ms a step (median).
- **S22:** build 0.14.34 (code 33), 0 errors, installed. Not played.
- **Proposed, not built:** araucarias, the bag, wounds: `research/2026-12-24-araucaria-bag-and-wounds.md`.

## NoiseLab: a night by the fire (sample only)
Date: 2026-12-24 (0.14.33). No runtime code changed. PL-14. Asked for by Claudio after playing 0.14.32 (`research/2026-12-24-feedback-0.14.32.md`). Research, his answers of the day and what was measured: `research/2026-12-24-a-night-by-the-fire.md`.
- **Fire** (`NoiseLab.Wood.cs`): the more wood, the slower it burns, and embers at the end, which warm 0.8 and hardly light. Lit (3 sticks) and loaded with a full bag (4): 5.4 h of flame and 2.7 of embers. *Craft* has *Cargar para la noche*; the panel of rest says until what hour it lasts, whether it reaches dawn and how many sticks are missing.
- **A living flame** (`NoiseLab.Flames.cs`): the flame and the light of a fire tremble, by turns too. Only the picture: the heat and what animals see are the same. Moving shadows: not done.
- **Splash:** eight square drops and one faint ring, in place of three large ones.
- **Condors from afar** (`NoiseLab.Condors.cs`): a place was only known some 40 m away, so the call from 130 m could hardly be given. Now the tiles around are asked for a puma's kill; the call is from 300 m, with direction and distance, and a point stays on the edge.
- **Staff:** a stick in the hand takes 0.8 of the effort uphill (10 % or more) and on hard ground; nothing on the level.
- Battery: legs `load` and `condors`. Log: `fire` is `fed` (with, left, lasts) and `embers`.
- **Found on the way:** with embers at half the heat, the cold woke one at 04:20 beside a fire on the snow; at 0.8 both nights (snow and forest) reach 06:00.
- **Verified (editor, final code):** EditMode suite 415 passed, 0 failed; screens all True, 122 notes with none lacking its Spanish; *Run all tests* (`noiselab-tests-20261224-174457.txt`): senses 0 of 4,096 cells differ, things 0 of 3,224, places 0, heat 0, the story the same twice; battery `noche` of eight cases without exceptions.
- **S22:** build 0.14.33 (code 32), 0 errors, installed; played by Claudio the same day: «bien», without stutter beside the flame.
- **His runs of 0.14.32** (S22): of six steps of the story, three led to a place of the same kind; see §6 of the research note.
- **Known limits:** the staff has been seen in the battery on almost level ground only; the cost of the flame on the S22 is not measured, but he saw no stutter.

## NoiseLab: the story, the hands and the rest (sample only)
Date: 2026-12-24 (0.14.32). No runtime code changed. PL-14. Asked for by Claudio after playing 0.14.31 (his words: `research/2026-12-24-feedback-0.14.31.md`). Research and design: `research/2026-12-24-story-hands-and-rest.md`; other games: `research/2026-12-24-machines-in-other-games.md`.
- **Story** (`NoiseLab.Story.cs`): the only way to play a game. It leads to the area where the next place is, never to its cell: first the pairs that tell something, then the kinds seen least, always within reach on foot. No end but death or leaving. The places are the world's; nothing is put there. The goal in metres and the hunt stay in the tools and the batteries.
- **Sitting and waiting** (`NoiseLab.Rest.cs`): strength ×2, by a fire ×3; seen less; 1, 3 or 6 hours, till sunrise or sunset. Only the cold or the heat end a wait.
- **Hands and Craft** (`NoiseLab.Equip.cs`): right and left; striking an animal beside one; a stick saves effort in the water. *Craft* in place of *Antorcha*. One `panel` at a time, and time stands still.
- **Senses:** «Vista», «Mi ruido», «Mi olor» in a panel that folds, each with its line. **What one smells** (carrion, dung) comes as threads down the wind.
- **Water:** what falls in it splashes and sinks; what has `floats` goes on, by the current or by 3 % of the wind.
- **Places:** the dung heap calls by smell, the blind by its stones. Condors: near, only their shadow, smaller; the birds, on the map of 1.2 km.
- Tracks fainter from the start. The mixed view is gone.
- Log: `chapter`, `sits`, `stands`, `hand`, `strike`. Battery: field `story`; legs `sit`, `strike`, `right|left <thing>`, `wet <thing>`, `meet`, `downwind`.
- In the editor: suite 415/415 (04:40); battery `historia`, 9 tests, 0 exceptions (04:43): the case `olor-bosta` recorded one picture, so it was run again by itself with another walk (04:54), and its smell was seen; *Run all tests* (04:44), senses 0 of 4096 cells differ, things 0 of 3224, places made twice 0 differ, five chapters of the story lived twice the same, none out of its area; screens, everything True, 120 notes in Spanish (04:46).
- Android build made by the agent (348 s, 0 errors), installed on the S22 (04:53), opened without exceptions. Wrapped: https://claude.ai/artifact/4qhxsoAuQumBpAtPHwH278.
- **Played by Claudio the same day** (`research/2026-12-24-feedback-0.14.32.md`): seven things liked, the story «no se nota». A fire never lasts a night (cap of two hours), the splash is too big, the condors were not found. Accepted: whale, prints and trunk; the trace between places.
- **Known limits:** looking for the next place stops the picture some 40 ms at a time on the PC, up to nine times, not measured on the S22; the trace on the ground between two places is not built; to defend oneself has no use until there is a puma.

## NoiseLab: places with a story, campfire and the bag (sample only)
Date: 2026-12-24 (0.14.31). No runtime code changed. PL-14. Asked for by Claudio after playing 0.14.30. Research: `research/2026-12-24-places-and-machines.md`; card and catalogue: `reference/places-catalog.md`.
- **Places** (`NoiseLab.Places.cs`): eight machines after *Brogue* (a table of parts with relations; whole or nothing; ten tries), within one tile, over ground that exists. Tiles, Door and maps do not change. Wetland with fireflies and frogs, puma's kill with condors, dead of thirst, dead of a winter, lagoon of the giants, dung heap with its herd, hunter's blind, old hearth. New start *historia*.
- **New rule** in `project_instructions.md`: *Places are machines*.
- **Wood and fire** (`NoiseLab.Wood.cs`): sticks that go down the river and strand; campfire of three sticks, an hour, fed with sticks or dung. Swimming puts the torch out.
- **Seen moving** (`NoiseLab.Slide.cs`): animals and what is thrown are drawn over the picture, going; the rules are the same.
- **Bag, data and wind** (`NoiseLab.Bag.cs`); *Arrojar* with its choice; bones as a thing to throw.
- **Mirar** in words; the areas only with *Ver sentidos*, and gone 5 s after losing the animal. **View:** Signos, Colores, Mixta (`groundView`, in place of `plainView`).
- **Fixed:** a second tap on *Recoger* walked; gravel could not be told; tracks did not fade; the check of the thrown stones only looked 20 cells east (False on the S22 in 0.14.30).
- Log: `place`, `found place`, `signal`, `fire`. Battery: field `place` (a machine, or `survey`), legs `fire`, `feed`, `to place`, `give`.
- In the editor: suite 415/415 with the final code (03:03); battery `lugares`, 10 of 10, 0 exceptions (02:58); *Run all tests* (03:00), senses 0 of 4096 cells differ, things 0 of 3224, places made twice 0 differ; screens, everything True, 97 notes in Spanish (03:02). After the battery and the screens only one text of the bag was made shorter.
- Android build made by the agent (411 s, 0 errors), installed on the S22 (03:11), opened without exceptions; not played yet. Wrapped: https://claude.ai/artifact/NwERp38YxXD9HX19v5eAgS.
- **Known limits:** nobody has played it with a finger; lights and condors only move when time goes by; fauna from summaries of searches; distances and how often, ours.

## NoiseLab: things to pick up and throw (sample only)
Date: 2026-12-24 (0.14.30). No runtime code changed. PL-14. Asked for by Claudio after playing 0.14.29. Research and rule: `research/2026-12-24-items-and-torch.md`.
- **Things** (`NoiseLab.Items.cs`): stones without end from gravel and from the bed of a fast river, loose stones, sticks by the trunks, dung of the signs. Taken from one's cell or beside it, a second each. This replaces the counter of three stones; another herd no longer gives three more.
- **Thrown:** each thing with its three reaches, its noise and its stun; dung only scares. What falls stays there; in water it is lost.
- **Torch:** a stick, 40 min of the world. It tells at 10 min and when it ends. The one of the tools stays free.
- **A throw that cannot hit** is told first and spends nothing; a second tap throws.
- **Senses pinned** (`pinned`, `NoiseLab.Insight.cs`): the areas of one animal stay while one moves and sees it.
- **Cross:** its middle waits one second. **Signos:** the game without signs (`plainView`), only the picture; the first of the ways to draw it (PL-13).
- Log: `take`, `pin`, `torch` with what is left, `stone` with what was thrown. Battery: `take`, `hold`, `to stone|stick|gravel`.
- With the final code, in the editor: suite 415/415 (01:19); battery `objetos`, 9 of 9; *Run all tests* (01:21), senses 0 of 4096 cells differ, things 0 of 3224; screens, everything True (adventure 1, start 2), 73 notes in Spanish.
- Android build made by the agent (383 s, 0 errors), installed on the S22 (01:30), opened without exceptions; not played yet. Wrapped: https://claude.ai/artifact/LtEhH1jeA79J8B9EyMp5ym.
- **Known limits:** nobody has played it with a finger; swimming does not put the torch out; weights and reaches are ours.

## NoiseLab: finding the guanaco (sample only)
Date: 2026-12-24 (0.14.29). No runtime code changed. PL-14. Asked for by Claudio after 1,754 steps without a guanaco. Research and rule: `research/2026-12-24-tracks-and-water.md`.
- **Signs** (`NoiseLab.Tracks.cs`): footprints, browsed branches, dung and dust baths, with their time and direction, found from close by. A herd is born with the way it came by.
- **More herds:** two of each three tiles of 305 m, also in forest. In a hunt, another comes by when the nearest is over 110 m away.
- **Thirst:** every four hours of the world (ours) they go down to fresh water within 80 cells.
- **An animal looked at** (`NoiseLab.Insight.cs`): *Mirar* on a seen guanaco shows from where it would see, hear and smell one, by the rule that decides (`SensesOf`). This replaces «only one's own senses» for a chosen animal, asked for by Claudio.
- **Why one was noticed:** every sense that counted, in the note and as dots; also when the one that sees is not seen. The note stays 4 s.
- **Stone:** a third reach, 10 to 20 m, 70 % to 30 %, told before throwing. Up to 10 m still without dice.
- **Cross:** an arrow held goes on; a notice, the body or deep water stops it.
- **A place of one's own:** a tap on the planet of the start screen, or *Play here* in the tools; *La misma* repeats it.
- Log: `herd`, `sign`, `drank`; the herd of a hunt is now written. Battery: legs `track N`, `look`, `throw`.
- With the final code, in the editor: suite 415/415 (00:23); screens, everything True (adventure 1, start 2), 61 notes in Spanish; *Run all tests* (00:20, 58.9 s), senses 0 of 4096 cells differ and the same lived twice, signs included; battery `rastros`, 12 of 12.
- Build 0.14.29 (code 28, 416 s) installed on the S22 at 00:33 over wireless adb (version read from the phone); it starts, not played yet. Wrapped: https://claude.ai/artifact/DpGLedzjSLwq9RxmvW1bnh.
- **Known limits:** nobody has tracked or held an arrow with a finger; four of five tracking games touched one, all begun some 60 m from a herd; without a hunt, a 313 m walk found no sign.

## NoiseLab: the hands of the hunt (sample only)
Date: 2026-12-23 (0.14.28). No runtime code changed. PL-14. Asked for by Claudio after playing 0.14.27.
- **Zoom** (`NoiseLab.Near.cs`): x1, x2, x4. It only magnifies the middle of the picture; the window stays at 64 cells, so heat, paths and animals do not change (the same hunt at x1, x2 and x4: 48 steps, the same two hits). Known animals out of the picture leave a mark at its edge. x1 as it comes.
- **Cross** of eight directions, one step a tap; on as it comes on phones, with a button to hide it. **One gait button:** Sigilo, Andar, Correr.
- **Reach of the stone** (white 10 m, gold 6 m) while choosing, and **how far one is heard** at the three gaits when the gait changes. *Vista*, *Oído* and *Olfato* switch each layer. *Distancia* is on as it comes.
- **After a hit** the game keeps saying how long the animal is stunned and whether one arrives at this gait or running; the gait button turns gold if running is enough. The note that said to run already existed, and went away with the first step. The throw used up one of the five seconds; now they are five.
- **The difficulty changes the animals** (ours, not measured): they learn x0.7 / 1 / 1.4, flee within 34 / 42 / 52 m, stay stunned 8 / 5 / 3.5 s.
- Battery: fields `near`, `hard`; legs `creep N`, `aim`. `screens.trigger` checks zoom, taps and cross.
- With the final code, in the editor: suite 415/415 (20:18); screens, everything True (adventure 1, start 2); *Run all tests* (20:20, 61.6 s): senses, 0 of 4096 cells differ; battery `manos`, 11 of 11.
- Build 0.14.28 (code 27, 652 s, with Burst; version read from the apk) at 20:32, in `<host>/Builds/NoiseLab-claude.apk`. Installed on the S22 at 23:32 over wireless adb (0.14.28, code 27, read from the phone). Played by Claudio that night: in the long game (1,754 steps, mostly forest) no guanaco was seen; causes and his ideas in `planning/active/NEXT_SESSION.md`.
- **Known limits:** nobody has hunted with a finger; one hunt for each difficulty (62 and 66 steps; hard not done in 89); all 14 stones hit; the gentle and hard lines of *Run all tests* do not tell the difficulties apart, since no animal notices anyone in that place. With `adventure=12, start=5` the screens gave one False (same start, another goal from the tools); not looked into, a possible cause, not checked, is that game and tools differ in cold and current.

## NoiseLab: the senses, the guanaco and the stone (sample only)
Date: 2026-12-23 (0.14.27). No runtime code changed. PL-14. Order accepted by Claudio; the torch, the gaits and the distance on the map asked for by him.
- **One rule of the senses** (`NoiseLab.SenseRule.cs`) for who walks and for an animal: sight, hearing and smell add up to a certainty. What one does not see goes dark (*Darkness* 0.5, *Remembers* 4 steps; the ground is remembered, animals are not). Own noise and smell show by themselves for some seconds when they give one away, without saying to whom.
- **Guanacos** (`NoiseLab.Animals.cs`): herds by tile that graze, look, watch, call, flee and tell each other. They live by the seconds of who walks; while one flees the world goes at x1. Inland wind of 3 m/s that turns by day: **ours, not measured anywhere**.
- **Stone, torch, gaits** (`NoiseLab.Hunt.cs`): three stones, 10 m, sure under 6 m, stun for 5 s. *Sigilo*, *Andar*, *Correr*. The torch gives light, not heat. A fifth goal, *guanaco*: hit one and touch it.
- **Map:** *Distancia* says how far the goal is; kept, off as it comes.
- **Tools:** section *Senses and animals*; an Idle stop, *Noticed*. Battery: `animals`, `gait`, `dark`, `remembers`, `hunt`, `torch`, `traces`, and the legs `hunt N`, `gait x`, `torch`, `stone e,n`. *Run all tests* ends with `senses:`.
- `screens.trigger` plays a hunt to its end from Home and checks 47 notes in Spanish.
- With the final code, in the editor: suite 415/415 (17:21); *Run all tests* (17:22): senses, 0 of 4096 cells differ and two equal lives are the same; screens, everything True; battery `sentidos` 10 of 10, 4 of 7 hunts done by the program.
- Build 0.14.27 (code 26, 549 s) installed on the S22 by adb at 17:33 (`versionName` read). **PASS by Claudio on the S22** (2026-12-23, 18:25, its seven steps).
- **Measured on the S22** (*Run all tests*, 23.2 s): sight 0.17 ms, animals 0.01 ms for each of their seconds (0.03 the slowest), a walking step 3.3 ms median; senses, 0 of 4096 cells differ.
- **Found in his logs:** both stones hit (6.4 and 7.6 m) and neither guanaco was touched. The stun lasts 5 s and a sneaking step on that scrub takes 4.8 to 6 s; the program that hunts runs once it hits, and the game does not say so. Not fixed yet.
- **Known limits:** every stone thrown so far has hit (11 of 11); the difficulty does not change the animals.
- Note: `research/2026-12-23-senses-in-noiselab.md`. Wrapped: https://claude.ai/artifact/ViXhFU3QTjAcJSYotzsEur (`research/2026-12-23_el-guanaco-y-la-piedra_wrapped/`). Answered the same day: the three decisions accepted (distance on, difficulty changes the animals, survival next) and six requests for the controls (note, §6); none done yet.

## NoiseLab: the game, second round: in Spanish, with a map of the way walked (sample only)
Date: 2026-12-23 (0.14.26). No runtime code changed. PL-14. Asked for by Claudio in the wrapped of 0.14.25.
- **Spanish** (`NoiseLab.Spanish.cs`): Home, the game and its end. The rules, `walkNote` and the log still speak English; `Said` translates what is drawn, by a list. A new note of the rules needs its line there.
- **Map** (`NoiseLab.GameMap.cs`): 1.2, 5, 20 and 80 km and the planet, with the way walked, the start, the walker and which way the goal lies (not where it is). Each is made when first asked for and again once one is a quarter of its width from its middle. The arrays of the window are made again at once from its tiles.
- **When** (`NoiseLab.When.cs`): hour (dawn, morning, noon, afternoon, dusk, night), season and moon, on Home. Dawn, dusk and the season are of each place looked at. As it opens (morning, any, any) a game begins as in 0.14.25. Kept in `NoiseLab.game` and `gameLast` (three numbers more; the old ones are read); log: `chosenHour`, `chosenSeason`, `chosenMoon`.
- **Words under the window:** what happens (gold) and what one stands on, without numbers. **Mirar:** a tap reads a cell, takes no time and does not walk. The cuts of the current (0.5 and 1.5 m/s) and of the depth are ours.
- **Not done:** the rectangular window. `walkAcross` is the side of a square in the window, the heat, the way, the drawing and the battery.
- **Known limits:** the map has neither the season nor the hour.
- Checked in the editor with `screens.trigger` (adventure 12 on a coast, 7 by a rapid): the same game from Home, *Again* and the tools; 0 s go by with the map open; the window (picture, modes, heights, temperatures) equal before and after making four maps; tools given back; 28 of 28 notes in Spanish; the track has every cell walked; 12 games at other hours, seasons and moons. Maps, 98 to 531 ms on the PC.
- With the final code: suite 415/415 (16:31), screens again with the same results, *Run all tests* with the same differences as 0.14.25 in its 40 comparisons. Build 0.14.26 (code 25) installed on the S22 by adb at 16:33 (`versionName` read). **PASS by Claudio on the S22** (2026-12-23, 16:52, its five steps).
- Wrapped with the phrases to review: https://claude.ai/artifact/LGZJYhWhmSzkqYUPRsoNpH (`research/2026-12-23_el-juego-en-castellano_wrapped/`). Answered the same day: all liked, no phrase changed; the rectangular window accepted, as a batch of its own after the guanaco; the distance in the map, "with a toggle".

## NoiseLab: the adventure as a game, apart from the tools (sample only)
Date: 2026-12-23 (0.14.25). No runtime code changed. PL-14. Asked for by Claudio; he decided that the app opens on a start screen, that the difficulty is the cold and the current, and that a button opens the map.
- **Three screens** (`NoiseLab.Game.cs`): *Home* (start, goal, difficulty, *Play*, *Again* and *Tools*), the game (the window, the icons of the body, the gold point, one line only when something happens, and *Idle*, *Rest*, *Map* and *Leave*, which asks twice) and the tools as they were.
- **Fixed rules:** *gentle* Cold 1; *normal* Cold 2; *hard* Cold 3 and Current x2. Nothing on the game's screen moves them. What the tools had (place, hour, sliders) is kept and given back on leaving.
- **Map:** the ×32 picture with a plain sea by its depth, made once for each map; while it is open no time goes by, not even with Idle.
- **Tools:** *Play* and a section *Adventure* (*Adventure*, *Start*, *Log*, *Mark*, *Goal*, wide buttons) on Map > View, and the same section beside the picture. *Wake up* goes with *Body*.
- **Log:** the first line says `mode` (game or tools) and, in a game, `difficulty`. A battery and *Run all tests* close the game first.
- Checked in the editor: suite 415/415; adventure 12 begun from the game, with *Again* and from the tools: the same place, goal and date; with the map open and Idle on, 0 s go by; the tools get back what they had; a battery of 18 tests writes the same logs as 0.14.24, 0 lines differ; *Run all tests* (13:47), the same differences as before. On the PC the planet takes 96 to 133 ms, and beginning, 3.7 to 4.1 s the first time and 0.2 to 0.6 s again.
- **On the S22** (Claudio, 23 Dec): PASS, all seven steps. In his logs, five goals one after another with the same body in 225 s; starts of 0.85 and 1.12 s; no game on *hard*, no danger met. *Run all tests* not run there.

## NoiseLab: a start by a rapid, sparks of the moon, and a button that says Idle (sample only)
Date: 2026-12-23 (0.14.24). No runtime code changed. PL-14. Asked for by Claudio after playing 0.14.23 on the S22.
- **Start: rapid** (`NoiseLab.Start.cs`): on the bank, 4 m from the white water of a gorge (`GorgesNear` around a cell with a river); the window must have water at 2 m/s or more. Needs *Narrows* and *Rapids* over 0. Not one of the surprises: adventures of before begin where they did.
- **Glints** (`DrawGlints`, slider, 0.5 at first; battery `glints`): at night, sparks of the moon on the river, many on white water and a few where it is calm. No state: clock and place. Still while time is by turns.
- **Idle button:** it said only *By turns* when off, so nobody could find Idle. Now *Idle: off* / *Idle: on*, and it says why when it cannot start.
- Checked in the editor: suite 415/415 (10:05); 12 of 12 adventures begin by a rapid, 0.8 to 2.6 s each on the PC; with *Glints* 0, 11 of 11 maps equal to 0.14.22; none by day nor with a new moon; *Run all tests* (10:07), plain C# against Burst as before. Cost of the glints not measured.
- **On the S22** (Claudio, 23 Dec): Idle, glints, start by a rapid and flake, PASS; he likes *Glints* from 0.3 to 0.6. Read in his logs: five starts, 0.6 to 3.8 s; no goal reached and no death. The body never went under 36.9 °C in them, so the flake (36.5) has no trace there. *Run all tests* not run there with this version.

## NoiseLab: a flake or a sun in place of the bar of temperature (sample only)
Date: 2026-12-23 (0.14.23). No runtime code changed. PL-14. Asked for by Claudio: the bar under the walker was too intrusive.
- **Icon:** 7 × 7 points under the walker, only once the body is harmed: a flake under 36.5 °C, a sun over 37.5 °C. The bar of temperature is gone; the line of strength and the colour at the edges stay.
- **Test map:** it opens in the rapid (`xf=-184,350`).
- Checked in the editor, in recordings: none at 37 °C, the flake at 36.5, the sun at 37.5; the stop of Idle for heat was seen to fire too.
- **0.14.22 on the S22:** panel and stops PASS (Claudio). *Run all tests* (07:07, 39 s): plain C# against Burst, 0 differ. For a picture on foot, flecks 2.45 ms and logs 0.69; the field of the river 66 ms each time it is made (4 to 5 on the PC). Moon foam not yet seen by him.

## NoiseLab: a panel that folds, stops one can choose, and foam under the moon (sample only)
Date: 2026-12-23 (0.14.22). No runtime code changed. PL-14. Tiles, map code and the door are the same. Design: `planning/active/ARRANQUE_tiempo_y_panel.md`.
- **Sections:** `NoiseLab.Sections.cs`: On foot, Time and stops, Sky and sea, Ground and rivers, Planet, Place and seed, Readings. The device remembers which are open; the first two are, at first. The scale, Back, the signs, Walk and Idle are always in sight. A battery finds a slider in a folded section.
- **Stops of Idle:** cold, heat and current with a limit; rested, sun and tide, on or off. Cold 36.5, heat 37.5 and current 2 m/s at first. Being spent, unconscious or at the end of an adventure always stops. *Rest* and *Sleep* keep their own.
- **Moon foam:** at night, foam and white water shine with the moon (0.7 at first; 0 = as before).
- **Battery:** fields `stops`, `moonfoam`.
- Checked in the editor: suite 415/415 (05:27); 923 of 923 pictures equal to 0.14.20 with the new controls at 0; *Run all tests* (05:25), plain C# against Burst, 0 differ. Stops seen to fire in a battery: cold, current, sun, rested. Not seen: heat, tide, and the panel itself on a screen. Cost of the foam not measured.

## NoiseLab: water one can read, and time that goes by on its own (sample only)
Date: 2026-12-23 (0.14.21). No runtime code changed. PL-14, R2b. Note: `research/2026-12-23-river-legible.md` §5b.
- **Eddy** (`ed=`, 0 to 0.5, opens at 0.34, twice as measured): a code with `rp=` and no `ed=` reads 0.17, the same bits as before. **Rocks** (`rk=`, absent = 0): one row in each 20 m of a rapid, a `Boulder` that blocks, with a wake of foam; the current is not turned aside.
- **Flecks** and **Driftwood** (`NoiseLab.Drift.cs`, `DriftJob`): foam, leaves and logs that follow the current, without state: where each is depends on the clock and the place. Only drawn, not in the code of the map. Slider *Drift time*.
- **By turns / Idle** (button, space bar, slider *Idle speed*): time goes by until the body passes a mark of cold or heat, or is spent. The marks are fixed for now.
- **Fixed, from before:** a stroke that the current undid to the cell was taken for a pole and dropped the walk.
- **Battery:** fields `flecks`, `driftwood`; part `idle N` of a walk.
- Checked in the editor: suite 415/415 (05:05); new controls at 0, 923 of 923 pictures equal to 0.14.20; *Run all tests* (05:07), plain C# against Burst, window moved and clock gone round, 0 differ. Water through the pool with 0.34 is 1 to 3 % over that with 0.17. The button and the space bar were not pressed by hand. Not run on the S22.

## NoiseLab: starts to choose, goals one after another, and an interface that hides (sample only)
Date: 2026-12-23 (0.14.20). No runtime code changed. PL-14. Tiles, map code and the door are the same. Note: `research/2026-12-23-goal-and-cold.md`, «Segunda vuelta».
- **Starts:** `NoiseLab.Start.cs`, button *Start*: surprise (default), anywhere, coast, summit, shelter, valley; found in one tile of the ground (9.8 km) after the planet's grid.
- **Goals:** 500 m by default; of two directions with a way, the one with more to climb, wade or go round; *Go on to another goal* with the same body and hour.
- **Interface:** a small gold point at the edge; the bars of the corner are gone: lines under the walker and tinted edges, only when tired, cold or hot. The arrow of the breeze is smaller.
- **Cold** opens at 2 (twice the published rate). Battery: field `start`, part `next`; its own defaults stay at 300 m, cold 1, anywhere. Log: `place`, `next goal`.
- Checked in the editor: suite 415/415 (04:38); *Run all tests* (04:36), 0 of 4,096 cells differ in walk, door and heat; battery `desde-la-cima` 7 of 7. Not run on the S22.

## NoiseLab: rivers that narrow, run white and turn back (sample only)
Date: 2026-12-23 (0.14.19). No runtime code changed. PL-14, R1 and R2. Note: `research/2026-12-23-river-reach.md` §9.
- **Narrows** (`nw=`, `NoiseLab.Narrows.cs`, `NarrowRule`): width by slope and rock, and gorges of 12 widths placed by a die with the salt of the stretch; as deep as narrow. **Rapids** (`rp=`): white water in the last half of a gorge, a pool after it, and an eddy along its banks. Both 0 to 1, 0 by default. In the close pictures, the tiles of *Walk* and the door; no height changes.
- With *Narrows* on, a pixel asks the nearest point of the whole stretch, not of each line the picture cuts it in: a window moved changed 8,938 pixels before that.
- Checked in the editor: with both at 0, types, depths, flows and colours equal to the code of before in 8 cases (4 places, with and without meanders); plain C# against Burst and a window moved, 0 pixels differ at four gorges; suite 415/415 (03:01); *Run all tests* (03:01), 0 differ in cells, narrows, walk, door and heat; battery `rio-que-reacciona` 12 of 12. Not built for the S22.

## NoiseLab: a goal for each adventure, and cold one can set (sample only)
Date: 2026-12-23 (0.14.18). No runtime code changed. PL-14. Tiles, map code and the door are the same. Note: `research/2026-12-23-goal-and-cold.md`.
- **Goal:** `NoiseLab.Goal.cs`: a point *Goal* metres off (slider, 0 to 600, 300 by default) from the seed and the number of the adventure, with a way on foot found by A* over the tiles between the two, never swimming; another direction where there is none. A gold arrow, a gold frame and an end of its own (`goal` in the log).
- **Cold:** out of the water the body cools at 0.095 °C an hour per degree instead of 0.35, set on the published hours of Tikuisis (1995, abstract read) for who sits naked at -30 to 0 °C; water as before. Sliders *Cold* (0 = harmless) and *Warmth* (`Body.warmth`, what clothes will set).
- **Battery:** fields `goal`, `cold`, `warmth`; `walk: "goal"`; a goal in adventure 0 when asked for.
- Checked in the editor: suite 415/415 on the final code (02:44); *Run all tests* (02:02), 0 of 4,096 cells differ in walk, door and heat; battery `un-lugar` 10 of 10 twice with the same events; 84 starts with a way, ten walked to the end. Build 0.14.18 installed on the S22, not opened there yet.

## NoiseLab: senses and animal behaviour, design only
Date: 2026-12-22. No code of the package or the sample changed. PL-14. Note: `research/2026-12-22-senses-and-behaviour.md`; JavaScript prototype and its checks in `research/2026-12-22_sentidos_wrapped/`.
- **Proposed:** one rule for player and animals: sight, hearing and smell are reaches in metres, certainty grows inside them, no dice; an animal is a row of numbers and the action worth most wins; a crouch against the player always leaves a sign.
- **Answered (2026-12-23):** own noise and scent, yes, with a toggle and on their own when they give you away; unseen terrain goes dark; the guaranteed sign gets a toggle to be tried; guanaco before puma, with stones to throw.
- **Second design (2026-12-23):** the senses view from any creature, field of view, guanaco diet (Chile), stone, two clocks. Note: `research/2026-12-23-senses-view-and-guanaco.md`. Still no game code.

## NoiseLab: game logs, a first Adventure and three faults of the body (sample only)
Date: 2026-12-22 (0.14.17). No runtime code changed. PL-14. Tiles, map code and the door are the same. Note: `research/2026-12-22-telemetry-and-adventure.md`.
- **Log:** `NoiseLab.Trace.cs`: one JSON Lines file per game in `NoiseLab-outputs/partidas/` (in a battery, beside its pictures), each line handed over as it happens; every step, tap, rest, control and change of state, with the whole body and the heat by parts. It only reads. Buttons *Log* (on by default) and *Mark*. Read with `partida.py`. Nothing leaves the device.
- **Adventure:** `NoiseLab.Adventure.cs`: a start on habitable land from the seed and the number of the game, 8:00, world at x10; death by drowning (6.5 s of warning), cold or heat; an end that says the cause. `AdventureRule` is public and has no state.
- **The three faults of 0.14.16, fixed:** afloat 2.0 METs, so strength comes back in cold water; being spent drops the goal, and a tap on oneself stops; Rest ends when the body leaves 37 °C; a fire warms 25 °C at one metre instead of 60 (slider *Fire heat*); button *Wake up*.
- **Battery:** fields `hand`, `adventure`, `fireheat`, `log`.
- Checked in the editor: suite 415/415 (19:48); *Run all tests*, 0 of 4,096 cells differ in walk, door and heat; battery `telemetria` 9 of 9 twice with the same events, and 0 of 96 pictures differ with the log on and off; battery `aventura` 11 of 11. Installed on the S22, not run there yet.

## NoiseLab: the body, the clock and the seasons (sample only)
Date: 2026-12-22 (0.14.16). No runtime code changed. PL-14. Tiles, map code and the door are the same: all of it lives in the window of *Walk*. Note: `research/2026-12-22-body-clock-and-seasons.md`.
- **Body:** `NoiseLab.Body.cs`: strength (spent over 3.3 METs, back when still; at 0 one waits for a quarter; its most shrinks with cold and hours awake) and the heat of the body, which keeps the cold after the water. Buttons *Body*, *Rest*, *Sleep*; two bars. `BodyRule` is public and has no state.
- **Clock:** slider *Time*, 0 to 60, 0 by default: walking moves the hour, the moon and the date.
- **Seasons:** `NoiseLab.Season.cs`, sliders *Date* and *Seasons*: height of the sun, length of the day, air and sea with their delay, snow of the season (it counts for the step), dry grass, leaves of autumn. `SeasonRule` is public and has no state.
- **Asked by Claudio on 0.14.15:** Heat has an absolute scale with a legend (blue, grey 17 to 24 °C, yellow to red); darker nights and brighter full moons, stronger dawn and dusk; the lines of *Levels* are no longer drawn over water.
- **Battery:** fields `body`, `time`, `date`, `seasons`; `walk` with legs and `rest`.
- Checked: suite 415/415 (15:50, 15:54); probe on three windows, plain C# against Burst 0 of 4,096 and the door 0; battery `cuerpo-y-estaciones` 16 of 16 in the editor. Claudio, on the videos: the five questions «me gusta». On the S22 (17:40, Burst): PASS, with three faults left open: afloat in cold water the strength never comes back (2.5 + 1.0 METs over 3.3), Rest by a fire goes on until one faints, and there is no way back from unconscious.

## NoiseLab: rock shelters and height seen while walking (sample only)
Date: 2026-12-22 (built 21 and 22). No runtime code changed. PL-14.
- **Rock shelters (aleros):** `NoiseLab.Roof.cs`, a layer of its own (`roofs`) in the tile and in the door; slider *Shelters*, code `ro=`, 0 = none. A cell at the foot of rock goes under it
  2.4 to 9.5 m deep, about one stretch in ten. `GroundCell.Overhead(thing, roof)`. Note: `research/2026-12-21-caves-overhangs-and-roofs.md`.
- **Hour:** `NoiseLab.Hour.cs` (0.14.14), a slider from 0 to 24: the sun of Heat moves, the window darkens at night, fires and lava give light. `HourRule` is public and has no state.
- **Tides:** `NoiseLab.Tide.cs` (0.14.15), the sliders Moon and Tides: the sea goes down from the coast of the map, which is its highest, by two waves; it leaves sand, mud and pools that are walked; the moon lights the night. The tiles and the door give the sea at its highest. `TideRule` is public and has no state.
- **Air:** `NoiseLab.Air.cs` (0.14.15), the slider Swing: the air warms by day and cools by night, by the distance to the sea, the moisture and the height. Only the degrees at the foot. `AirRule` is public and has no state.
- **Heat:** `NoiseLab.Heat.cs` (0.14.13), what one feels on each cell at noon: sun, shade of crowns and rock, slope, snow, and fires and lava put by hand to try it. `HeatRule` is public and has no state. Note: `research/2026-12-22-heat-map.md`.
- **Water and breeze:** `NoiseLab.Exposure.cs` (0.14.15), the sliders Water and Breeze: who is in the water feels it, the sea as its currents leave it; the wind between land and sea turns with the hour. `PlaceRule` is public and has no state. The battery sets the controls of all these and is started by `ClaudeTests/battery.trigger`. Suite 415/415; S22: installed, not looked at.
- **Height:** `NoiseLab.Height.cs`, five buttons that mix, for the picture only: *Lines*, *Tint*, *Levels* (z levels of 1.2 m), *Shade*, *Text* (with the mean temperature of the window).
  Opens with *Levels* and *Text*, the ones Claudio chose; which the game keeps is decided in `mundo-islas`. Note: `research/2026-12-22-height-in-signs.md`.
- Checked: suite 415/415 on 0.14.10 and 0.14.11; S22 (0.14.10) `roof:` 0 of 65,536 cells differ; Claudio on the S22: the shelters read well, Levels with Text works best.
- Not checked: `walk:` and `door:` with shelters inside their window; 0.14.12 looked at by Claudio.
- 0.14.11 (lines on the levels, mean temperature): PASS by Claudio. 0.14.12: the app opens on Map > View; 305 m opens on foot with small signs; the foot of the window is smaller; heights in «m s. n. m.».

## NoiseLab: the door (H0b of mundo-islas) and what one stands on (sample only)
Date: 2026-12-21. No runtime code changed. PL-14; the door is the milestone H0b of `mundo-islas`. Explained in https://claude.ai/artifact/Mzk1AW9dK9tZUk5GSxzuX2 (source:
`research/2026-12-21_la_puerta/`). Three choices of Claudio's, as recommended:
the interface lives in `Islands.Samples` until the migration (H6); the proof is a class of its own inside *Run all tests*, so that it runs on
the S22 too; a tile carries no colours.

**What.**
- **`NoiseLab.Door.cs` (new):** `IGroundSource` (`Tile(tx, ty)`, `Key`, cells across a tile, metres across a cell, tiles round the planet and
  from pole to pole, metres of a unit of height, names of types and of things), `GroundCellTile` (types, things, depths, heights, the current:
  the arrays *Walk* reads, not copied) and `GroundCell` (kind, level and middle of a thing's byte). `NoiseLab` implements it explicitly: the
  tile comes from the tiles *Walk* keeps; a missing one is made as always (the view is taken to its corner) and the view, the colour, the
  scale and the picture are put back. No code moved: splitting «make a tile» from «the view» belongs to the migration.
- **`DoorCheck`** (same file, not part of `NoiseLab`): asks through the interface the cells of the window of *Walk*, made again, and compares
  types, things, depths, heights and currents; counts how one is on each by `StepRule`. Line `door:` of *Run all tests*.
- **What one stands on** (asked by Claudio): two short lines at the foot of the window while walking, new at every step: how one is, the
  ground and the thing; the water, its current with a compass point, the last step and the cells carried; or what stopped the walker.
- `TrimCellTiles` is the loop that was inside `MakeWalkPicture`, now shared with the door.
- **Under a crown** (idea of Claudio's, after the commit of the door): the crowns of trees (broadleaf, conifer, palm, riverside tree) within
  4 cells (4.8 m) of the walker are painted mixed with the flat colour of their ground, the more the nearer (0.8 to 0.4); with signs, they
  show the sign of the ground. Always, under a crown or beside it (asked by Claudio after seeing it start only once inside). Trunks that
  block stay. The first line at the foot says «under a conifer». Only the picture of the window: cells, rules and the far pictures are the
  same. No button. `GroundCell.Overhead(thing)` says it through the door: the place for caves, overhangs and roofs later (his note).
  On the S22 (0.14.8) Claudio saw it too alike: the type «forest» is green, so the ground under a crown hardly differed from the crown. So
  (his choice of A + B): under a crown one sees leaf litter (#5C462E) on a forest and any other ground in its own colour in shade (0.95 to
  0.6 of it), and a light line (#E6EEB4) where what is overhead ends. Editor: «Excelente! Mucho mejor». Suite 415/415 (17:31). **S22** (0.14.9, installed 17:41; *Run all tests* of 17:44, «(Burst)»,
  `door:` 0 of 4,096): the litter and the edge seen in a screenshot taken by adb.

**Evidence.** Suite 415/415 by the bridge (16:44). **Claudio, editor** (*Run all tests* of 16:50, `app: NoiseLab 0.14.6`): `door:` 1 tile
asked through `IGroundSource`; against the window of *Walk*, of 4,096 cells, 0 types, 0 things, 0 depths, 0 heights and 0 currents differ, 0
cells without a tile; by `StepRule` 3,412 walked, 204 waded, 469 swum, 11 blocked, the same as the line `step:`; asked in 44 ms; the view
where it was. The two lines on screen: «funciona excelente». **Not verified:** the S22; a window over more than one tile through the door;
a tile asked while a picture is open. **S22** (build 0.14.7, code 7, made by the bridge in 317 s and installed by adb at 17:07; *Run all
tests* of 17:08, 19 lines with «(Burst)»): `door:` 0 of 4,096 cells differ, the view where it was, asked in 47 ms; `step:` the same cells
as the PC. **Claudio, S22:** PASS; the buttons and the two lines fit, the clearing reads as «I am under it». That build had the clearing
only once under a crown; the change to «always» came after it. **Known limits:** a new tile is made in the main thread (77-130 ms on the PC); the half view next to each pole
has no tiles; whoever keeps tiles must watch `Key`; x64 and ARM still differ in about 1 % of the cells of a walk.

## NoiseLab, step 5d: the ground counts on foot (sample only)
Date: 2026-12-21. No runtime code changed. PL-14, step 5d; it is the milestone H0 of `mundo-islas` (D16). Chosen by Claudio, with three asks of
his: deep water is swum and does not block, a strong current pushes who swims, large trees block. Research, numbers, access log, what was
measured and limits: `research/2026-12-21-walking-cost-water-and-current.md`; battery and probe outputs in the folder of the same name.
Explained in https://claude.ai/artifact/MBmRfwXxFskkuyauJZwP6t (source: `research/2026-12-21_el_suelo_cuenta/`).

**What.**
- **`NoiseLab.StepRule.cs` (new):** the one place that says how one is on a cell (walking, wading, swimming, blocked) and the milliseconds of
  a step, from what a tile keeps: type, thing, depth of water, current, height. On land Tobler's hiking function off a path times the ground
  (de Gruchy et al. 2017) and the thing; water under 1.2 m is waded; from 1.2 m, or from depth x speed 0.8 m2/s (Cox, Shand & Blacka 2010), it
  is swum at 0.4 m/s. The trunk of a large tree (one cell) and a large boulder block. Only + - x / in double and whole milliseconds out.
- **The current of a river:** `RiverBedJob` gives, where a tile of cells asks, the speed of each cell of a river or a stream (m/s east and
  north): the mean Q / (w H), faster where deeper by the root of the depth. Nothing is simulated. The pictures do not ask: their bits are the same.
- **Walking by the rule** (`NoiseLab.Walk.cs`): a tap looks for the quickest way over the window (A*, planned again at each step, drawn as
  dots); an arrow key stops at what blocks; who swims is carried downstream by the current times the seconds of the stroke. Button *Current*
  (off, x1, x2; not in the code of a map). The summary gives the time on foot. A swimmer's sign; a sign on every cell that blocks; *Tap: reads*
  has a line «on foot» while walking (asked by Claudio: a trunk blocked and nothing said so).
- Batteries: `"current": "off" | "x1" | "x2"`. `WalkCheck` adds a line `step:`.

**Evidence.** Probe: 34 fingerprints of the pictures identical before and after. Suite 415/415 (command line 11:19; by the bridge 13:22, with
the last change). The same walk across a river almost 1 m deep at 1.18 m/s: 65 steps and 2 min 39 s with the current off, 95 and 3 min 24 s
at x1 (carried 42 cells), 131 and 4 min 47 s at x2. Looking for the way, 0.2-1.7 ms a step in the editor's C#. **Claudio, editor:** battery
`step-5d` 8 of 8 (13:06), the same numbers to the tenth of a second; by hand: «es justo lo que quería», *Current* works.
**Claudio, later:** the trunks «se ve bien», the line «on foot» PASS. **S22** (build 0.14.6, made and installed by the agent, 14:22): *Run all
tests* of 15:03 without failures, `step:` the same cells as the PC; battery `step-5d` 8 of 8 with the same steps as the editor in the seven
walks (0.1 s apart in one). *Walk* and *Current* moved to a row of their own after a screenshot of the phone (not built for the S22 yet).
**Not verified:** that new row on the phone. **Known limits:** the sea, lakes, wide mouths and oxbows are still water; the speed does not read the slope of the
river; the way is looked for inside the window (76 m); no speed of a Chilean river was found to check ours; the factors of forest, rock, snow
and of each plant are ours.

## NoiseLab, step 5: the zone of 305 m in cells of 1.2 m, and walking (sample only)
Date: 2026-12-20 (night) and 2026-12-21 (S22). No runtime code changed. PL-14, step 5 (5a–5c). Chosen by Claudio. Ways compared, cost, what was
measured and limits: `research/2026-12-20-cell-view-and-walking.md`; battery and probe in `research/2026-12-20-cell-view-and-walking/`. Explained in https://claude.ai/artifact/XDRz5UYE2vRo8BaUpngnsC (source: `research/2026-12-21_caminar/`).

**What.**
- A new scale, **305 m** (*Open 305 m*): a picture of 256 × 256 cells of 2 units (1.19 m). Cells and not pixels of 0.6 m because a `float` holds
  every multiple of 2 units up to x = 16; nothing painted had to move to whole units. Streams keep the 0.1 m³/s of 1.2 km.
- **Walking** (`NoiseLab.Walk.cs`, new; button *Walk* at 305 m with *Colour: Ground*): the walker is the middle of the view, a step is one cell
  (arrows, or a tap and it walks there in a line). The picture is a window of 64 × 64 cells (32 with large signs), one sign or block of colour
  per cell, cut from tiles of 256 × 256 cells fixed to the world (9 kept). *Tap: reads* works on the window. Nothing blocks the walker yet.
- Batteries can walk (`"walk": "east,north"`) and record a picture per step. `ScaleName` writes metres under 1 km.

**Evidence.** Probe, 7 windows: C# against Burst 0 of 65,536; zone moved by cells 0 change; 35 fingerprints of the pictures of before identical;
window against the zone as a picture 0 of 4,096 (5 windows). Suite 415/415 (23:20, by the bridge). PC: zone 23–38 ms, a step 1.5–1.9 ms, a new
tile 32–43 ms. **Claudio, editor:** battery `step-5` 10 of 10 (23:33). **S22** (build of 08:49): *Run all tests* without failures, `walk:` 0
differ, a step 1.0 ms; battery `step-5` 10 of 10 (09:16); a step that makes two tiles, 77–130 ms. Also given by Claudio: reading by taps on the
S22 (of the step before), «PASS, funciona bien, nada raro».
**Not verified:** Claudio's verdict on how the zone and the walk look, and the steps by hand; water painted by brushes inside a zone (lake
shore, wide mouth, old course). **Known:** editor and S22 differ in about 1 % of the cells of one walk, on the edge between two types (x64
against ARM, cause not known). Cosmetic: a hard line of shade on the south bank at 305 m; with signs and *Walk* off, a square is 8 cells.
The app's version not raised (0.14.5).

## NoiseLab, reading the map: what a cell is under the pointer, and signs from 20 km out (sample only)
Date: 2026-12-20 (evening). No runtime code changed. PL-14. Chosen by Claudio the same day. Ways compared, what was measured and limits:
`research/2026-12-20-reading-the-map.md`; battery in `research/2026-12-20-reading-the-map/`. Explained in https://claude.ai/artifact/Qr8DxV9Wzmt3bpzvHbeEVF (source: `research/2026-12-20_leer_el_mapa/`).

**What.**
- `NoiseLab.Read.cs` (new): button *Tap: moves / Tap: reads*. With *reads*, the pointer or a tap shows what the cell is and what its rules read:
  ground, thing, sign, biome, temperature, moisture, sun, fog, slope, height, distance to water, and the `x=…;y=…` of a view centred there. From 20
  to 313 km: biome, temperature, moisture, height. `CellJob` writes those numbers (`facts`, 7 per cell) only while reading is on.
- *Signs* also at 20, 78 and 313 km: the sea, lakes and rivers, and what covers each biome. A square a river crosses carries the wave, however thin;
  the fine streams do not count (with them every square of a rainy land carried one).
- *Signs by default according to the scale*: not done, on purpose.

**Evidence.** Probe: 45 fingerprints of the close pictures identical before and after (3 with signs). Suite 415/415 (21:24, by the bridge).
**Claudio, editor:** battery `far-signs` 5 of 5 and reading by hand, PASS; the river in pieces at 78 km, seen by him, fixed and PASS. **S22** (build
of 22:10): *Run all tests* with `cells:` 0 of 262,144 and the battery 5 of 5, read by adb. Also given by Claudio this day: his judgement of how the
Chilean forms look, «todo OK».
**Not verified:** the cost of reading and of the extra drawing of the rivers; Claudio's verdict on reading by taps on the S22 (he said «listo»);
the source of one «Leak Detected» in the editor's console. The app's version not raised (0.14.5).

## NoiseLab cover, the forms Chile asks for: tussock, cushion, bamboo, tillandsia, nalca and the swamp forest (sample only)
Date: 2026-12-20. No runtime code changed. PL-14. Chosen by Claudio the same day. Research, rules, what was measured and limits:
`research/2026-12-20-chilean-forms.md`; battery in `research/2026-12-20-chilean-forms/`. Explained in https://claude.ai/artifact/VxF3pxMBBpjQVWS1ZLhLUn (source: `research/2026-12-20_formas_chile/`).

**What.**
- Five kinds of thing more in `CoverRule` (10–14 of the 15 a thing's byte can name): tussock (coirón, paja brava), cushion (llareta on sunny rock; the
  cushions of a bofedal and of a bog, which were shrubs), bamboo (quila), tillandsia (in bands, only where there is fog) and nalca (by the water).
  The swamp forest (hualve) is riverside trees on a marsh, in stands. Names, colours and signs in `NoiseLab.Cover.cs`.
- `CoverRule.Kind` is given the fog a slope can get and whether the candidate lies on a band. No new control, no new type of ground: with *Cover* at 0
  the bits of before. Thresholds set on this planet's climate (its high dry land is at 9–11 °C on our scale).
- Editor against S22, looked at (`research/2026-12-20-recording-and-batteries.md` §6): the pixels that differ by much are single cells of another
  type at the edge between two types (8–77 of 262,144); the rest is rounding of one level. Cause not known; `Runtime/` not touched.

**Evidence.** Probe: picture moved, four windows at 1.2 km, 0 types and 0 colours differ; `cells:` check, four windows, plain C# against Burst 0 of
262,144; types in Burst 10–12 ms (9–11 before). Suite 415/415 (12:54, by the bridge). **Claudio, editor:** battery `chile-forms`, 8 of 8 (13:17), its
summaries equal to the probe's; the summary of a play is now taken at its first value (seen in this battery); no «Leak Detected» in the console.
**Second version, the same day** (Claudio: the Carretera Austral is full of nalcas, and large): nalca also as a colony, within 30 m of water and on
all steep ground of a cool rainy climate; more and larger llareta; a darker tussock; a denser swamp forest. Probe: 0 differ as above; suite 415/415
(13:30). **S22** (build of 13:56): *Run all tests* with `cells:` 0 of 262,144 (Burst 24 ms) and the battery of 9 tests, 9 of 9, read by adb.
**Not verified:** Claudio's judgement of how each form looks. Ñadi and pomponal not made. The app's version not raised (0.14.5).

## NoiseLab tools for testing: the legend beside the map, recording a play, batteries from JSON (sample only)
Date: 2026-12-20. No runtime code changed. PL-14. Asked by Claudio the same day. Research, what was built, what was measured and limits:
`research/2026-12-20-recording-and-batteries.md`; first battery and pictures in `research/2026-12-20-recording-and-batteries/`. Explained in https://claude.ai/artifact/97k2bsMJDCYCJQ3aQhMW21 (source: `research/2026-12-20_herramientas_prueba/`).

**What.**
- The legend of the signs never covers the picture: to its left where there is room with the picture at its size, in the panel where there is not.
- A round button beside every play (one switch): the play is kept as one PNG per step with a strip (version, date, slider, value), `list.txt` and
  `info.txt`, in `NoiseLab-outputs/<date>/<version>_<slider>_<time>/`; in the editor ffmpeg joins them into an `.mp4`. `NoiseLab.Record.cs`.
- *Run battery*: tests in JSON (code or keys changed, colour, scale, signs, plays between two values in so many steps), played and recorded one after
  another. `NoiseLab.Battery.cs`. App still 0.14.5.

**Evidence.** Suite 415/415 after each step (the last by the bridge, 2026-12-20 09:53). **Claudio, editor:** legend PASS with a picture («Genial!»); record
PASS (51 pictures, 6.5 s, 125 KB); battery of 7 tests done, its seven recordings read by the agent (first and last frame of each: the expected change).
**S22** (build of 09:50): battery PASS in his words, 7 of 7 read by adb and joined on the PC; median 98–136 ms between steps.
**Not verified / open:** the frames of the editor and of the S22 are not the same bits (a few tens of pixels of 262,144 differ by much; cause not looked at).
The fix of the summary at the first value, not run again. Whether the battery adds to the editor's «Leak Detected».

## NoiseLab cells, the fields Chile asks for: aspect, waterlogging and fog (sample only)
Date: 2026-12-20. No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §5c, D-HZ-35 to D-HZ-38. Research, what was built and what was measured:
`research/2026-12-20-aspect-fog-waterlogging.md`; pictures and scripts in `research/2026-12-20-fields-prototype/`. Explained in https://claude.ai/artifact/7gQ7r13Q4c6b8ohtZ7UJq8 (source: `research/2026-12-20_campos_chile/`).

**What.** Three controls under *Cover*, in *Colour: Ground* closer than 20 km; each at 0 gives the bits of before, 0.5 is the rule as it is.
- ***Aspect*** (`as=`): the noon sun of the equinox on the slope over the same sun on flat ground, (1 + rise to the north × 0.85 tan latitude) / the length of the normal; the tangent once per row,
  in C#. A slope that faces the equator loses moisture and gains temperature; over 0.5 the effect is taken up to five times (a look, not physics). A ninth thing, the **puya**, on sunny slopes.
- ***Waterlogging*** (`wl=`): a thirteenth type of cell, **bog** (cool, wet, flat, badly drained: PeatStash's envelope on our scale, a slope limit and a drainage noise); and the wet meadow of
  high dry land (bofedal), which is marsh, in hollows: ground 0.3 m or more under the mean of four points 76 m away.
- ***Fog*** (`fg=`): a field of the planet (39 km, plain C#, once per climate and sea level): land beside a sea colder than its latitude's, between 4° and 40°, keeps the way to that sea. A
  cell is wet if it lies in the band of the cloud deck (top at 1,100 m at 22° to 450 m at 33°, Garreaud et al. 2008) and faces that sea. `RiverSeaAnomaly` taken out of `RiverClimate`.
- App 0.14.5 (Android code 5). The test map opens at `x=14.621;y=2.879` with the three controls on. Probe: job `fogdump`.

**Evidence.** Suite 415/415 (2026-12-20 06:34, by the bridge, after the code). The three controls at 0: the 70 reference pictures identical. Probe: C# = Burst in 262,144 cells with the three on;
a picture moved east, north and diagonally at 4.9 and 1.2 km in windows of the three fields, 0 types and 0 colours differ. Aspect 0.75 at `x=14.621;y=2.879`: scrub 70 % → scrub 35 %, forest
36 %. Bog 87 % at `x=-12.496;y=-6.168`; marsh 2–4 % in strips at `x=-1.871;y=0.949`. Fog at `x=5.301;y=-3.160`: grass 100 % → forest 38 %.
**Claudio (2026-12-20), editor and S22:** test 2 (puyas) PASS in his words, with a picture; tests 1, 3, 4 and 5 sent as videos without a word against them (`NoiseLab-Aspect-1.2`, `-Puya`,
`-Waterlogging`, `-Waterlogging2`, `-Fog`), read by the agent frame by frame: the expected change is in each. His editor report (code with `cv=0.75;as=0.5;wl=1;fg=1`, `x=5.301;y=-3.16`):
`cells:` 0 of 262,144 differ, moved 0 change, types 11 ms (Burst), 27 ms in all; its `app:` line was not in what he pasted. S22 report read by adb (07:17, `app: NoiseLab 0.14.5`, the test code):
`cells:` 42 ms, types 27 ms (Burst), 0 of 262,144 differ, moved 0 change, 8 of 13 types. So the S22 has run step 4b's code too.

**Not done.** At *Aspect* 0.5 little shows: the land is gentle. Sunny scrub falls to bare soil at once (bands of 0.25 in the table). The bog is a blanket where it is flat and very wet. The fog
makes woods, not low lomas, and comes out in 0.08 % of the land. Missing forms: tillandsia, the cushions of a bofedal, coirón, llareta, quila, nalca; ñadi, hualve and pomponal. The cost of the
planet's fog field was not timed. Nearly every threshold is ours: they are marked one by one in the note.

## NoiseLab cells, step 4b, «que salga Atacama»: the dry land is dry, cactus and palm stands (sample only)
Date: 2026-12-20 (code of the 19th). No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §5c, D-HZ-32 to D-HZ-34. What was found and measured:
`research/2026-12-18-cover-and-objects.md`, last section; prototype in `research/2026-12-18-atacama-prototype/`. Explained in https://claude.ai/artifact/CxwZKLJGP3jPpQsUDBMsoy (source: `research/2026-12-20_atacama/`).

**What.**
- The diagnosis of the 18th was wrong in two points: the cactus did come out (dry coasts without a river), and the sea was not what wetted the land. The window finder lists the windows with
  most river first, and beside a large river the soil is watered (*Fertile*); it now says so in each line.
- `CellJob`: the moisture low land gains from its water (`WetGain`) is 0 where the climate's moisture is under 0.10 and full from 0.25 (`WetFrom`, `WetFull`). A flat dry plain was forest
  because any stream of the gullies wetted all the land under 15 m over it.
- `CoverRule.Kind`, Chile first: cactus from t 0.30–0.40 (was 0.50–0.60), mixed with shrubs; palm from t 0.38–0.46 (was 0.65–0.80), in stands by the stand noise, stronger than before (it
  could not win over the broadleaf at any temperature), and in a hot climate also in the wettest forest. The scale to degrees is ours (t 0.25 = 5 °C, t 0.75 = 23 °C).
- The test map opens at the palm stand, `x=-3.895;y=-0.223`. The app's version does not change (0.14.4).

**Evidence.** Suite 415/415 (2026-12-19 14:39, by the bridge, after the code). Cover 0: the 70 reference pictures identical. Probe, Cover 0.5, two windows: C# = Burst in 262,144 cells, moved a
quarter 0 change (19,320 and 17,588 things). Dry interior `x=0.402;y=-3.324`: forest 100 % → grass 100 %, cactus 78 %, shrub 22 %. Palm 7 % of the things at 1.2 km and 17 % of the large trees
at 4.9 km in `x=-3.895;y=-0.223`. **PASS (Claudio, 2026-12-20), editor only**: his report (04:35, `app: NoiseLab 0.14.4`, Cover 0.47, `x=1.192;y=-2.309`): 0 of 262,144 cells differ, moved 0
change, 17,385 things, types 9 ms (Burst); video `NoiseLab-PaisajesChilenos.mp4`.

**Not done.** The S22 was not tried. A cactus is under a pixel at 1.2 km: a faint dot in colour. The oasis window (`x=1.176;y=-2.309`) was checked in numbers only. Chilean forms that are
missing (tussock, cushion, bamboo, rosette, tillandsia, nalca) and the fields the rule lacks (aspect, fog, waterlogging): next.

## NoiseLab cells, step 4 of the detail one walks on: cover and objects; the legend of the signs; Chile first (sample only)
Date: 2026-12-18 (afternoon). No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §5c, D-HZ-12 and D-HZ-27 to D-HZ-34. Research, prototype and what was measured:
`research/2026-12-18-cover-and-objects.md`, `research/2026-12-18-cover-prototype/`. Explained in https://claude.ai/artifact/GjaiqiTdbzjYs8S8gDEAZo (source: `research/2026-12-18_cubierta/`).

**What.**
- *Cover* (`cv=`, 0–1, only in *Colour: Ground*): things one by one over the twelve types of ground, which do not change. 0 = the bits of before; 0.5 = the densities of the Earth.
  `NoiseLab.CoverJob.cs`: candidates on three grids fixed to the world (19.1, 9.5 and 4.8 m), moved inside their cell by a hash, with a rank and a size; one exists where its rank is under
  the density of the place. `CoverRule.Kind`: eight kinds by suitability with a winner (broadleaf, conifer, palm, riverside tree, shrub, cactus, reeds, boulder). `CellJob.Thing`: every pixel
  asks the four nearest candidates of each level with its own ground and climate; the larger level is drawn over the smaller. At 4.9 km only the large level, a pixel each.
- *Signs*: a square shows the sign of its thing when the thing says what its ground does not. *Legend: on/off* draws the 12 grounds, the stream and the 8 things over the picture.
- App 0.14.4 (Android code 4). The test map opens with `cv=0.5`.
- A page of the eleven controls of rivers and streams: https://claude.ai/artifact/NGkmkXRiJHvKYdfZG9yLVx (source: `research/2026-12-18_parametros_rios/`).
- **Chile first**, a rule in `project_instructions.md`: climate, biomes, plants and landscape look at the Chilean case first. Base: `research/2026-12-18-chile-biomes-and-flora.md`
  (most ranges of rain and temperature by zone come from the model's memory: provisional).
- A finder of test windows for the probe (`research/2026-12-18-window-finder/find.py`): the planet in 32 pictures at 9.8 km a pixel, asked by condition.

**Evidence.** Suite 415/415 (13:02, after the code). Cover 0: the 70 reference pictures identical (`research/2026-12-17-stream-prototype/hb_hashes.txt`). Probe, `cv=0.5`: C# = Burst in
262,144 cells (types, colours and things), moved a quarter 0 change, 14,437 things. **PASS (Claudio, 2026-12-18), editor and S22.** Editor (14:21, `app: NoiseLab 0.14.4`, Cover 1): 0 of
262,144 differ, 18,996 things, types 12 ms (Burst), candidates 0.7 ms. S22 (14:28, read by adb, Cover 0.5): 0 differ, moved 0, 14,437 things as the probe, types 20 ms (Burst), `cells:` 40 ms.

**Not done, measured (step 4b).** No palm and no cactus in any window of the test planet: their thresholds are the Earth's and the planet has no hot desert (0 of 2,007,045 land pixels with
t > 0.75 and m < 0.2; land temperature at most 0.82); and `WetGain` (step 1) wets all land under 15 m over its water, so a dry warm plain is forest (`x=0.145;y=-3.270`, m 0.00: forest 100 %).
Conifers seen in numbers only (`x=-12.410;y=-6.590`). The large trees hardly show at 4.9 km (accepted). Forest 240 things a hectare, 380 wanted. Two runs of the candidates took 31–32 ms, not explained.

## NoiseLab cells, step 3 of the detail one walks on: the small streams; and the app's name and version (sample only)
Date: 2026-12-18 (morning; code of the 17th). No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §5c, D-HZ-23 to D-HZ-26. Research, prototype and pictures:
`research/2026-12-17-small-streams.md`, `research/2026-12-17-stream-prototype/`. Explained in https://claude.ai/artifact/Abh8V96dXBXrs8nX85XFyU (source: `research/2026-12-18_arroyos/`).

**What.**
- In *Colour: Ground*, at 4.9 and 1.2 km, the streams of the gullies are no longer brushes (`FineStreams` returns at once while the cover of *Ground* is drawn): `NoiseLab.Streams.cs`
  makes their lines from the tiles of the gullies and gives them to the bed job of the rivers as chains of a new kind, `RiverBedJob.Stream`: no bars, no levee, never thinner than a pixel.
- The line: one quadratic Bézier per cell of 610 m, from the midpoint with the cell the largest stream comes from, bent at the cell's hashed place, to the midpoint with the next; the
  smaller streams end on the main one; the last stretch ends on the nearest point of a river's line within 1.5 cells. Bends: whole waves of 7.5·w^(9/8) m, as tall as a sinuosity of 1.3
  asks under a slope of 0.5 %, none from 3 %. `GulliesJob` now also gives each cell's own height (`FineTile.level`) for that slope.
- Shown from 1 m³/s at 4.9 km and from 0.1 m³/s at 1.2 km. Width 5·√Q m, depth as the rivers.
- *Signs*: a square of land that water crosses (a quarter of its side or more) keeps its ground and carries the wave in the water's colour; before, a stream showed as squares of water in pieces.
- The host's app is **NoiseLab**, `com.ClaudioBustamante.NoiseLab`, version `0.<PL>.<step>` (0.14.3, Android code 3); it was SnakeCave 1.0.0. The host has no Git: the change is in its
  `ProjectSettings/ProjectSettings.asset`. The report of *Run all tests* has a line `app:`. The test map (`NoiseLab.TestMap.cs`) is a window with three streams that meet.

**Evidence.** Suite 415/415 (2026-12-17 20:04, and 2026-12-18 10:26 after the signs). 70 reference pictures: 68 identical; the 2 of *Ground* of the one window with a stream change; every one
of *Rivers* identical (`research/2026-12-17-stream-prototype/hb_hashes.txt`). `cells:` in three maps (probe): C# = Burst in 262,144 cells, moved a quarter 0 change. D-HZ-16 in the
window of the streams: 97.4 % of 16,384 points (97 % asked: at the limit; a stream of 5 m is a whole pixel of 9.5 m at 4.9 km).
**PASS (Claudio, 2026-12-18), editor and S22.** Editor (10:41, `app: NoiseLab 0.14.3`): `cells:` 25–28 ms, the inside of the rivers 3–4 ms, 17 stretches of stream in 1,092 points 0.5 ms,
0 of 262,144 cells differ, moved 0. S22 (10:52, Burst, read by adb, `app: NoiseLab 0.14.3`, the test map's code): `cells:` 35 ms, the inside of the rivers 5 ms (1,523 pieces), 0 of
262,144 differ, moved 0. The streams' own time was not measured apart on the S22.
**Not done.** At 4.9 km the bends are 1–2 pixels tall, a saw. A stream that ends in the sea or a lake may stop short of the shore. The planet's rivers under the threshold of the stretches
and the wide water of the mouths are still brushes. The tributary in dashes with *Meanders* at 0: not looked at. The slope limits and the sinuosity are ours. The old app (SnakeCave) is
still installed on the S22. Asked by Claudio for next: a legend of the signs, and a page on the parameters that touch rivers and streams.

## NoiseLab cells, step 2 of the detail one walks on: the inside of the river (sample only)
Date: 2026-12-17 (evening). No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §5c. Research, prototype and pictures of the result:
`research/2026-12-17-detail-at-walking-scale.md` (sections «Step 2»), `research/2026-12-17-river-prototype/`. Explained in https://claude.ai/artifact/XXWuhgPay5FpUT6NPoNpWY
(source: `research/2026-12-17_rio/`).

**What.**
- In *Colour: Ground*, at 4.9 and 1.2 km, the rivers of the planet and the arms of the deltas are no longer painted with the brushes: the cells make them from the inside
  (`NoiseLab.RiverBed.cs`, `NoiseLab.RiverBedJob.cs`). Per pixel: the nearest point of the centre line, the side, the width and the depth. Only the type and the colour change; no height does.
- The line: a Catmull-Rom curve through the points of the stretch, cut in straight pieces (as many as keep the error under a quarter of a pixel, 16 at most). With *Meanders* at 0, the
  line of the planet grid, and for an arm its Bézier curve.
- Width 5·√Q m, mean depth 0.27·Q^(3/8) m (three square roots, so that Burst and C# give the same bits; the source gives Q^0.39). Deeper at the outside of a bend, by the curvature the
  river felt 1.5 widths upstream; riffles every 6 widths, counted along the course; alternate bars in the straight parts. Water stands 0.35 of the depth under the banks: the bed over it is
  a bar, of the type *sand* that existed.
- On the plain: a levee beside the bank (taller outside the bend), the old courses as wet ground (marsh) and the cut bends as ponds while they are young.
- All the water is painted by its depth (sea, lakes and rivers), from 6CAED2 to 1E467C. In the mouths, the wide water is a shoal of 1 m at most with the channel of the river through it.
- Cost kept down by a grid of squares of 16 pixels that lists the pieces near each one (`BedBinJob`), boxes per 64 points of a course, and skipping the pixels under the sea.
- `Reach` keeps the line of its bed; `DrawMeanders`, `DrawChannels` and `DrawRivers` leave to the cells what the cells make (`coverLeavesBeds`), only while the cover of *Ground* is drawn.

**Evidence.** Suite 415/415 (15:23Z). 70 reference pictures: the 58 that have no river in *Ground* identical (34 views, 12 of *Rivers*, 12 of *Ground* without water); the 12 of
*Ground* with water change, as they must. `cells:` in three cases (meanders inland, a mouth, *Meanders* at 0): C# = Burst in 262,144 cells, moved a quarter 0 change. D-HZ-16, measured
in the code for the first time: the same type at 4.9 and 1.2 km in 99.4–100 % of 16,384 points in six windows (97 % asked).
**PASS (Claudio, 2026-12-17), editor and S22.** Editor (18:22): `cells:` 31–33 ms, of them the inside of the rivers 6–7 ms (1,830 pieces of curve), 0 of 262,144 cells differ, moved 0.
S22 (18:28, Burst, read by adb): `cells:` 48 ms, the inside of the rivers 15 ms (1,104 pieces), 0 of 262,144 differ, moved 0 (29 ms before this step, in another window).
PC, the probe: 2–7 ms per picture once the stretches are known, about 1.5 ms once per new stretch.
**Not done.** Streams under the rivers' threshold and the water of the mouths have no inside (step 3). With *Meanders* at 0 a tributary is drawn in dashes, in *Rivers* too: older
than this step, cause not looked for. The riffles start again at each stretch. The bars are thin (1–2 pixels at 4.9 km). The marsh thresholds of step 1 and the width of the levee's
tint are not set by eye. The estimate before building was 1–3 ms on the PC; it is 2–7.

## NoiseLab cells, step 1 of the detail one walks on: what each cell is, signs, and faster brushes (sample only)
Date: 2026-12-17. No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §5c. Research and prototype: `research/2026-12-17-detail-at-walking-scale.md`,
`research/2026-12-17-cell-prototype/`. Explained in https://claude.ai/artifact/CpdZAF9cj55RNBe2FsUvTB (source: `research/2026-12-17_celdas/`).

**What.**
- *Colour: Ground* in the pictures of 4.9 and 1.2 km (`NoiseLab.Cells.cs`, `NoiseLab.CellsJob.cs`): each pixel is one of twelve types (deep and shallow water, sand, gravel, mud, marsh,
  bare soil, grass, scrub, forest, rock, snow). Farther than that, *Ground* paints as *Rivers*. No slider: the colour is the switch, and no other colour changes.
- Three fields per cell: the slope over the smooth ground of 38 m; the distance to the water drawn, exact, up to 76 m (`DistanceJob`, Felzenszwalb and Huttenlocher, on the picture and a
  margin that wide); and the height over the water it drains to, from `FineTile.drain`, which the job of the gullies now keeps (each cell follows its way down to the first stream of 1 m³/s).
- The biome per cell: the package's Whittaker table with the temperature and moisture of the 39 km grid moved by a noise fixed to the world (610, 153 and 76 m) and by how low the land
  lies over its water. What grows takes the tint of its biome. One unit of height is 8,800 m (a convention: the tallest land, 1.01, is an Everest).
- *Signs: off / small / large*: the cells as signs of 8 × 8 bits kept in the code, a light sign on a dark square, 64 or 32 squares across. No shading; the texture is not smoothed.
- *View x* and *View y* beside the pictures closer than the view: the x and y of a code, to five decimals (12 m), applied on release.
- Faster, with the same bits: `Curve` visits only the edge that advances; `Trace` reads on each row only the part of the stretch near it, passes over points off the picture before
  asking anything of them (new parameter `widest`) and can go backwards; the old courses are painted from the newest; in *Ground* the biomes are not painted, only their climate.
  `FineStreams` takes a picture that is not a whole number of cells of the gullies across.

**Evidence.** Suite 415/415 (13:06). 34 reference pictures of the views of before, 12 of *Rivers* and 12 of *Ground* at 4.9 and 1.2 km: identical before and after the faster brushes.
Line `cells:` of *Run all tests*: C# = Burst in 262,144 cells and colours, moved a quarter 0 change. Probe: three moves in three windows and two scales, 0 types and 0 colours differ.
**PASS (Claudio, 2026-12-17), editor and S22 (13:18, Burst):** S22: `cells:` 29 ms (ground and water around 15, distances 5, types 9; 48 ms before the margin of 76 m).
PC, medians, noisy from run to run: a *Ground* picture inland 61–72 ms (85–135 before); old courses of the meanders 26–40 ms (66–107); rivers drawn 4–9 (9–19); mouths widened 10–17 (21–33).
**Not done.** The 20 km picture has no cells, so the same place seen from 20 and 4.9 km was only compared in the prototype (87–99.6 %). Thresholds are those of the prototype, not set by
eye. The lakes of the margin are read without the correction of the inland seas. Painting the biomes still takes 23–25 ms (cause not found) and the mud of the mouths 20–40 ms.

## NoiseLab HZc: whole-unit coordinates and the pictures of 4.9 and 1.2 km (sample only)
Date: 2026-12-17. No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §5c. Research: `research/2026-12-16-closer-than-20-km.md`.

**What.** The first step of the zoom towards a view to walk in.
- Positions: a unit is 2⁻²¹ of a view (0.596 m). The place of a view is the `float` offset of before plus a whole remainder (`xf=dx,dy` in the code). Old codes carry no
  remainder and give the same bits. Arrow keys and taps move whole units in the near pictures.
- `NoiseLab.Ground.cs`, `NoiseLab.GroundJob.cs`: the whole chain of heights of the 20 km picture, moved to `NearHeights`, is computed on cells of 38 m in tiles of 256 + 16
  fixed to the world (16 kept); the close pictures read them with a cubic B-spline at whole half-units. The side of each pixel (land or water) is read apart, so the coast is no staircase.
- *Ground* (`gd=`, applied on release): gradient noise on the whole lattice of the world, waves from 1.2 km down to 8 pixels, taller on slopes, none under water; and the banks of
  the rivers, in the shading only. 0 = the smooth ground.
- Two more scales in *Map > View*: 4.9 km (pixels of 9.5 m) and 1.2 km (2.4 m). The same slope gives the same shade in both. The scale bar reads metres under 1 km.
- Not open: 305 m. There a pixel is one unit and its middle does not fit a `float`; rivers, meanders, mouths and climate must read whole units first.

**Evidence.** 31 reference pictures of the views of before (6 windows × view, 313, 78 and 20 km, and one Relief): identical before and after, also after the last two fixes
(scale bar, flat water at the mouths). *Run all tests*, line `ground:`: C# = Burst in 262,144 points, moved a quarter with tiles made again 0 change, no step at the edge of a tile.
Moving 128 pixels: 0 pixels differ, at 4.9 and at 1.2 km. A code written and read back: 0 pixels differ.
**PASS (Claudio, 2026-12-17), editor (08:22) and S22 (08:29, Burst):** S22: a tile 19–23 ms, reading the picture 12–14 ms, all tests 21.2 s. PC: a tile 15–30 ms, reading 10 ms;
a step with the arrows at 1.2 km beside a wide river 140–200 ms (not broken down). The two last fixes were made after his PASS and were checked with the probe only.
**Research for what follows (nothing built):** `research/2026-12-17-detail-at-walking-scale.md`, how ten games, three industry talks and the landscape sciences make the detail
one walks on, with a proposal in six steps; explained in https://claude.ai/artifact/VC1DozRgd2jmw2ioWZyDax.

## NoiseLab H5b, H3 and H5d: sand, meanders and river mouths in the near pictures (sample only)
Date: 2026-12-16. No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §7b (H5b), §6 (H3) and §7c (H5d). Commits `8090d76`, `42ae1c8`, `3f0ecf8`.

**What.** Three sliders that only the pictures closer than the view read, all 0 = the same bits; a third near picture, of 20 km; and numbers that can be typed.
- *Sand* (`sd=`), `NoiseLab.Sand*.cs`: the sand that the waves take from the deltas (`waveSwept`) is laid along the edge of the sea where a disk of 78 km fits: beaches, bars
  and lagoons. One solution per river, cells of 1.2 km fixed to the world; sand grows only from land.
- *Meanders* (`me=`), `NoiseLab.Meanders*.cs`: the model of meanderpy on each stretch of river and each arm of a delta. The value is how much longer the river gets
  (about 1 + 2 × the value), not a time. Cutoffs leave oxbows. Streams of *Gullies* are always curved.
- *Mouths* (`mo=`, 0.5 = the Earth), `NoiseLab.Mouths*.cs`: the mouth widens, muddy water goes out round the capes and is carried by the waves, and a bank stays under the
  water. One pass per mouth (first time the water can reach each cell), on its own grid of 128 × 128.
- The number beside a slider can be written (`ValueField`, `NoiseLab.Play.cs`). On the phone, with keys of its own over the foot of the panel (`NoiseLab.Keypad.cs`):
  Android's keyboard covered half of the screen. Rows of buttons that did not fit on the phone now do.
- Asked by Claudio: a research phase before each new technique is now a rule (`project_instructions.md`).

**Evidence.** Suite 415/415 (2026-12-16 22:30, open editor, all the code). With the sliders at 0, 260 reference pictures identical before and after H5d; before and after H3, 257 of 260, and the
other three change on purpose (curved streams). Ten seeds on the PC: C# = Burst in the three. Moving the map, or any slider, gives 0 pixels different from a fresh start (H5d).
**PASS (Claudio, 2026-12-16), editor (22:11) and S22 (17:43 and 22:21):** 0 differ in sand, meanders and mouths; S22: sand 36 ms, a stretch of meanders 45 ms, a mouth 3 ms at most with
Burst; all tests 25.9 s. The keys of the phone: PASS by Claudio after the report; on the PC, every key checked with synthetic taps at the size of the S22.
**Measured on the PC, a step of the map without and with *Mouths*:** 79 → 96 ms at 20 km, 108 → 139 at 78 km, 170 → 174 at 313 km.
**Known limits:** no tides, no dunes, no spits born on a straight coast; the bank is a shape, not counted sand; two rivers do not see each other; a new course does not erase the
oxbows it crosses; each new river or mouth reads its ground in the main thread. Some numbers of the mouths come from search summaries (marked in the note).
Explained in two pages: https://claude.ai/artifact/9EknEgsUR3TZKqBEDqbvx4 (source `research/2026-12-16_arena_olas.html`) and https://claude.ai/artifact/8VgFciKSeFws9zwtGMDvf2 (source `research/2026-12-16_meandros_bocas.html`).

## NoiseLab H4b: the arms of the deltas in the near pictures (sample only)
Date: 2026-12-16. No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §7.

**What.** `NoiseLab.Channels.cs` and `NoiseLab.ChannelsJob.cs`, slider *Channels* (`ch=`, 0 to 1, 0 = the same bits). In the 313 and 78 km pictures the rivers of each
delta of H4a open into arms and the coast grows a lobe before each one. The view, the far pictures and the planet grid do not see it; *Gullies* reads the
new coast and takes the arms as rivers. One net per delta, cells of 4.9 km fixed to the world, one Burst job each, kept.
- Water level by Laplace's equation between rivers and sea (Ke et al. 2019); each cell shares its water among its lower neighbours by slope × depth, and the bed
  deepens where much passes; 40 rounds, no randomness. The crests of that traffic, from each mouth up, are the arms. One offset per delta keeps its area.
- *Waves* decide the shape too: full branching while they move under 10 % of the sediment (Broaddus et al. 2022), the least from 50 % (our choice).
- **Changes D-H4-1** (Claudio, 2026-12-15): direct sharing of the water in place of a minimal DeltaRCM, after the research he asked for
  (`research/2026-12-15-delta-simulation-state-of-the-art.md`, prototypes beside it).

**Evidence.** Suite 415/415 (2026-12-16, open editor). 207 reference pictures with *Channels* 0 identical; view, ×4, ×16 and ×32 with it at 1 identical. 10 seeds on the PC: C# = Burst, water
lost ~1e-16, coast moved 18.3 km at most (20 agreed), area 0.27 % at worst (2 % agreed), splits of 55–75° on average (real deltas 70–74°).
**PASS (Claudio, 2026-12-16), editor (09:36, `wv=3`) and S22 (09:52, `wv=1`):** 0 heights, points and stretches differ; 125 deltas, 493 mouths, 67°, coast 16.3 km; S22: the slowest
delta 66 ms with Burst and 139 without, all of them 859 ms, all tests 12.5 s.
**Measured on closing:** mouths on the planet at *Channels* 0.02 / 0.5 / 1: 417 / 444 / 490; at *Waves* 0 / 1 / 3: 559 / 490 / 269. So the slider mostly lengthens the lobes.
The S22 and the PC both report 323007 points at the *planet seam* (max 3.1E-05) at `x=-10.922`, with any *Channels*, and 0 at other x: probably `x + 32` rounding in
`float` (not checked further).
**Known limits:** no sediment is moved; the arms do not meander (H3); some lobe ends in a straight stretch of ~16 km; ~1 s per step of the slider on the PC, most of it
*Gullies* tiles made again; a delta without a way to the sea keeps the planet's line (1 of 129 in one seed). At 78 km the ground looks flat: HZc proposed (§5c).
Explained in one page: https://claude.ai/artifact/78SdHHviF3zq2AVWssZwS5 (source `research/2026-12-16_brazos_delta.html`).

## NoiseLab H4a and H5a: deltas and waves on the planet grid (sample only)
Date: 2026-12-15. No runtime code changed. PL-14. Design: `Hydrology_Module_Design.md` §7 (H4a) and §7b (H5a).

**What.** Two sliders in Map > Time and in the big pictures, both 0 = the same bits as before.
- *Deltas* (`dl=`, 0 to 1), `NoiseLab.Deltas.cs`: after the carving, with the sea where it is now, each mouth of at least 500 m³/s fills the sea
  outward with `1 % · Deltas²` of the sediment that reaches it (the rest goes to the open sea): a plain just over the water and a front, the shallows first.
  Ocean, climate, rivers, fertile soil and *Gullies* read the new coast. Decisions of Claudio (2026-12-14): H4a before H4b; the coast may advance;
  only rivers from 500 m³/s; a minimal DeltaRCM in H4b.
- *Waves* (`wv=`, 0 to 3, 1 = the Earth), `NoiseLab.Waves.cs`, and the layer and picture colour *Waves*: wave energy in 16 directions on the planet
  grid, fed by the wind of each latitude, fading as swell, stopped by land (one Burst pass per direction, all at once). Each delta keeps `R / (1 + R)`,
  `R = river sediment / what the waves carry along that coast` (Nienhuis; constant from the authors' `get_Qwave.m`). The rest is `waveSwept`, the sand of H5b.
  Asked by Claudio before H4b.
- **Fix found by the S22 test:** a land cell exactly at the sea level had no lower neighbour on the coast, no direction, and its water was counted twice
  (0.9 % "water lost" on the S22 at `dl=0.36;wv=1.38`). `LandHeight` sets it `RiverEpsilon` over the sea, in the rivers and in the check against the
  package; *Run all tests* now reports those cells and any land without a way out.

**Evidence.** Suite 415/415 (2026-12-15 11:07, open editor). 207 reference pictures identical byte for byte after the fix; with both sliders at 0 the
same as before. C# = Burst for deltas (0 of 524288) and waves (0 cells, 0 rivers); planet turned a quarter, 0. Forced on the PC, a coast cell at the
sea level lost 3.4 % of the water before the fix and none after. PC: waves ~13 ms, delta fill ~22 ms; moving a slider ~0.25 s (ocean and climate redone).
**PASS (Claudio, 2026-12-15), editor and S22** (reports of 10:10, 11:15 and 11:18): every Burst check 0 differ; S22 at `dl=0.36;wv=1.38`: 1 cell
set over the sea, water lost 2.6E-08, 0 without a way out; waves 27 ms, fill 5–28 ms, all tests 9.5 s.
**Unverified:** the 19 Gt a year of the Earth's rivers (from memory); winds of 9 and 12 m/s, 600 and 6000 km, period `6·√H` (chosen).
**Known limits:** soft rays behind islands (16 directions); no tides; the swept sand is lost until H5b.
Explained in one page: https://claude.ai/artifact/Kiwi3m2Yc2dEbeusth2RMe (source `research/2026-12-15_deltas_oleaje.html`).

## NoiseLab HZb, gullies: fine erosion in the near pictures (sample only)
Date: 2026-12-14. `2319277`. No runtime code changed. PL-14.

**What.** `NoiseLab.Gullies.cs` and `NoiseLab.GulliesJob.cs`, slider *Gullies* (`gu=`, 0 to 1, 0 = the same bits). In the 313 km picture, a fine relief
(waves of 15 to 2 km) and 8 steps of erosion on cells of 0.61 km give side valleys and gullies that end in the rivers of the planet grid. The
78 km picture reads the same detail. Decisions D-HZ-3 to D-HZ-7 accepted by Claudio. Nothing else in the app reads it.
- Tiles of 256 cells (156 km) fixed to the world, margin 64, kept (48 at most). One Burst job per tile, all at once.
- Given, never carved: sea, lakes and rivers from 100 m³/s (course of `DrawRivers`, height of the grid).
- After each step the land gets back what it lacks on average (some 15 km), and at the end what the mean of 7 × 7 cells has over 0.012.
- The fill and the directions run every two steps.

**Tolerance** (agreed before: mean of a view cell 0.005, max 0.03). The first version passed Claudio's look in the editor and the S22, but his PC report
gave max 0.0364 at 0.53: on the planet grid some rivers run 0.18 under what the maps show, and the bed was cut there as a one-cell slit, which
also bristled with short gullies. Now a bed goes at most 0.04 × *Gullies* under the smooth relief, and `Hold` bounds the local mean. Measured at
*Gullies* 1 in the steepest windows of the planet, those with the deepest rivers and six at random: 21 windows, worst mean 0.00494, worst max 0.0231.

**Also, asked by Claudio:** the arrow keys move the view and the pictures an eighth of the screen (`MoveByKey`); the test of each batch says which colour
the pictures open with (`TestColour`).

**Evidence.** Suite 415/415 (2026-12-14 17:21, open editor). 175 pictures with *Gullies* 0 identical to those before; view, ×4, ×16 and ×32 identical with
it on. C# = Burst; moved a quarter, 0 points; land to water, 0. PC: 9 tiles in ~490 ms, 280 carving; again from the tiles, 72 ms. S22 (report of
16:24, first version): one tile 117 ms with Burst and 226 without; 9 tiles in 665 ms, 312 carving.
**PASS (Claudio, 2026-12-14), last version, editor and S22** (reports of 17:47 and 17:50): C# = Burst, 0 points moved, 0 from land to water; mean 0.0014
and 0.00146, max 0.0112 and 0.0118 at *Gullies* 0.7. S22: one tile 112 ms with Burst, 211 without; 9 tiles in 749 ms, 419 carving.
**Known limits:** a tile is one thread, and its time goes in the heap of the fill; about 190 ms of the PC's 490 are reading the tiles' input one by one
on the main thread, with the planet grid copied each time. The slopes of the steepest land are straighter than in the first version.
Explained in one page: https://claude.ai/artifact/1Mjw9dXXWgsAMVRQcrhQ44 (source `research/2026-12-14_gullies.html`).

## NoiseLab H2c-b, HZa, Burst pass and play button (sample only)
Date: 2026-12-14. `3fa4499`, `13fbfb2`, `1cb47fd`. No runtime code changed. PL-14.

**H2c-b, the sea comes up** (`NoiseLab.Rise.cs`, *Sea rise*, `sr=`, 0 to 0.15). Two levels: `carveLevel` (erosion, band cuts, height
range, plates) and `threshold` (where the water is; everything else). Base and erosion run inside a `CarveScope`. The sea moves once,
after the carving (D-H2-11, 12, 15, 16, 17). Only up: the sea going down is left for later.

**HZa, the same world from closer** (`NoiseLab.Zoom.cs`): 313 and 78 km, two more scales of the big pictures. Heights, rock left,
sediment, sea level, lakes and climate are read from the planet grid; nothing is decided again in the window. No new detail (that is HZb).
The sea of *Biomes* and *Rivers* is painted with the map's blues there, not with its temperature anomaly: nearly all of it is at its
latitude's temperature at that size, and it came out white (seen by Claudio).

**Burst pass** (`NoiseLab.Jobs.cs`). The loops still in C# are jobs; wind and ocean are one job per solution, 4 cells at a time, instead of one
schedule per pass; `DisableSafetyChecks` in the sample's jobs. The editor's C# (Mono) keeps `float` sums in double between one store and
the next, and Burst and IL2CPP do not: new formulas are written in double and rounded when stored. Inventory, times and what is left:
`research/2026-12-14_burst_noiselab.md`.

**Play button** (`NoiseLab.Play.cs`) on the sliders drawn by `Slider()`: minimum to maximum in ~50 steps, each waiting for the last one to
be drawn; stays at the maximum. The value changes in the `Layout` event, or IMGUI loses count of the controls.

**Evidence.** Suite 415/415 (2026-12-14 14:00, open editor). 175 pictures against the code before the Burst pass: 128 identical, 47 with at most 13
pixels changed, by 1 of 255 but for one arrow tip. *Sea rise* 0 = the same bits (checked before `3fa4499`). **PASS (Claudio, 2026-12-14):** editor and S22.
S22 report of 14:15, with *Build And Run*: rivers, lakes, erosion, soil, wind and ocean at 0 between C# and Burst; climate at most 2.4E-07, 0 biomes
changed; zoom 0 of 4,096 points change between land and sea. Ocean 42 ms (210 the day before), planet climate 148 (323), erosion 960 (1,004),
*Run all tests* 7.9 s; the 313 km picture in 30 ms (Claudio's screenshot).
**Trap:** *Patch And Run* leaves `lib_burst_generated.so` out of the APK. The report of 13:50 ran without Burst, and its 0 differences compared C# with C#.
Check that a phone report says "(Burst)" before using it.
**Known limits:** the near pictures are smooth; erosion is still one thread; *Frequency* and six hand-made sliders have no play button.

## NoiseLab — relief layers in the view, test map at startup, Age on its own tab (sample only)
Date: 2026-12-13. `7c13a3b`. No runtime code changed. Asked by Claudio while testing H2c-a.

- **Layers *Relief*, *Worn* and *Sediment*** for the panels (codes `relief`, `worn`, `sediment` in `v=`): until now only the ×4, ×16
  and ×32 pictures had them. *Map > View > Colour* now also changes the selected panel, where the view has that layer.
- **The app opens with the test of the batch** (`NoiseLab.TestMap.cs`: `TestName`, `TestCode`), not with the scene's values. A map set as
  default on a device wins until a build brings another test; then it moves to *Saved maps*. Button *Test map* in *Code*.
  Rule: every batch updates `TestCode`, with all the modules of the engine on.
- ***Age* moves from *Climate > Rivers* to *Map > Time***: it is the time of the whole map. The code (`er=`) does not change.
- Fixed: a view with only *Basins* did not ask for the rivers.

**Evidence.** 33 picture hashes as before; suite 415/415 (open editor); start-up with no default, an old one, one of this test and an
unreadable one checked headless. PASS (Claudio, 2026-12-13).

## NoiseLab H2c-a — inland seas are lakes (sample only)
Date: 2026-12-13. `3fd92e6`, and `295e121` for the outlet. No runtime code changed. PL-14.

**What.** New file `NoiseLab.Seas.cs`, toggle *Inland seas* (fifth value of `rv=`, 0 = off). On the planet grid, water under the
sea level that does not reach the ocean is ground for the rivers and lakes: the H1b balance decides whether it overflows, shrinks
(also under the sea level) or dries out. Ocean = the largest body, any of 1 % of the planet or more, and those that touch a pole.
Its rain is the mean of its shore. `NoWater` (−100) replaces −1 as "no level", since a bed can now be under 0.

**How it reaches the maps.** The climate still sees water there. Right after it, those points are raised to just above the sea
level (`RaiseInland`), so the dozens of readers of `threshold` take them for land; their real depth is kept apart (`viewBed`, `bigBed`).
Raised before the climate, the interior would dry and its rivers with it.

**Finding.** The plan expected a salt lake, as the Caspian. At the default *Evaporation* (0.5) the large ones take in more
than they lose and overflow. Test sea (442,000 km² under the sea level, *Age* 0.98): 0.5 → 468,000 km², fresh, +0.041;
0.75 → 407,000, salt, −0.009; 1 → 101,000, −0.095.

**The outlet is cut (D-H2-14, reopened the same day).** In `ErosionJob` the bed of an inland sea that overflows is `Basin`: fixed at the
sea level, crossed by the water as a lake; it gives its spare (shore rain − evaporation) to its outlet, which is cut from the coast
inland. The sediment that reaches it counts as lost to the sea. Which seas overflow is decided once, with the unworn relief
(`InlandOverflow`). Those that do not are still an end for the rivers. Same sea, *Evaporation* 0.5, by *Age*: 0.12 → 1.46 million km²,
+0.164; 0.5 → 0.99 million, +0.119; 0.98 → 468,000, +0.041 (uncut: 1.4 million, +0.037). The size falls; the level does not go down to
the sea as expected, because at *Sediment* 1 the rivers fill the new valley (*Sediment* 0: +0.022). 0.75 and 1 do not change.

**Decisions (Claudio).** D-H2-10 (inland seas alone first), D-H2-13 (rain of the shore), D-H2-14 (first left as it was; then cut), D-H2-11 and D-H2-12 (for H2c-b: the sea moves once, at the end; cuts measured with the original level).

**Evidence.** Toggle off: 33 picture hashes and 24 codes as before. On, three seeds, headless: managed = Burst, 0 of 524,288 cells;
same cells as the package with uniform rain; moved view 0 change; water lost under 1e-8. Suite 415/415 (open editor).
**PASS (Claudio, 2026-12-13):** editor (look, no currents, off = as before) and S22. S22 report with the toggle on, read over adb:
all the checks of rivers, lakes, erosion and soil at 0; lakes 6 ms, erosion 878 ms, *Run all tests* 5.6 s. The PC report he pasted had the toggle off.
With the outlet cut: the 33 hashes again, 0 of 9,437,184 erosion values between managed and Burst, suite 415/415, PASS in the editor and
the S22 (all 0; erosion 1,004 ms, *Run all tests* 6.0 s).
**Known limits:** a dry bed has no relief; seas at a pole stay ocean; a puddle smaller than a 39 km cell may still be sea;
the set of seas that overflow does not change during the run; a 39 km cell cannot show a narrow gorge, and at *Age* 1 the outlet is a broad plain.

## NoiseLab H2m — the land the river leaves (sample only)
Date: 2026-12-13. No runtime code changed. PL-14. Includes H2g (watered banks) and H2h (soft sediment).

**What.** New file `NoiseLab.Soil.cs`:
- Picture *Sediment*: how thick the sediment is, also at the bottom of a canyon.
- *Fertile* (fourth value of `rv=`, 0 = off): soil water near rivers (by flow), in open lakes and over thick sediment, added
  to the moisture the biomes read. After the climate: the rain of the rivers and of the erosion never reads it, or more river
  would give more rain. Closed lakes, their salt and the cold row of the biome table get nothing.
- *Soft soil* (seventh value of `er=`, 0 = off), in `ErosionJob.Cut`: sediment is cut up to 8 times faster than the rock under it.

**Decisions (Claudio).** D-H2-8: before H2c. D-H2-9: fertility is moisture for now; telling fertile from rainy land apart, in a
field of its own, waits until it is needed (the engine, crops).

**Evidence.** Dials at 0: 39 picture hashes and their codes as before. Three seeds, headless: managed = Burst, 0 of 9,437,184;
worn = settled + sea to ~1e-8. Suite 415/415. At *Fertile* 1 the biome changes in 12.9 % of the land of the test view.
**PASS (Claudio, 2026-12-13):** the look, in the editor; the S22 report (read over adb) shows Burst = C#, 0 differences, and
erosion in **892 ms** (managed 1,691), the time H2b left unmeasured; *Run all tests* 5.7 s.
**Known limits:** the green banks are one or two 39 km cells wide, more than real ones. Lakes hardly survive a long *Age*:
233 at 0, 43 at 0.1, 1 at 1 (measured; see H2l in `Hydrology_Module_Design.md` §5b).

## NoiseLab H2b — sediment (sample only)
Date: 2026-12-12 (code), 2026-12-13 (PASS). No runtime code changed. PL-14.

**What.** `NoiseLab.Erosion.cs`, slider *Sediment* (sixth value of `er=`; a five-value code reads 0). The run now keeps
the rock and the sediment on it. Each step, what was worn travels down the water: in a lake it fills cell after
cell up to the water, from where the river enters; on land a part settles, more the flatter the river runs;
the rest reaches the sea. Then it slides to lower land (three passes) and the fine noise is buried where it is thick.

**Why not Yuan et al. 2019 as written.** Their settling depends only on the water (`G · sediment / water`). Tried first:
with 39 km cells and 16 steps it stayed at the springs and only stopped the valleys from being cut. The slope decides
here, with the fourth power of the slider, because a great river carries so much that 3 % already fills its canyon.

**Evidence (headless, PC).** *Age* 0: 14 pictures as before; *Sediment* 0: the two H2a pictures compared hash the same. Three seeds:
managed = Burst and twice, 0 of 9,437,184; worn = settled + sea to ~1e-7; rock never rises; the coast does not move;
moved view 0 change. ~2.5 s a run. Suite 415/415.
**PASS (Claudio, 2026-12-13):** editor and S22. *Run all tests* at *Age* 0.98, *Sediment* 1: Burst = C#, 0 of 9,437,184;
worn = settled + sea to 1.8e-8; 0 pixels cross the coast. **Not recorded:** how long a run takes on the S22.
**Known limits:** 1–4 % of what is worn stays on land; the sea swallows the rest (deltas: H4).
*Worn* compares with the original height, so sediment at the bottom of a canyon does not show green (H2m). Next steps: `Hydrology_Module_Design.md` §5b.

## NoiseLab H2a — erosion with age (sample only)
Date: 2026-12-12. No runtime code changed. PL-14.

**What.** New file `Samples/0.1.0-preview/NoiseLab/NoiseLab.Erosion.cs`:
- `ErosionJob` (Burst, one thread, planet grid 1024×512): 16 steps of fill → receivers → water → cut. The cut
  is the stream power law with `n = 1`, implicit from the coast upward: `h = (h + F·h_down) / (1 + F)`.
  Nothing is cut under a lake; its way out is, so lakes drain. Ridges crumble a little each step.
- *Age* (0 = off) picks a moment of one run (9 kept, interpolated). *Wander*: the receiver is the steepest
  neighbour after each slope is cut by a fixed random part. *Canyons*: exponent of the water, 0.125–1.
  *Rock*: hard and soft regions. *Layers*: hard and soft beds by height. Code `er=age,wander,canyons,rock,layers`.
- Big pictures *Relief* and *Worn*; *Shade* now also shades the big *Biomes* and *Rivers*.

**Why a share and not a difference.** The maps get the share (0–1) of its height above the sea that each
coarse cell keeps, read with a cubic B-spline. A difference, interpolated, could push a low fine cell under
the sea and move the coast, and with it the ocean and the sea level the erosion started from. A share cannot.
It enters after the sea level is fixed (`ErodeView`), not in `CombineHeight`, and the cuts of the bands are
measured on the uneroded relief (D-H2-7): measured again, worn mountains would still be the top 8 %.

**Order with the climate.** The rain of the uneroded relief erodes; the climate, biomes, rivers and lakes shown are
computed once more on the worn one. No loop.

**Evidence.** *Age* 0: 14 pictures hash as before. Three seeds: managed = Burst and Burst twice, 0 of 4,718,592
values; no cell rises or crosses the coast; mean height always falls; water lost ~1e-8; view moved a quarter,
0 change. PC: 1.4–1.8 s a run. Suite 415/415. PASS in the editor and on the S22 (Claudio); no S22 times taken.
**Known limits:** the strength is chosen by eye; closed lakes wear as if they overflowed; what is worn vanishes
(sediment: H2b); valleys are never narrower than a 39 km cell. Sources: `research/2026-12-12-erosion-state-of-the-art.md`.

## NoiseLab H1b — lakes, salt flats and basins; the big pictures' controls (sample only)
Date: 2026-12-12. No runtime code changed. PL-14; closes H1.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.Rivers.cs`:
- `RiverLakesJob` (Burst, one thread, after `RiverFlowJob`). A lake is a connected piece of the cells
  the fill raised, at least *Lake depth* deep (0.03 height units). Each of its cells takes
  `2 · Evaporation · temperature − rain`. If the inflow is more than the full lake takes, it
  overflows (open); if not, its lowest cells go under water one by one until they take all of it
  (closed): nothing leaves, and its bed is turned to drain to its bottom (`dir` = `Sink`).
- Salt: where a closed lake would reach with three times its inflow (assumption).
- Frozen land (D-H1-3): runoff × `saturate(temperature / 0.25)`.
- The level comes from the coarse grid, the shore from the view's own height. ×16 and ×32 draw only
  the large lakes, with their coarse shape.
- *Basins* layer and big-picture colour: greens and blues reach the sea, oranges and pinks end in a
  closed lake. Code: `rv=<m³/s>,<evaporation>,<lake depth>`.
- **Controls (asked by Claudio):** ×4, ×16 and ×32 moved from *Climate > Ocean* to *Map > View*; inside
  the picture, arrows for the scale (×1 goes back to the view) and for *Colour*; in the water
  colours their own sliders come first.

**Why settle each lake in the water's order.** The cells are visited from high to low, so when a
lake's way out comes up everything that flows into it has arrived. In any other order a lake
downstream would not know that the one above kept the water.

**Evidence.** Editor, headless, three places and seeds: managed = Burst and Burst twice, 0 of 524,288
cells; package parity without lakes, 0; rain = sea + evaporated in lakes, ~1e-8; view moved a quarter, 0
river pixels. Old pictures hash the same. Suite 415/415, controls included. On screen: PASS in the editor and on the S22 (Claudio). S22
(*Run all tests*, seed 12): every river check 0, same lakes and largest river as the PC; heights 74 ms,
climate 100, flow 46, lakes 7. This also covers H1a on the S22.
**Not verified:** the new controls on screen.
**Known limits:** lakes do not change the climate; an inland pool below the sea level counts as sea; the
first and last rows of the planet are outlets; some shores are straight where the fine relief has a gap
the coarse grid does not see.

## NoiseLab H1a — rivers fed by the rain (sample only)
Date: 2026-12-12. Commit `3770cbf` and its docs. No runtime code changed. PL-14.

**What.** New file `Samples/0.1.0-preview/NoiseLab/NoiseLab.Rivers.cs` (the class is now `partial`):
- A grid fixed to the planet (1024×512, 32 cells per view, ~39 km; east joined to west): heights,
  the sweep climate without *Aridity* (`SweepClimate`, taken out of `BigBiomes` and shared), runoff
  `max(0, rain − Evaporation · temperature)`.
- `RiverFlowJob` (Burst, one thread): Priority-Flood+ε, D8 and accumulation in the order of
  `HeightFieldHydrologyOps2D`, with a binary heap; each cell adds its runoff instead of 1.
- Units: runoff 1 = 2,000 mm a year (assumption), so the flow reads in m³/s at Earth scale (D-H-1).
- Drawing: nodes at the lowest of 5×5 samples fixed to the world, smooth curves, width ∝ √flow.
- Layers *Rivers* and *River flow*, *Rivers* overlay, *Climate > Rivers*, two big-picture colours
  (planet only). Code `rv=<m³/s>,<evaporation>`, written only when not 500,0.5.

**Why a planet grid and not a margin.** A river can come from farther than any margin; computed in
the view it would change when dragging.

**Evidence.** Headless editor: with runoff 1 and open edges, 0 of 524,288 cells differ from the
package (filled, direction, flow; seeds 88775 and 4211, also with Polar sea); managed = Burst; Burst
twice 0; water balance ~1e-8; view moved a quarter: 0 river pixels change at three places, one on the
seam. Existing pictures (code B: map, moisture, Biomes ×4 and ×32) hash the same as before. Suite
415/415. Editor with controls: PASS (Claudio, 2026-12-12). S22: see H1b.

## NoiseLab PL-16 items 1 and 4 — rain belts by latitude and aridity (sample only)
Date: 2026-12-04/06. One commit on `main` (code and docs). No runtime code changed.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`, the land's moisture (`ClimateManaged` and
`ViewClimateJob`, the same expression in both), two terms added at the end of the sum:
- *Latitude* (`latitudeRain`, 0–1): `+ latitudeRain · 0.5 · cos(6φ)`, φ = |y| / `LatitudeSpan` · 90°:
  wet at the equator, dry at ~30°, wet at ~60°, dry at the poles. The same three cells as the
  ocean's wind (`OceanWindX = sin 6φ`). A fixed curve with one knob (D-PL16-1).
- *Aridity* (`aridity`, 0–1): `+ aridity · (0.5 − T)` only where T ≥ `AridityFrom` = 0.25: cool land
  gains moisture, hot land loses it; the cold row of `BiomeTable` is left alone so wetter tundra
  does not turn to snow (D-PL16-2). `BiomeTable` (Runtime) unchanged.
- Defaults (D-PL16-3): *Latitude* 0.5, *Aridity* 0.5, *Sea → coast moisture* 3 → 1.5 (the dry belt
  at ~30° now comes from the belts). NL1 `cl=` has 13 values; codes with 11 or fewer read both new
  terms as 0 (the same bits). The sliders are in *Climate > Moisture* and under the World ×16
  picture in Biomes colour (`RainSliders`); the big picture's cache key includes them.

**Why at the end of the sum.** With a knob at 0 the term adds exactly 0, so the earlier terms keep
their order of operations and old codes keep their bits; the job keeps the saturated temperature
in a local because `temp` is write-only there.

**Evidence.** Suite 415/415 by the bridge after the change (2026-12-04 22:18). Editor, code B
(11 values): Burst check climate biome changed 0.000 %, every Burst-twice check 0 differ, the code
echoes `…,3,0,0`. Editor World ×16 (Claudio): *Latitude* 0 vs 1 shows clear belts (PASS);
*Aridity* 0 vs 1 turns the cool interiors from desert to forest, cold interior tundra unchanged.
S22 (2026-12-06 23:19, *Latitude* 0.53, *Aridity* 1, sea moisture 3): Burst check 0 of 327 680
values differ; climate biome changed 0.000 % (moist |Δ| 2.4E-07); Burst twice 0 everywhere.
**Not verified:** the three new defaults together in one picture; an old code on the S22.

## NoiseLab v8 — physical ocean: the island rule and a circumpolar current (sample only)
Date: 2026-11-25/28. Commits on `main`: `10d4b6c` (steps 1 and 2) and the closing commit (*Polar
sea from*, *Gyres* help, docs). No runtime code changed. PL-19 item 1; item 2 (relief) still open.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`, planet only:
- Landmasses of the planet's ocean grid (`LabelLandmasses`: 4-connected pieces, east joined to west,
  labelled in row-major order; a piece touching the first or last row belongs to that pole's wall;
  free pieces ranked by size). ×32 colour *Landmasses*; a `landmasses:` line in the ocean summary.
- The island rule (`SolveIslandRule`). Sources read: Pedlosky, Pratt, Spall & Helfrich 1997 (*J.
  Mar. Res.* 55, eq. 2.2) and Pratt & Pedlosky 1998 (*JPO* 28, eq. 1.1–1.2, §6); Godfrey 1989 not
  opened. With a linear drag the tangential momentum integrated along the coast gives exactly
  r∮u·t ds = ∮τ·t ds (Godfrey's formula is the frictionless approximation). On the grid each
  landmass of ≥ 64 cells (`OceanMinMassCells`, at most `OceanMaxNodes` = 16) and the south wall
  (ghost row; the north wall is the reference, ψ 0) is one unknown whose equation is the solver's
  equation summed over its cells. Superposition: one solve with the wind and every node at 0, one per
  node without wind and that node at 1 (`SolveStommel`, the v6 SOR moved into a function;
  `OceanSorJob.south` = ψ beyond the first row), then a K × K system in double (Gauss–Jordan with
  partial pivoting, fixed order). Smaller free masses count as sea for the currents (still land in
  the view and for the sea heat). *Island rule* toggle, on by default; `pl=1,<polar sea>,0` turns it
  off (= v7). The summary gives each node's ψ, the transport round the planet (south wall − north
  wall) and an exact check: summing every equation south of a row of pure sea gives mean
  u = (τ_top − τ_ghost)/eps.
- *Polar sea from* (D-V8-5): where *Polar sea* starts sinking the land, 30–70°S (55 = v7; all sea
  10° further); code `pl=1,<v>,<rule 1|0>,<lat>`.
- The big picture's panel scrolls (finger or bar); *Gyres* help: with the island rule the colour is
  the level of ψ, not the turning.

**Measured.** At x −0.515, y 0.593. Code C (Polar sea 1, sea all round at 61–89°S), S22: 11
landmasses (6291, 746, 492 cells, then ≤ 8), 4 nodes, 5 solves, island rule 133 ms, region 154 ms
(46 ms without the rule in v7); residual 0.0003; check at 75°S: mean u −3.390 vs wind/drag −3.391;
round the planet −7.26 (westward, under the polar easterlies); Burst check 0 differences in noise,
climate, flow, ocean and sea temp. Code D (`pl=1,1,1,40`, sea all round at 46–89°S), editor: 5
nodes, 6 solves, 195 ms; check at 45°S: +3.399 vs +3.395 (eastward under the westerlies); net round
the planet −4.54 (the easterly band is wider); Burst twice 0. Island rule off: the v7 numbers
(residual 0.0001, fastest 9.8×). Planet off, editor and S22: same results as v6/v7 (coast land
1609, −7.55 °C, edge test 0.09 %, editor Burst check 120 480 / 3.35e-6). Suite 415/415.

**Known limits.** Flat bottom: the zonal current is wind/drag (no form stress from ridges):
PL-19 item 2. A net eastward circumpolar current needs land over the polar easterly band (an
Antarctica), which *Polar sea* cannot make (PL-20). Small islands are sea for the currents. Code D
not run on the S22 (editor only).

**Startups:** `planning/archive/NoiseLab_v8_Startup.md` (D-V8-1…5, the discrete rule). Migration
rows O6, T10.

## NoiseLab v7 — closed planet, periodic ocean, World ×32, plates layer (sample only)
Date: 2026-11-23. Commits on `main`: `f64eee0` (1a, noise on a cylinder), `99d8859` (1b, periodic
ocean and World ×32), `a888ddf` (1c, warnings, Polar sea, tests), `15847dc` (2, plates). No runtime
code changed.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`:
- *Planet* (`pl=1`, PL-17): every noise field is sampled in 3D on a cylinder of circumference 32
  views (`CylinderNoiseJob<N>`; cos/sin per column in double, outside Burst, from x wrapped into
  [0, 32), so managed and Burst read the same inputs and x and x + 32 are the same point). A
  fractional frequency scales the cylinder. The world reference becomes the whole planet (192×96).
- Periodic ocean: one region of 256×128 cells (32×16 views) with east joined to west in the SOR,
  the sea heat, the anomaly and the sampling. Big pictures generalised to w × h; *World ×32*
  (512×256, 2:1). Tapping a big picture moves the view there.
- Planet check on the 192×96 grid (land %, land from pole to pole, latitude rows all land, sea all
  round); *Polar sea* (`pl=1,<v>`) sinks land beyond 55–65°S, inside the height (all paths).
- Plates layer (PL-18, view only): seeds by hash, Voronoi with a periodic warp or Growth
  (shortest-path flood over random cell costs, a rate per plate; default, D-V7-1), translation +
  spin per plate, continental if most of its cells are land, borders convergent / divergent /
  transform by the relative velocity on the seed-to-seed normal. *Plates* layer in the view and
  ×16/×32, *Plates view* and *Plates / Sea* buttons. Code `pt=<n>,<v|g>` (default 12, Growth).
- Tests: *Run all tests* (edge test, Burst check, plates built twice, snapshot; report copied and
  saved) and *Snapshot* (every layer in one labelled PNG); each status says its x and y.

**Measured.** Planet off, editor at the v6 recipe place: identical to v6 (coast land 1609,
−7.55 °C; edge test 0.09 %; Burst check 120 480 of 327 680, max 3.35e-6; ocean region 11 545, sea
temp 7 344). Planet on (x −0.515, y 0.593), S22 (2026-11-23 22:40): Burst check 0 differences in
noise, climate, flow, ocean and sea temp; planet seam max |Δ| 1.85e-5 (x + 32 has fewer float
digits); ocean region 46 ms, residual 0.0001; edge test with margin 1.01 % (25.9 % without);
plates 6.3 ms, built twice 0 of 18 432 cells differ; World ×32 Plates 8 ms; Run all tests 1.2 s.
Polar sea 1: sea all round at 61–89°S and the ocean still converges (residual 0.0001).

**Known limits.** Stommel with ψ = 0 on all land and at the poles: no net transport between
landmasses, so a circumpolar channel gets gyres, not a circumpolar current (PL-19). The planet is a
cylinder (equirectangular stretch at the poles). Plates do not shape the terrain (Phase K); seeds
are uniform in latitude. Growth plates look blocky inside one view (one cell = 1/6 view). In views
that are mostly sea, the edge test's wind changes more with margin than without (0.06–0.11):
unexplained, to check.

**Startups:** `planning/archive/NoiseLab_v7_Startup.md` (decisions D-V7-1…3, progress). Migration
rows R6, R7, O5, T8, T9 (`planning/active/NoiseLab_Migration_Matrix.md`).

## NoiseLab v6 — wind around the relief, ocean currents, sea temperature, climate reads the sea (sample only)
Date: 2026-11-06/22. Commits on `main`, from `4de55fc` (step 1a) to `1487c1f` (2c step 3); main ones:
`4de55fc`, `c0e5e3c`, `cc218c4`, `aa7896d` (wind and air on the flow grid), `d31d0f8` (2a currents),
`fdf6eab`, `ffd954f`, `13c6dd1` (continents, World ×16, Gyres), `b3688c8`, `a507225`, `c4a54fa`
(2b sea temperature, transport, upwelling), `9fd00fb`, `eb98ede`, `7a9f7ff`, `1487c1f` (2c). No runtime
code changed.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`:
- Wind that goes around the relief (pressure projection on a flow grid at a quarter of the climate
  grid) and moisture carried by that flow until it settles.
- Ocean currents (Stommel stream function with β and zonal wind) on a coarse grid fixed to the
  world, in regions of 16×16 view widths. Fractional field frequencies (0.05–32) for continents;
  *Zoom out ×4* and *World ×16* (pole to pole) pictures with *Gyres*, *Sea temp*, *Temp anomaly* and
  *Biomes* colours, ocean sliders and seed inside the picture.
- Sea temperature: base by latitude, carried by the currents (upwind finite volumes + relaxation,
  *Heat memory*), coastal upwelling on west coasts.
- 2c, the climate reads the sea: the sea anomaly (T − T0) on the climate grid; *Sea → coast temp*
  and *Sea reach* cool or warm the coast; *Sea → coast moisture* caps the air's moisture over the
  sea at `min(1, e^(k·ΔT))`, `k = weight · 0.07/°C` (Clausius–Clapeyron), in the sweep, the flow
  (cap per block) and the big pictures; default weight 3, a calibration standing in for
  subtropical subsidence (PL-16 item 8). Scale bar (1-2-5 × 10ⁿ km) on the view, focus and big
  pictures. Codes: `oc=`, `cl=` with up to 11 values (old codes read the new ones as 0: same bits).
- Robust paste: whitespace stripped; a part that cannot be read is reported («NOT READ, left at
  default: …») instead of silently keeping the default (the shallow C curve gave the recurring
  «thousand islets» coasts).

**Measured (2026-11-22, S22 export and editor).** Burst check: 0 of 327 680 noise values differ;
climate biome changed 0.000 % (moisture max |Δ| 1.2e-7). Edge test with margin: 0.09 % of 21 333 land
cells change biome (0.02 % before 2c step 3; without margin 32.7 %). S22: climate 33 ms, World ×16
38 ms, view 4 ms. Cold west coast (lat 25–36°N, sea −7.5 °C): coast moisture 0.947 (weight 0) →
0.350 (weight 3): steppe or desert to the shore, the Atacama case.

**Known limits.** No rain belts by latitude, interiors only tundra and desert (PL-16); no mixing
between gyres; islands thinner than a cell do not exist for the ocean; the world is an infinite
strip in longitude, not a closed planet (next: NoiseLab v7, PL-17).

**Startups:** `planning/archive/NoiseLab_v6_Startup.md` (progress of every step),
`planning/archive/NoiseLab_v6_2c_Startup.md`. Migration rows O1–O4 validated
(`planning/active/NoiseLab_Migration_Matrix.md`).

## NoiseLab v5 — climate beyond the view, Burst sampling, clouds and climate (sample only)
Date: 2026-11-05/06. Commits `0cf2af4` (margin), `1d80144` (Burst sampling, scroll),
`8890317` (clouds in Burst), `caa852d` (climate in Burst) on `main` (local). No runtime code
changed.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`:
- Climate margin. Wind, coast distance and land rank run on an extended grid: the view plus
  a margin per side, sampled as four strips (height fields only; the view's samples are
  copied in, so the view is unchanged). Upwind margin 3 / min(Dry, Sea) cells of a 256 map,
  cap 1.5 view widths; coast ring 19 / Decay, cap 0.5 view widths. Bound: the error left at
  the view is at most e^−3 ≈ 5 % (air), and bonus / (1 + C·decay) for the coast. Margin
  toggle and Edge test in Perf (the view moves a quarter upwind; moisture and biome compared
  on the land of the overlap).
- Burst. `GridNoiseJob<N>` (IJobFor, one row per index, `FloatMode.Strict`) samples the view,
  the margin strips and the world reference; each noise type is named concretely in
  `SampleInto` so Burst compiles it, and a `[BurstDiscard]` probe reports a job that ran
  managed. `CloudNoiseJob` computes the 96² cloud noise (same `Execute` runs in a plain loop
  with Burst off). Climate as four chained jobs: `RankJob`, `CoastColumnsJob` →
  `CoastRowsJob` (parallel), `WindJob` (one thread: each line needs the previous one),
  `ViewClimateJob`; `ClimateManaged` keeps the plain path. Burst toggle (off = v4 behaviour)
  and Burst check (noise and climate, managed vs Burst) in Perf.
- UI: pages scroll under the fixed tabs (touch drag on text or empty space; sliders, buttons
  and curve points keep their drags); Clear/Export above the new Perf rows.

**Verified.** User-confirmed in the editor and on the S22 Ultra (margin, Burst on/off, clouds,
climate, scroll). Suite 415/415 (bridge, 2026-11-06 14:35).

**Measured.**
- Edge test (editor, 256², wind from W): no margin, moisture |Δ| mean 0.0013, max 0.077,
  biome changed 0.31 %; margin 0.0000, 0.000, 0.00 %.
- Burst check, noise (256², 5 fields): editor 2150 → 5 ms, 109 772 of 327 680 values differ,
  max |Δ| 3.05·10⁻⁶; S22 108 → 8 ms, **0 values differ**.
- Burst check, climate: editor (grid 668×480) 126.3 → 21.4 ms; S22 (grid 684×512) 24.4 →
  18.5 ms; max |Δ| ≤ 2.4·10⁻⁷, biome changed 0.000 %.
- S22 (IL2CPP dev build, exports 2026-11-06 14:03 and 14:48): sample on release at 256² with
  margin 256 ms (before Burst) → 13–35 ms; clouds 7.5 → 1.9–2.4 ms per frame; dragging at full
  resolution with wind, margin and clouds ≈ 48 ms per frame.
- Editor clouds 122.5 → 1.7 ms per frame.

**Known limits.** On the S22 the climate barely gains from Burst (1.3×): the wind sweep is
serial and the margin makes the climate grid ~2.7× the view; dragging at Full runs ~20 fps
with wind on. The margin is resampled on every drag frame (no strip cache). A Jobs "Leak
Detected: Persistent" message seen in the editor does not come from NoiseLab (it allocates
only TempJob arrays and two persistent cloud buffers disposed in `OnDestroy`); source not
traced. The Burst toggle is not part of the `NL1` code.

## NoiseLab v4 — split view, overlay layers, clouds, tooltips (sample only)
Date: 2026-11-04/05. Commits `c6e07fb` (split view), `bc6141b` (overlays), `0c75bbe`
(clouds, tooltips, perf export v2) on `main` (local). No runtime code changed.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`:
- Split view 1 / 1×2 / 2×2 (Map → Layers): noise sampled once and shared, each panel paints
  its own layer, dragging moves all panels, a tap picks the panel. An unavailable layer shows
  the map and keeps the choice. Code key `v=` (e.g. `v=4:map,height,moisture,wind`).
- Overlay layers: a list (box, layer, opacity, −, +; up to 4) blended in order over Map
  panels; contours became one more layer (`ct=` keeps the step; v3 codes with `ct=` and no
  `ov=` get one contour layer). Code key `ov=` (`-` = off). Map page split in Bands / Layers.
- Clouds (Climate → Clouds; with Bands, under the label): a separate 96² texture over Map
  panels, never touching the terrain caches. Fractal `Simplex3D` (5 octaves, time as the
  third coordinate), drift along the wind angle, cover raised by the air humidity (`windAir`
  with wind on, moisture otherwise), so a clear gap stays in the rain shadow; smoothstep edge;
  offset shadow. Cover, Size, Edge, Speed, Change, Humidity, opacity. Code key `cu=` (6 values
  in old codes, which keep the soft 0.12 edge; 7 with the edge).
- Tooltips on tabs, sliders (name and number), toggles and row labels. On touch they show
  only after the finger stays down ~1 s.
- Defaults on start: Shape = Splines, Climate = Biomes (codes without `h=`/`k=` keep their
  old meaning).
- Perf export v2: line with panels / overlays / clouds; rows and CSV columns `paint_ms`,
  `cloud_ms`.

**Verified.** User-confirmed in the editor and on the S22 Ultra (split view, overlays, clouds,
tooltips). Suite 415/415 (bridge, 2026-11-05 17:29).

**Measured** (S22 Ultra, IL2CPP dev build, export 2026-11-05 17:25: 2×2 map / continent /
erosion / peaks, Splines + Bands, clouds on, drag res 32):

| Set | avg | p50 | p95 |
| --- | --- | --- | --- |
| paint, all 4 panels, when repainted | 0.4 ms | 0.2 | 1.5 |
| clouds, every frame (96², 5 octaves) | 7.5 ms | 7.7 | 9.5 |
| sample while dragging (32²) | 13.3 ms | 4.1 | 62.9 |
| sample on release (256², 3 fields) | 62.1 ms | 62.9 | 64.4 |

Dragging frames at 60 fps: 79 %. Painting four panels is negligible; the clouds take about
half of a 60 fps frame.

**Known limits.** Clouds are the largest per-frame cost (CPU, managed loop): halve with fewer
octaves or 64², or move to a shader/Burst later. Wind and coast distance still depend on the
view (candidate for v5). The clouds read humidity at the nearest view cell.

## NoiseLab v3 — several fields, chained splines, biomes, wind (sample only)
Date: 2026-11-01/02. Commits `b3baf01`, `1d834c5`, `7375c29` and the closing commit on
`main` (local). No runtime code changed. `Islands.Samples.asmdef` now also references
`Islands.PCG.Runtime` (for `ScalarSpline`, `BiomeTable`, `BiomeType`).

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`, pages Noise, Shape, Map, Climate,
Code, Perf:
- Five extra noise fields (continent, erosion, peaks, temperature, moisture); field k uses
  seed `seed + k·7919`; one cache per field, so editing curves or climate never resamples.
- Shape: one noise (v2) or splines, `height = C(c) + E(e)·PV(pv)` (piecewise-linear
  `ScalarSpline`, after Kniberg / Minecraft 1.18, simplified: not nested). Curve editor with
  draggable points over the input histogram. Relief shading (Shade, relief 0–3).
- Climate: bands (v2) or biomes. Temperature and moisture use the `Stage_Biome2D` formulas,
  except that the lapse uses the land rank and latitude the world y; `BiomeTable.Lookup`
  (Whittaker 4×4), beach when coast < 1.5 and T ≥ 0.25. Coast distance by an exact Euclidean
  distance transform (Felzenszwalb & Huttenlocher 2012; checked against brute force, error 0),
  which replaced a chamfer distance. Temperature and moisture noise default to 4 octaves
  (with 2 the biome borders came out as long, nearly straight bands; user-checked).
- Wind (one direction): line-by-line sweep along the major axis, O(n²). Air enters saturated,
  gains moisture over the sea, loses it over land and faster when it climbs (Lift): rain
  shadow on the lee. Weight, Lift, Dry, Sea; arrow on the map; layer "Wind air". Checked
  with a Python copy (dry lee in all 8 directions).
- Map: Layer (map, height, temperature, moisture, raw continent/erosion/peaks, wind air),
  contour lines (step 0.05, every fifth darker). Usability: camera background `#22262E`,
  control rows tinted by section and depth.
- Code keys: `h`, `n1…n5`, `c` (three curves separated by `/`), `k`, `cl`, `wd`, `sh`,
  `ct`. v3 settings reset before a code is applied, so v2 codes open the same map.
- `targetFrameRate = 60`.

**Verified.** User-confirmed in the editor (splines, biomes, wind, usability, contours,
octaves test) and on the S22 Ultra (new Development Build). Suite 415/415 (bridge,
2026-11-02 15:36).

**Measured** (S22 Ultra, IL2CPP dev build, 5 fields: Splines + Biomes + wind + contours):

| Grid | Sample time | Note |
| --- | --- | --- |
| 64² (drag, default) | 7.0 ms avg, 13.4 max | 100 % of drag frames at 60 fps |
| 128² (drag) | 20.4 ms avg | ≈ 45 fps |
| 256² (drag, "Full") | 80 ms avg | the slight slowdown the user felt |
| 256² (release or change) | 85–89 ms | one-off |

About 17 ms per field at 256² (v2: about 25 ms for one field). The editor (Mono) takes ≈ 1.6 s on release with 5 fields.

**Known limits.** Coast distance only sees water inside the view; air entering the view is
assumed to come from the sea (edge effect while dragging); the 4×4 Whittaker table jumps
between unrelated biomes; bands and biomes use percentiles or land rank, so "taller"
mountains only show in Shade, the Height layer and contours.

## NoiseLab v2 — explore, map bands, parameter code, perf log (sample only)
Date: 2026-11-01. Commit `b04522a` on `main` (local). No runtime code changed.

**What.** `Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`, four tabs (Noise, Map, Code, Perf):
- One Simplex button with an Old / Perlin / Simplex selector underneath (Old kept: the range lesson).
- Typed seed; offset by dragging the image (one view width = 1) or typed. While dragging, the
  view is sampled at a lower "drag resolution" (32/64/128/Full, default 64) and the cuts are
  frozen; full resolution, statistics and cuts again on release.
- Nine flat colour bands by percentage: 3 of water (deep 50, water 30, shallow 20 % of the
  water) and 6 of land (beach 4, grass 30, forest 30, hillside 16, rock 12, snow 8 % of the
  land); editable shares that keep each group at 100; cuts shown as ticks on the histogram.
- Palettes: built-in map palette (land colours from `BiomeColorPalette` defaults) plus the web
  palette library, copied to `NoiseLab/Resources/palette-library.json` from
  `claudiobustamante-site/src/data/palette-library.json` (commit `9914f4c`), sorted dark →
  light and interpolated to the nine bands.
- Cuts from "% of the view" or "% of the world". Found in the user's test: per-view
  percentiles move the sea level as the window moves, so a dragged island changed shape.
  "World" (default) measures the quantiles once on a fixed 128² grid over 16 × 16 view widths
  around the origin, independent of the offset; recomputed only when a noise setting changes.
- Parameter code `NL1;t=…;s=…;f=…;o=…;l=…;g=…;w=%…|r…;x=…;y=…;pal=…;b=w,w,w/l,l,l,l,l,l;q=w|v`,
  invariant culture, shortest round-trip floats; unknown keys ignored on paste; `c=` reserved
  for a v3 height curve. Copy / Paste (system clipboard) / Apply text.
- Perf tab: per-frame chart (frame time, sampling time, 60/30 fps guides) and an export
  (clipboard + file: `<host>/NoiseLabPerf/` in the editor, `persistentDataPath` on Android)
  with device, backend, settings code, summary table (count/avg/p50/p95/max) and one CSV row
  per frame.

**Verified.** User-confirmed in the editor (all features) and on the S22 Ultra (new
Development Build by USB, IL2CPP): same code ⇒ same map in editor and phone (screenshots,
seed 10925, Simplex, f 5, 4 octaves, 70 % water). Suite 415/415 (bridge, 14:52).

**Measured** (perf exports; phone file pulled with the SDK's `adb` from
`/storage/emulated/0/Android/data/com.ClaudioBustamante.SnakeCave/files/`):

| Grid | Editor (Mono, i7-10870H) | S22 Ultra (IL2CPP, dev build) |
| --- | --- | --- |
| 64² | 29 ms | 3.3 ms |
| 128² | 128 ms | 12.8 ms |
| 256² | 475–500 ms | 24.7–27.5 ms |

Cost is linear in pixels. On the phone, frames sit at exactly 33.3 ms: Android's default
30 fps cap (`targetFrameRate` −1), not the sampling, so dragging at full resolution already
feels fluid. The resolution was not lowered for the phone. Burst not needed.

**Host changes (no Git).** `Assets/Editor/ClaudeTestBridge.cs`: `Poll` now waits while
`EditorApplication.isPlayingOrWillChangePlaymode` (a trigger picked up in Play mode made the
Test Runner fail and left the bridge stuck in `running` until a domain reload).
`NoiseLabPerf/` folder (outside `Assets/`) holds the exports.

## NoiseLab — Android build on the user's phone
Date: 2026-11-01 (session started 2026-10-31). No package code changed.

**What.** Development build (IL2CPP, ARM64, min API 25) of NoiseLab installed by USB with
Build And Run on the user's Samsung S22 Ultra (Android 15, One UI 7.0). User-confirmed: it
opens, IMGUI responds to touch in portrait and landscape, and the histogram and readouts
behave as in the editor (screenshots of Simplex, Voronoi F1, Value and Perlin square at
seed 84253, frequency 3, 6 octaves, lacunarity 2, gain 0.53, 92 % water). No performance
problem reported; the default resolution was not lowered.

**Resolved unknowns** (were "unverified" in the startup prompt): a scene inside the package
(`Packages/io.github.cebustama.islands/Samples/0.1.0-preview/NoiseLab/NoiseLab.unity`,
`file:` reference) can be added to the build list and builds without copying it to
`Assets/`; IMGUI works with touch on a real device.

**Host changes (host has no Git; recorded by hand).** Active platform switched to Android
by the user. Build list: SnakeCave unchecked, NoiseLab (package path) added and checked,
Development Build on. As of the session end these were visible in Build Profiles but not
yet saved to `ProjectSettings/EditorBuildSettings.asset` (on disk it still lists only
SnakeCave). `productName` is still `SnakeCave`, so the app installs under that name.

**Recorded, not fixed.** Player Settings → Active Input Handling is `Both`; Unity warns it is
unsupported on Android. Ignored for this build (NoiseLab reads no input API, only IMGUI).
Decide before any Android build that uses the Input System. A stale copy
`Assets/NoiseLab.unity` (21:26, differs from the package scene) sits in the host, outside
the build list; not touched.

Suite 415/415 at session start (bridge `ClaudeTests/`).

## NoiseLab — didactic noise scene (sample only)
Date: 2026-10-31. Commits `9afd4a1`, `1cafc65` on `main` (local).

**What.** New sample `Samples/0.1.0-preview/NoiseLab/` (`NoiseLab.cs`, `NoiseLab.unity`):
six noise types (`Lattice2D` value and Perlin, `Simplex2D` with `Perlin` / `PerlinOnSimplex`
/ `Simplex`, `Voronoi2D` Worley F1) sampled **raw** on the CPU, like `MapNoiseBridge2D`
but without remap or clamp. Exact histogram (sorted copy: min, max, p1, p99, mean, SD).
Water by raw threshold, or by percentage via the quantile of the sorted values (idea A of
`research/2026-10-31-hydrogen-cloud-sampling.md`). IMGUI controls on a virtual 800-unit
screen, portrait and landscape.

**Not changed.** No runtime code, no tests, no goldens. Suite 415/415 after the change.
The old `Samples/0.1.0-preview/Noise/NoiseVisualization.cs` (GPU) is untouched.

**Observed in the scene** (seed 0, frequency 8, 1 octave, res 256; user-confirmed):
`Simplex2D<Perlin>` ±0.39, SD 0.172; `<PerlinOnSimplex>` −0.90/+0.86, SD 0.394; `<Simplex>`
±0.98, SD 0.463; four octaves narrow the histogram (Simplex SD 0.290). With water at 40 %
the threshold follows the field (Simplex −0.207 at 1 octave, −0.124 at 4); a raw threshold
of −0.30 gives 3.5 % / 33.8 % water on the old gradient vs. Simplex.

## Noise range — `PerlinOnSimplex` gradient (A) + fBm amplitude sum (D)
Date: 2026-10-30/31. Branch `noise-range-fix`, fast-forwarded into `main` 2026-10-31.

**Cause.** Two independent defects in the noise runtime, partly cancelling each other.
(A) `Perlin`'s 2D/3D gradient constants (`2/0.53528`, `1/0.56290`) were derived for the
square/cubic lattice; on `Simplex2D` the peak is **0.437** (exact worst case) instead of 1.
`TerrainNoiseType.Perlin` — the default for terrain, warp and hills — is `Simplex2D<Perlin>`.
(D) `Noise.GetFractalNoise` added `amplitude` to `amplitudeSum` *after* decaying it, so it
divided by `p + p² + …` instead of `1 + p + …`: every fBm came out ×`1/persistence` (×2 at
the default 0.5) and `persistence = 0` produced NaN. Debt first recorded by W-aux.e.
Net effect on the default terrain field before the fix: `[0.20, 0.80]` (×0.437 × 2); the
`Simplex` terrain type was pushed to ±1.7 and `saturate` clipped 6.5 % of cells.

**Change.**
- `Noise.PerlinOnSimplex` (new `IGradient`, `Noise.Gradient.cs`): Perlin gradients with
  exact simplex-lattice constants — 2D `27(3−√3)/4` (peak on an edge midpoint, two corners
  at |d|² = 1/6, raw peak `2(3+√3)/81`), 3D `3072/625`, 1D `32/27`. Derived by adversarial
  worst-case search over the kernel as written in `Noise.Simplex.cs`; the same search returns
  1.0000 for the `Simplex` gradient, which validates it. `Perlin` itself is unchanged
  (correct on the square lattice, measured ±0.97).
- `MapNoiseBridge2D`: `TerrainNoiseType.Perlin` and `FillSimplexPerlin01` now use
  `Simplex2D<PerlinOnSimplex>`.
- `Noise.GetFractalNoise` (standard fBm): amplitude summed before decay. The ridged path was
  already correct.

**Measured** (`NoiseRangeMeasurementTests`, 480 000 samples; matches the JS port):

| | before | after |
|---|---|---|
| `Simplex2D<Perlin>` / `<PerlinOnSimplex>` peak | 0.428 | **0.981** |
| fBm 4 oct, as computed vs true sum | ×2.00 | **equal** |
| bridge `DefaultTerrain`, [0,1] | 0.20–0.80, SD 0.103 | 0.16–0.84, SD 0.117 |
| bridge `DefaultWarp` / `DefaultHills` SD | 0.175 / 0.124 | 0.200 / 0.142 |
| bridge terrain as `Simplex`, clipped cells | 6.5 % | **0** |

For `Perlin` the fix is an exact scaling: `n − 0.5` grows by ×1.1453 everywhere (same hashes,
same octaves), so only cells close to a threshold flip. Accepted as is (Claudio,
2026-10-31): no amplitude or `waterThreshold01` compensation; the mean stays at 0.50.

**Goldens.** 31 failing tests, all golden-constant comparisons, re-anchored in 5 rounds
(no value mapped to two different results). 28 distinct values:

| Old | New | Constants |
|---|---|---|
| `0x3324CA0629C037B7` | `0x523A9248A1D7B89B` | PipelineF2.ExpectedLandHash64, StageBaseTerrain2D.ExpectedLandHash64 |
| `0x0BB222C9B6B41947` | `0x2301C0B852F1394B` | PipelineF2.ExpectedDeepWaterHash64, StageBaseTerrain2D.ExpectedDeepWaterHash64 |
| `0x17D1FE919DCC3C33` | `0x11E9570C8520F0DB` | PipelineF3.ExpectedLandEdgeHash64, StageHills2D.ExpectedLandEdgeHash64 |
| `0x228E6C047D7792EF` | `0xD2ECCC8514180CAB` | PipelineF3.ExpectedLandInteriorHash64, StageHills2D.ExpectedLandInteriorHash64 |
| `0x532B332F40A43C82` | `0xD2332B641B094A45` | PipelineF3.ExpectedHillsL1Hash64, StageHills2D.ExpectedHillsL1Hash64 |
| `0xB05ADEBE66AE4D5C` | `0x4767CE09E8D5C696` | PipelineF3.ExpectedHillsL2Hash64, StageHills2D.ExpectedHillsL2Hash64 |
| `0x914AF43589BA6C13` | `0x62B84EA07DCF2C83` | PipelineF4.ExpectedShallowWaterHash64, StageShore2D.ExpectedShallowWaterHash64 |
| `0x627DF2C3B1C5EF77` | `0xFD86263C17C09D04` | PipelineF5.ExpectedVegetationHash |
| `0x72217820D251DCCB` | `0x1305E21B9F415A58` | PipelineF6.ExpectedWalkableHash |
| `0xA54060EDAB8B497C` | `0xE100A0864EA7EBB6` | PipelineF6.ExpectedStairsHash |
| `0xE8AD63D8271FD20B` | `0x0DB540CA02959A5B` | PipelineG.ExpectedLandCoreHash |
| `0x7D0040328856B553` | `0x022EBDD6245E964D` | PipelineG.ExpectedCoastDistHash |
| `0xFF413C94785FCEAC` | `0x5DB83FBC0903D7C2` | PipelineLM.GoldenFlowAccumLM, PipelineL.GoldenFlowAccumL, StageHydrology2D.GoldenFlowAccumulation |
| `0xA14DDE84505F6876` | `0x371B1294422BD348` | PipelineLM.GoldenRiversLM, PipelineL.GoldenRiversL, StageHydrology2D.GoldenRivers |
| `0x4A046696491A7B1C` | `0xA9E5C5885F03444D` | PipelineLM.GoldenMoistureLM |
| `0xBFB50453C73FF496` | `0x2B6B7B2A3EE5555F` | PipelineLM.GoldenTemperatureLM |
| `0x4651014815F02263` | `0xD6B5018CE2689233` | PipelineLM.GoldenBiomeLM |
| `0x4AC0E124479485A9` | `0xE57FEEA825543D31` | PipelineM2.ExpectedTemperatureHash, PipelineM2b.ExpectedTemperatureHash, PipelineM.ExpectedTemperatureHash |
| `0x4B4106BD43EAA656` | `0xC17E03B3662E6A23` | PipelineM2.ExpectedMoistureHash, PipelineM2b.ExpectedMoistureHash, PipelineM.ExpectedMoistureHash |
| `0xA7E6C1ECCB9C9AB3` | `0x0E3C97BFD1CD56B3` | PipelineM2.ExpectedBiomeHash, PipelineM2b.ExpectedBiomeHash, PipelineM.ExpectedBiomeHash |
| `0x7B6642295E08D0CD` | `0x81EEB18C2CE07285` | PipelineM2b.ExpectedBiomeRegionIdHash |
| `0x2BD9F557217BC216` | `0x12A28B5B6DDE082F` | StageBiome2D.ExpectedTemperatureHash |
| `0xAB0779B315B726BF` | `0x04B6D2AD77B0339F` | StageBiome2D.ExpectedMoistureHash |
| `0x25FC55783B618FF3` | `0xEFF6683D26A08833` | StageBiome2D.ExpectedBiomeHash |
| `0x6BD1E35739724D50` | `0xACB999EE79614172` | StageTraversal2D.ExpectedWalkableHash64 |
| `0x23E0586B1660525E` | `0xE85EAEDB20B8FB7C` | StageTraversal2D.ExpectedStairsHash64 |
| `0x4C07AE61280A4079` | `0x9B94BFFC5B653AAA` | StageVegetation2D.ExpectedVegetationHash64_Legacy |
| `0x0583D24540DC8A86` | `0x5E499F4C955A9BD4` | StageVegetation2D.ExpectedVegetationHash64_M2a |

**Unchanged, as controls:** F2c shape-input Land/DeepWater (binary mask: Land equals the
mask for any noise), NoShape (cut at 0.5, which a pure scaling of `n − 0.5` cannot move),
Rectangle Land/DeepWater (noise-sensitive — a probe with amplitude 0 changes the hash — but
no 64×64 coast cell sits within the ×1.145 shift), Lakes, `MaskFloodFillOps2D`, all dungeon
goldens. Full EditMode suite 415/415 green.

**Side effects outside the governed pipeline.** D also halves every standard fBm drawn
through `Noise.Job` (noise and surface samples): amplitude now matches the settings. Ridged
mode with the `Perlin` terrain type changes character more than the rest, because
`offset − |n|` now spans the full range. No goldens cover either.

**Open risk, recorded.** Per-run statistics (W-aux.g area fractions for hills) are not
tile-local: neighbouring W.c tiles resolve different cuts. Not caused by this batch;
relevant to W2 edge constraints.

**Visual smoke test.** `Default_MapPreset`, res 256, seeds 8, 243 and 110591, all stages on:
coherent islands, shore and shallow bands intact, hills and vegetation inside land, rivers
present. No red flags (split islands, flat plateaus, displaced coasts). User-confirmed
2026-10-31.

## W-aux.h — Hydrology instrumentation (probe + diagnostic rule R7)
Date: 2026-08-20

**Cause.** `Default_MapPreset` produced a single skeletal river and no lakes, and no one
could say why: the arithmetic was known (threshold ≈ 400 cells against a maximum
accumulation of 1259 at seed 243) but the cause behind it was inferred, never measured. The
batch's premise was that no hydrology parameter should be touched until the system was
instrumented.

**Change.** Read-only, adapter-side. `PCGMapTilemapVisualization.LogHydrologyReport()`
(`hydroprobe`) with an Inspector button; `R7.RiverFlowNormDecoupled` in
`MapGenerationPresetDiagnostics` with three gates. The probe re-derives `filledHeight` and
`flowDir` — both stage-local, neither surviving `Execute` — by calling the stage's own
operators rather than mirroring them, and self-validates by checking that the stored
`FlowAccumulation` satisfies the accumulation recurrence under the re-derived directions
(0 mismatches in all three runs). Basin census declared as tree-per-root, cross-checked by
asserting basin sizes sum to the Land count.

**Finding.** Drainage is fragmented into 1270 / 1766 / 1813 basins (45 / 40 / 32 of ≥ 50
cells) at seeds 56 / 8 / 243. The largest basin drains 4.09 / 3.98 / 6.30 % of the land.
`riverThresholdFraction` therefore carries a hard ceiling of `largestBasin / totalLand`;
above it zero rivers is unavoidable, which kills the upper half of the declared
`[0.005, 0.10]` range. Verified against the sweep in all six upper-range cases. Two carried
UNVERIFIED items resolved: `Lakes = 0` refuted as structural (seed 56 has an interior
90-cell lake), and `hydroEpsilon` measured as marginal (fill depth 1700–2500× the epsilon).

**Not changed.** No hydrology parameter, in any asset. Redefining the river threshold's
divisor is a contract change with its own batch; it now has its measurement and needs only
a decision.

**Behavior.** No golden moved, no core file touched, no unit test edited — 6 search/replace
pairs across 4 files, all adapter- or Editor-side. Suite green including the three R7 gates
— user confirmation, 2026-08-20.

**Debt incurred.** A third temporary probe on `PCGMapTilemapVisualization`, and the first
with a written retirement criterion. The other two (`LogVegetationNoiseHistogram`,
`LogHeightHistogram`) still have none.

## W.b — Parameter surface consolidation (component/stage fields → preset)
Date: 2026-08-20

**Cause.** Five tunables lived only on the visualization components and two more only on
stage instances, so a `MapGenerationPreset` was not a complete description of a map.
`Stage_Vegetation2D.moistureModulation` was worse than component-scoped: verified this
session to have zero assignments anywhere in the corpus, meaning an implemented feature
had been unreachable since it was written. Phase W's later steps assume a preset fully
describes a map, so the gap was closed before W.c.

**Verdicts.** Adjudicated per field, not by uniformity — five promoted, two retained.
See `SSoT_CONTRACTS.md` §M2.a for the table and reasons. Retained: `hydroEpsilon`
(numeric plumbing of the depression solver) and `Stage_Regions2D.SpeckThreshold`
(constant since inception, underpins R-8).

**Destination.** Preset with component→stage wiring, **not** `MapTunables2D`. The
consuming stages read instance fields, never `inputs.Tunables`; routing through the
tunables struct would have added three constructor parameters no consumer reads, on a
struct every golden traverses. This corrects a `PCG_Roadmap.md` claim to the contrary —
planning superseded by implementation evidence.

**Serialization.** Additive extension, **not a serialization break**: five new keys
(`stageToggles.regions`, `stageToggles.hydrology`, `hydrology.riverThresholdFraction`,
`hydrology.minLakeArea`, `vegetation.moistureModulation`). Absent keys import as
`AbsentPreserved`, so pre-W.b JSON stays importable and existing assets stay valid.
`stageTogglesNote` narrowed from five fields to one. `MapGenerationPresetWizard`'s
`HelpBox` narrowed to `hydroEpsilon` rather than retired, since one field genuinely is
still not carried.

**Behavior.** No golden moved and no unit test was edited. Every promoted default equals
the value the pipeline effectively used before promotion, asserted against fresh stage
instances by `Defaults_WbPromotedFields_MatchPrePromotionEffectiveValues`. Console
goldens at seed 243 res 256 identical before and after — user confirmation, 2026-08-20.

**Scene-level caveat (not covered by any test).** The preset now wins over the
component's inline `enableRegionsStage` / `enableHydrologyStage`. A saved scene whose
component values differed from its assigned preset's changes behavior. No golden can
detect this; it is an authoring-surface consequence, recorded deliberately.

**Contract amendment.** `map-pipeline-by-layers-ssot.md` §M2a-9 gains clause (d-bis):
non-zero `moistureModulation` suspends (a) exactness and (c) floor by construction, since
the cut stops being uniform over the eligible population. Nesting (b) is unaffected. No
golden is captured with a non-zero value.

**Files.** 30 search/replace pairs across 9 files — see §File manifest in
`W_b_Pending_Doc_Updates.md`.

## W-aux.g — Hills window recalibration (area-quantile thresholds, F3b′)
Date: 2026-08-20

**Cause.** `hillsL1` / `hillsL2` were fractions of the height *range*, remapped in the
`MapTunables2D` constructor against the interval `[waterThreshold01, 1.0]`. After W-aux.f the
field no longer reaches 1.0 (max 0.93824 / 0.96334 / 0.95957 depending on seed), so the top of
that interval is dead space of seed-varying width. Fixed thresholds could therefore not express
a stable peak fraction: the band `>= thL2_eff` measured 9.86 / 9.36 / 2.60 % of `Land` at seeds
56 / 8 / 243 (`Default_MapPreset`, res 256, probe `LogHeightHistogram`) — a 3.8× spread against a
declared 15–30 % window. The dispersion is structural, not a badly chosen value: whole height
distributions shift per seed (seed 243 land mean 0.644 against seed 56's 0.693).

**Mechanism change — contract.** `hillsL1` / `hillsL2` are redefined as **area fractions of
`Land`**; the N5.e range remap is deleted from the `MapTunables2D` constructor. `Stage_Hills2D`
resolves them per run into Height-space thresholds via
`HillsThresholdOps2D.ComputeAreaThresholds`, an exact order statistic over the Land height
population (sort ascending, take the k-th from the top, `k = round(frac · n)`). The whole tie
class at each cut is included, so the realized fraction is ≥ target and no spatial tie-break
exists — the bias W-aux.e prohibited. `hillsL2` is clamped to `hillsL1`, giving `thL2 >= thL1`
by construction. Fraction 0 or an empty `Land` population yields `+inf`, which survives the
N5.d blend offset arithmetic unchanged.

**Alternatives rejected.** Recalibrating fixed thresholds: **ineffective** — no fixed pair can
hold a window across seeds when the distributions themselves move. Moving
`heightRedistributionExponent` (1.3 → 1.0 put L2 at 15.65 % on seed 56): **out of proportion**
— it reshapes the whole field, moves `Land` by ~5 points, and would force another
`waterThreshold01` recalibration at all six entry points, breaking the one-problem-per-batch rule.

**Code added.** `HillsThresholdOps2D` (Operators), `HillsThresholdOps2DTests` (9 operator-level
tests: exact fractions, tie rule, clamp ordering, sentinels, Land-only population, determinism,
runtime/diagnostics overload parity).

**Code changed.** `MapTunables2D` (fields, constructor, `Default`), `Stage_Hills2D` (threshold
resolution), `MapGenerationPreset` (tooltips, field defaults, `derived` log block),
`PCGMapTilemapVisualization.LogHeightHistogram` (the probe now resolves thresholds through the
same operator instead of reading tunables — one implementation, no mirror drift),
`StageHills2DTests` and `MapGenerationPresetTests` (remap-arithmetic tests replaced by
fraction-semantics tests).

**Defaults changed, with their meaning.** `hillsL1` 0.30 → **0.55**, `hillsL2` 0.43 → **0.20**,
in `MapTunables2D.Default`, the constructor parameter defaults, and the `MapGenerationPreset`
class field defaults. The old numbers are range fractions and the new ones area fractions; they
are not comparable. `Default_MapPreset` was set to 0.55 / 0.20 by hand (its previous 0.42 / 0.65
would have meant "65 % of land is peaks" under the new semantics).

**Measured result.** `Default_MapPreset`, res 256, probe `LogHeightHistogram`:

| seed | band `>= thL2` | hills band total (L1+L2) | resolved `thL2` |
|---|---|---|---|
| 56 | **20.13 %** | 55.12 % | 0.8455 |
| 8 | **20.30 %** | 55.09 % | 0.8370 |
| 243 | **20.20 %** | 55.26 % | 0.7706 |

Targets 20 % / 55 %. Spread 0.17 points against 7.3 points before. The resolved threshold moves
0.075 in height-space across seeds — exactly the work a fixed value cannot do.

**Declared target population.** The window is declared on the **raw threshold band (pre-blend)**,
because that is what the mechanism controls; calibrating against the exported layer would couple
the target to noise settings. `hillsNoiseBlend` is documented as an expressive boundary modifier
that shifts the exported layer around the target — see the open observation in `CURRENT_STATE.md`.

**Golden break.** Intentional, accepted under the prioritisation posture. Ten constants
re-anchored; `LandEdge` / `LandInterior` verified unchanged as a control, since `Stage_Hills2D`
does not derive them from the thresholds.

| File | Constant | before | after |
|---|---|---|---|
| `StageHills2DTests` | HillsL1 | `0xCB0433856C6A4A3B` | `0x532B332F40A43C82` |
| `StageHills2DTests` | HillsL2 | `0xA6E4DF1C6BE62012` | `0xB05ADEBE66AE4D5C` |
| `MapPipelineRunner2DGoldenF3Tests` | HillsL1 | `0xCB0433856C6A4A3B` | `0x532B332F40A43C82` |
| `MapPipelineRunner2DGoldenF3Tests` | HillsL2 | `0xA6E4DF1C6BE62012` | `0xB05ADEBE66AE4D5C` |
| `MapPipelineRunner2DGoldenF5Tests` | Vegetation | `0x7466D4574597051C` | `0x627DF2C3B1C5EF77` |
| `MapPipelineRunner2DGoldenF6Tests` | Walkable | `0x1B6B5A207F0961FA` | `0x72217820D251DCCB` |
| `MapPipelineRunner2DGoldenF6Tests` | Stairs | `0x169920A412C17B67` | `0xA54060EDAB8B497C` |
| `StageTraversal2DTests` | Walkable | `0x3C9A669DF4449546` | `0x6BD1E35739724D50` |
| `StageTraversal2DTests` | Stairs | `0xED7D577500BFB901` | `0x23E0586B1660525E` |
| `StageVegetation2DTests` | Vegetation (Legacy) | `0x6CDCB0E869BB070F` | `0x4C07AE61280A4079` |
| `StageVegetation2DTests` | Vegetation (M2a) | `0x6D433B1023A09BB6` | `0x0583D24540DC8A86` |
| *(control)* `LandEdge`, both files | — | `0x17D1FE919DCC3C33` | **unchanged** |
| *(control)* `LandInterior`, both files | — | `0x228E6C047D7792EF` | **unchanged** |

Stage-level and pipeline-level constants for the same layer agree exactly (HillsL1, HillsL2,
Walkable), confirming the change propagated consistently through the stage hierarchy. `Stairs`
moved because `Stairs ⊆ HillsL1`. Full EditMode suite green after re-anchoring (user-confirmed,
2026-08-20).

**Visual smoke test.** Performed on `Default_MapPreset` at the three reference seeds:
(a) baseline silhouettes unchanged, only the hills distribution moves; (b) `HillsL2` isolated —
peaks coherent, no corner bias; (c) cross-check against the `Height` overlay — coherent;
(d) seed variation — peak extent visibly comparable across seeds, which is the batch's objective.

## W-aux.f — Height ceiling de-saturation
Date: 2026-08-20

**Cause.** `Stage_BaseTerrain2D` centred the height perturbation on the mask value, so the
island core clipped against 1.0 and lost all relief information. Diagnosed in W-aux.e,
fixed here by normalizing with `(1 + terrainAmp/2)`.

**Code changed.** `Stage_BaseTerrain2D` (1 site), `BaseTerrainStage_Configurable` (2 sites,
one per shape branch), `PCGMapTilemapVisualization.LogHeightHistogram` (1 site, the probe's
shaping-chain re-derivation). `waterThreshold01` recalibrated at 6 entry points (see
`CURRENT_STATE.md`). Test fixtures in `StageBaseTerrain2DTests` (Rectangle, Custom) changed
from hardcoded literals to `MapTunables2D.Default.waterThreshold01`;
`MapGenerationPresetTests` L62 re-pinned and its remap-arithmetic test now sets its own
threshold explicitly.

**Golden break.** Intentional. Land topology unaffected; every re-anchored constant depends
on the *value* of Height.

| File | Constant | before | after |
|---|---|---|---|
| `MapPipelineRunner2DGoldenF3Tests` | HillsL1 | `0xD8B3DCF4A4AC3BA0` | `0xCB0433856C6A4A3B` |
| `MapPipelineRunner2DGoldenF3Tests` | HillsL2 | `0x29F3B1EA4B818E4F` | `0xA6E4DF1C6BE62012` |
| `MapPipelineRunner2DGoldenF5Tests` | Vegetation | `0x7929C1150266E4B5` | `0x7466D4574597051C` |
| `MapPipelineRunner2DGoldenF6Tests` | Walkable | `0xA9A213FFB5842CF7` | `0x1B6B5A207F0961FA` |
| `MapPipelineRunner2DGoldenF6Tests` | Stairs | `0x678993F8298D975F` | `0x169920A412C17B67` |
| `MapPipelineRunner2DGoldenLTests` | FlowAccumulation | `0xD549F3F32D57C771` | `0xFF413C94785FCEAC` |
| `MapPipelineRunner2DGoldenLTests` | Rivers | `0x7BE94E82265A2FEA` | `0xA14DDE84505F6876` |
| `MapPipelineRunner2DGoldenLMTests` | FlowAccumulation | `0xD549F3F32D57C771` | `0xFF413C94785FCEAC` |
| `MapPipelineRunner2DGoldenLMTests` | Moisture | `0x0A2EFAAF55D33A97` | `0x4A046696491A7B1C` |
| `MapPipelineRunner2DGoldenLMTests` | Temperature | `0x4A10E758A2C6AD88` | `0xBFB50453C73FF496` |
| `MapPipelineRunner2DGoldenLMTests` | Biome | `0x0051483ABC36882A` | `0x4651014815F02263` |
| `MapPipelineRunner2DGoldenLMTests` | Rivers | `0x7BE94E82265A2FEA` | `0xA14DDE84505F6876` |
| `MapPipelineRunner2DGoldenMTests` | Temperature | `0xB21849253CD4A4A5` | `0x4AC0E124479485A9` |
| `MapPipelineRunner2DGoldenMTests` | Biome | `0x83F2BC89009F7C13` | `0xA7E6C1ECCB9C9AB3` |
| `MapPipelineRunner2DGoldenM2Tests` | Temperature | `0xB21849253CD4A4A5` | `0x4AC0E124479485A9` |
| `MapPipelineRunner2DGoldenM2Tests` | Biome | `0x83F2BC89009F7C13` | `0xA7E6C1ECCB9C9AB3` |
| `MapPipelineRunner2DGoldenM2bTests` | BiomeRegionId | `0x6CAE7B67362E5D3D` | `0x7B6642295E08D0CD` |
| `MapPipelineRunner2DGoldenM2bTests` | Temperature (cross-check) | `0xB21849253CD4A4A5` | `0x4AC0E124479485A9` |
| `MapPipelineRunner2DGoldenM2bTests` | Biome (cross-check) | `0x83F2BC89009F7C13` | `0xA7E6C1ECCB9C9AB3` |
| `StageBiome2DTests` | Temperature | `0x6D4398BDE2385AF8` | `0x2BD9F557217BC216` |
| `StageBiome2DTests` | Biome | `0xF20A7D056CEB37F3` | `0x25FC55783B618FF3` |
| `StageHills2DTests` | HillsL1 | `0xD8B3DCF4A4AC3BA0` | `0xCB0433856C6A4A3B` *(superseded by W-aux.g)* |
| `StageHills2DTests` | HillsL2 | `0x29F3B1EA4B818E4F` | `0xA6E4DF1C6BE62012` *(superseded by W-aux.g)* |
| `StageHydrology2DTests` | FlowAccumulation | `0xD549F3F32D57C771` | `0xFF413C94785FCEAC` |
| `StageHydrology2DTests` | Rivers | `0x7BE94E82265A2FEA` | `0xA14DDE84505F6876` |
| `StageTraversal2DTests` | Walkable | `0xB726EAA2F984C49B` | `0x3C9A669DF4449546` |
| `StageTraversal2DTests` | Stairs | `0x74183135BE3C8913` | `0xED7D577500BFB901` |
| `StageVegetation2DTests` | Vegetation (Legacy) | `0xE7876A1519EC45D3` | `0x6CDCB0E869BB070F` |
| `StageVegetation2DTests` | Vegetation (M2a) | `0x6AB1192251196B17` | `0x6D433B1023A09BB6` |

Stage-level and pipeline-level constants for the same layer agree exactly (HillsL1/L2,
Temperature, Biome, Rivers, FlowAccumulation), confirming the change propagated
consistently through the stage hierarchy.

**Preset reference goldens.** `Default_MapPreset`, res 256 — the `Height` hashes captured
in W-aux.e (`196AF8D87C1D19EC` / `58707DC13667740C` / `8067C0763C948648` for seeds
56 / 8 / 243) are superseded. New values were not captured in this batch.

## W-aux.e — Threshold-mapping audit (measurement batch, no code change)
Date: 2026-08-19

> **Forward pointer (added at application time, 2026-08-20).** The defect diagnosed below
> was fixed in W-aux.f; see the entry above. This entry is retained as the measurement
> record that produced the diagnosis, not as a description of current behaviour.

**No core code, tunable, contract or golden changed.** An audit that asked whether
`Stage_Hills2D` and `Stage_BaseTerrain2D` carried the same defect W-aux.d fixed in
vegetation. Answer: neither, and something worse sits upstream of both.

Instrument: `LogHeightHistogram()` on `PCGMapTilemapVisualization` (+ Inspector button),
adapter-side, temporary. It re-derives the BaseTerrain shaping chain from the preset's
effective tunables and reports a cell-by-cell mismatch count against the exported `Height`
field; **0 mismatches, maxAbsDiff 0, at all three seeds**, so its attribution is
measurement rather than reading of code.

Measured, res 256, seeds 56 / 8 / 243, preset `Default_MapPreset`
(wt 0.472, pow 1.3, thL1_eff 0.69376, thL2_eff 0.892816, blend 0.35, terrain amp 0.22):

| | 56 | 8 | 243 |
|---|---|---|---|
| `Height == 1.0` exactly, % of `Land` | 11.72 | 11.62 | 3.74 |
| attributed to pre-quantization `saturate` clip | 100% | 100% | 100% |
| band `Height >= thL2`, % of `Land` | 32.41 | 33.10 | 17.60 |
| cut realizing 15% / 30% of `Land` | 0.9844 / 0.9092 | 0.9814 / 0.9063 | 0.9111 / 0.8418 |
| `Land` % at pow 1.3 → 1.0 → 0.75 → 1.5 | 33.87 / 38.48 / 42.60 / 31.53 | 34.16 / 38.87 / 44.04 / 31.49 | 30.50 / 35.54 / 41.25 / 27.79 |

**Verdicts.**
- `waterThreshold01` — **feature.** Nothing presents it as a fraction; it is a coordinate,
  and `pow` is a documented reshaper whose purpose is to move mass. The coupling measured
  above is the expected behaviour of that pair, and `Land %` is already exported for
  calibration.
- Height formula in `Stage_BaseTerrain2D` — **defect.** `h01 = mask01 + (n − 0.5)·amp·mask01`
  centres the perturbation **on the mask value**, so in the island core (`mask01 = 1`) every
  sample with `n > 0.5` overflows and is clipped to exactly 1.0. The atom's size is the core
  area — a silhouette/warp property that varies by seed — not a property of relief.
- `Stage_Hills2D` — **inherited defect; classifier exonerated.** It implements its contract
  faithfully. The declared 15–30% peak window is unachievable and drifts 8–15 points across
  seeds because the field's ceiling is degenerate: with 11.6–11.7% of `Land` tied at 1.0
  (seeds 56, 8), **no threshold can select a peak fraction below ~11.6%** — the tie is taken
  whole or not at all.

**Two side findings, recorded so nobody re-derives them.**
- Fixing the `Noise.GetFractalNoise` normalization (`amplitudeSum` accumulated after
  `amplitude *= persistence`; ÷0.875 instead of ÷1.75 at 3 octaves) would **not** shrink the
  atom: it scales `|n − 0.5|` but not its sign, and the clip discards magnitude. Only
  `P(n > 0.5)` in the core matters. The normalization remains separate debt.
- The reference preset's `heightRemapCurve` (two linear nodes) is **functionally identity**:
  the sweep shows spline-on and spline-off producing identical `Land` and `HillsL2` at every
  seed, yet `ScalarSpline.IsIdentity` reports `false` (conservative flag after
  `FromAnimationCurve` sampling). Harmless — costs one pass of `Evaluate` per cell.
- `Height.min` = 0.0944 at all three seeds is the W-aux.b sea floor,
  `(0.35 − 0.15) · 0.472`, not noise. Identical minima across seeds are expected.

Options for the follow-up batch were costed, not implemented. Decision recorded 2026-08-19:
**option A** (reformulate the perturbation so the core has headroom) proceeds to design.
Rejected: quantile-cut on Hills (cannot split the 1.0 tie without arbitrary, spatially
biased tie-breaking — *ineffective*); fBm normalization fix as a remedy for this defect
(*ineffective*, see above); declaring the plateaus a feature (*expressiveness*).

## W-aux.d — Vegetation quantile mapping
Date: 2026-08-19

**Golden re-anchor, intended.** `Stage_Vegetation2D` replaces the absolute acceptance
threshold `1 - vegetationDensity` with a global quantile cut over the eligible
population. The noise field is untouched (same salt, frequency, octaves, lacunarity,
persistence, quantization); only the cut point moves, so spatial character is preserved.

Cause, measured 2026-08-19 at seeds 56 / 8 / 243, res 256 (temporary probe): the fBm
field occupies roughly `[0.28, 0.77]` over the eligible population with ~71% of its mass
in a 0.20-wide window, at every seed tested. Absolute thresholds above ~0.77 accepted
zero cells, so low-density biomes were unreachable by construction — not
under-vegetated, impossible. This also explains why W-aux.c block 3 unlocked 6120 peak
cells (5642 Tundra) and produced zero additional Tundra vegetation: the failure was in
value mapping, not spatial grain.

| golden (64×64, seed 12345) | before | after |
|---|---|---|
| `Vegetation` legacy path | `0xE7876A1519EC45D3` | `0xE7876A1519EC45D3` (unchanged) |
| `Vegetation` biome path | `0x5B1DB3468075FFDC` | `0x6AB1192251196B17` |

Measured effect, res 256, before → after (before figures are seed 56 only; the
pre-change pipeline was not re-run at seeds 8 and 243):

| | seed 56 | seed 8 | seed 243 |
|---|---|---|---|
| `Vegetation` count | 1893 → 4127 | — → 4079 | — → 4506 |
| `Vegetation` % of map | 2.89 → 6.30 | — → 6.22 | — → 6.88 |
| `pctOfEligible` | 9.12 → 19.88 | — → 20.17 | — → 25.74 |
| Tundra `pctOfBiome` | 0.00 → 2.18 | — → 7.39 | — → 10.48 |
| Shrubland `pctOfBiome` | 0.26 → 24.90 | — → 21.98 | — → 24.09 |
| biomes with vegetation | 4 → 6 | — → 5 | — → 6 |

Tundra moving from a hard zero at every seed to a seed-dependent 2–10% is the headline:
the biome now responds to generation instead of being unreachable.

`M2a_CoverageMonotonicity_DenseBiomesExceedSparseBiomes` removed; replaced by
`M2a_QuantileCut_IsExact_Nested_AndAboveNominal`. Contract M2a-9 reformulated in the
stage header and in `map-pipeline-by-layers-ssot.md`.

`BiomeTable` densities were deliberately **not** recalibrated in this batch: the
quantile mapping changes what the numbers mean, and recalibration should follow
measurement, not precede it.

> **Note (added at application time, 2026-08-20).** Both vegetation goldens listed above
> were re-anchored again by W-aux.f (`Height` value change): legacy
> `0xE7876A1519EC45D3` → `0x6CDCB0E869BB070F`, biome `0x6AB1192251196B17` →
> `0x6D433B1023A09BB6`. The mapping change recorded here is unaffected.

## X1.a — Preset diagnostics (authoring track)
Date: 2026-08-19

First phase of the authoring track. Editor-only, golden-neutral, no core runtime change.

**New:** `MapGenerationPresetDiagnostics` — pure `preset → List<PresetFinding>` with six
deterministic rules (degenerate falloff, invisible mid-water band, inert hills noise,
clamp-saturation plateau, Hot-band unreachability, sub-step vegetation densities). Every
finding is labeled `measured` or `inferred`; measured findings name their backing run.

**New:** filtered preset-to-preset JSON diff, reusing the round-trip test's exclusion
criterion (`asset`, `stageTogglesNote`, `derived`).

**Modified:** `MapGenerationPresetWizard` — diagnostics panel, compare-preset slot, diff
panel, scrollable output region, and a console dump for copy-paste. The W.b `HelpBox`
is retained: W.b has not closed, so the declared gap is still true.

**Gate:** `MapGenerationPresetDiagnosticsTests`, 10 tests, green.

Rationale for the pure-class split: an `EditorWindow` is expensive to test and a
diagnostics rule is trivial to test. Same separation already proven by
`MapGenerationPresetJsonImporter`.

Rationale for the labeling rule: the measured density→coverage curve (0.25 → 0.26%
coverage) demonstrates that intuition about this pipeline's parameters is unreliable by
orders of magnitude. Tooling that emits confident wrong advice is worse than tooling that
stays silent.

> **Note (added at application time, 2026-08-20).** The measured backing of `R4`
> (clamp-saturation plateau) and `R6` (sub-step vegetation densities) predates W-aux.d and
> W-aux.f. `R4`'s subject — the `Height == 1.0` atom — no longer exists, and `R6`'s
> density→coverage curve was measured under the pre-quantile mapping. Both rules still
> compute from preset fields as specified; their *named runs* are now historical. Re-basing
> the rule texts is not part of this documentation session.

## W-aux.c (block 1) — Calibration instrumentation + `Default` recalibration
Date: 2026-08-19

**Instrumentation (additive, diagnostics-only).** `MapStatsExporter2D` gained three
sections and a second `ToJson` overload taking the run's effective `waterThreshold01`.
The single-argument overload is preserved and reports the new sections as
`"present": false`.

- `landHeightHistogram` — 10 equal buckets over `[waterThreshold01, 1.0]` restricted to
  `Land`, plus `underThreshold` and an `exactlyOne` counter (exact `h == 1f`).
- `biomeByBand` — 13 biomes x {plain, hillsL1, hillsL2}, plus band totals. Bands are
  disjoint (`L2 ? 2 : L1 ? 1 : 0`), verified against the run: plain 7343 + L1 7755 +
  L2 7097 = Land 22195.
- `vegetationEligibility` — the funnel `LandInterior -> minus HillsL2 -> minus
  zero-density biomes -> vegetated`, mirroring the vegetation stage's policy as
  implemented at this date.

Rationale: `waterThreshold01` is passed in rather than added to `MapDataExport`. The
export contract carries data, not tunables; widening it to serve a diagnostic would
change a surface consumed by adapters and tests. Call site
(`PCGMapTilemapVisualization.LogMapStats`) resolves `preset != null ? preset.waterThreshold01
: waterThreshold01`, the same resolution it already performs for dirty tracking.

**Golden-neutral by construction.** The exporter is button-driven and outside the rebuild
path; `MapPipelineRunner2DGoldenM2Tests` builds from `MapTunables2D.Default` and never
reads a preset. Confirmed by clean compile + EditMode Run All green after the change.

**`Default_MapPreset` recalibrated.** Values changed to break the height plateau
diagnosed on 2026-08-19: `islandSmoothFrom01` 0.40 -> 0, `islandSmoothTo01` 0.70 -> 1.0,
`islandRadius01` 0.34 -> 0.42, `islandAspectRatio` 1.0 -> 1.45, `warpAmplitude01` 0 -> 0.46,
`heightRedistributionExponent` 0.9 -> 1.3, `hillsL1_fraction` 0.34 -> 0.42,
`hillsL2_fraction` 0.38 -> 0.62, `hillsNoiseBlend` 0 -> 0.35, terrain noise
Perlin f8/o4 -> Simplex f4/o5 (amplitude 0.22 unchanged), `baseTemperature` 0.70 -> 0.82,
`lapseRate` 0.50 -> 0.62, `coastalMoistureBonus` 0.30 -> 0.40, `coastDecayRate` 0.55 -> 0.40,
`moistureNoiseAmplitude` 0.30 -> 0.38.

**Measured outcome (not a golden).** seed 56, res 256, hydrology ON:

| | before (2026-08-19 pre-fix) | after |
|---|---|---|
| `Land` | 19714 (30.08%) | 22195 (33.87%) |
| `HillsL2` % of Land | 63.2% | **32.0%** |
| Land cells at exactly 1.0 | not instrumented | **2601 (11.72% of Land)** |
| `Vegetation` | 156 (0.24%) | **1887 (2.88%)** |
| biomes non-zero | 9 | 10 (`Grassland` appears, 12 cells) |
| `Height` mean | 0.382685 | 0.398682 |

**Finding recorded: the plateau changed cause, and one DoD criterion is unreachable in
this batch.** `islandSmoothFrom01 = 0` removed the geometric plateau — histogram buckets
0-8 are flat at 7.4%-9.6%, as a smooth dome predicts. The residual 11.72% at exactly 1.0
is *clamp saturation*: `h01 = mask01 * (1 + (n - 0.5) * terrainAmp)` with
`terrainAmp = 0.22` reaches a 1.11x multiplier, so any cell with `mask01 >= ~0.90`
can exceed 1.0 and be clipped. Predicted ~11-12%, measured 11.72%.

Consequence: **no monotone height remap can break it.** `heightRedistributionExponent`,
`heightRemapCurve` and `heightQuantSteps` all apply after the clamp and all satisfy
`f(1) = 1`; a set of cells that already collapsed to one value cannot be re-separated by
redistributing below it. Lowering `terrainAmp` reduces saturation only by reducing relief.
The only lever that removes the ceiling instead of redistributing under it is the deferred
`heightScale` change (`h01 = mask01 * heightScale * (1 + noise)`), which is a core change
in two stages and breaks all base-terrain goldens.

Recorded per DoD: criterion "< 5% of land at exactly 1.0" **not met, 11.72% measured**;
failing lever identified as height composition, not preset tuning.

**Reference goldens for the recalibrated `Default`** (res 256, seed 56 — a calibration
reference, not a gate; no test consumes these):
`Land=E2AA0E2C0DF77A50 LandCore=F532044FA5F8CA17 Rivers=0207A6D3D8571A71
Lakes=4AE4FA4CE128DE82 Height=196AF8D87C1D19EC CoastDist=D42E6A25948E95BA
Temperature=2A03BEBEFF59EE4A Moisture=40B88763F80C4851 Biome=9C63E816DF9FD0CA
FlowAccum=782B1DC3502E64A0`

Note: these do **not** substitute for the Phase W §3 reserved slot — that slot was for the
W.a golden at res **64** with the pre-W-aux.b preset, and these hashes are res 256 with a
different preset. **The §3 slot was closed as irrecoverable on 2026-08-21**; see the
"Reserved slot CLOSED as irrecoverable" note in the W-aux.b entry below.

- No new subsystem SSoTs created. No authority decisions changed.
- No governed contract changed: `MapStatsExporter2D` is an inspection surface, not a
  contract-bearing stage.

> **Superseded in part (W-aux.f, 2026-08-20).** The clamp-saturation finding recorded here
> was the diagnosis that led to W-aux.e and was resolved in W-aux.f; the height-composition
> ceiling no longer exists. `Default_MapPreset.waterThreshold01` moved 0.472 → 0.412119 in
> W-aux.f, and the `Height` reference hash above is superseded and not replaced. The rest of
> the recalibration recorded here is still in force, with `hillsL2_fraction` subsequently
> raised 0.62 → 0.65 (W-aux.c block 3).

## W-aux.b — Submarine relief calibration reference
Date: 2026-08-18

**Not a golden.** A calibration reference: a measured before/after for the sea-floor
relief feature, recorded so preset tuning has a concrete anchor. Nothing gates on these
numbers and no test depends on them.

**`Showcase` @256, seed 56.**
Preset delta: `seaFloorLevel01` 0 → 0.35, `seaFloorAmplitude01` 0 → 0.30,
`shallowWaterDepth01` 0.451 → 0.10, `midWaterDepth01` 0.5 → 0.25.

| | before | after |
|---|---|---|
| `Height` min / mean | 0.000000 / 0.256090 | **0.094400** / 0.356716 |
| `Temperature` mean | 0.672280 | 0.632699 |
| `ShallowWater` | 10369 | **2403** |
| `MidWater` | 36535 | **6923** |
| `Walkable` | 22362 | **14396** |
| `Lakes` | 0 | **3** |
| `Land` / `DeepWater` | 18632 / 46676 | **unchanged** |
| biome histogram, regions, `Rivers`, `Vegetation`, `CoastDist`, `Moisture` | — | **unchanged** |

Hashes — changed: `Height` 32CB838DDC298004 → **6D8513305CF99AC7**,
`Temperature` 61BF70B55239C0DA → **1B4319236AFBB742**,
`Lakes` B339AEBFA674B70A → **8CEDA6FE410EAD3A**.
Unchanged: `Land` 2EEF25DF82E57272, `LandCore` C0B270013ED10899,
`Rivers` BFBD65E0BB1E9A64, `CoastDist` F6B12A858AABD756,
`Moisture` F6DFB143F1D93988, `Biome` FE2D916270CF8A9A,
`FlowAccum` EA1FFB799E4BFC27.

Arithmetic cross-checks that close exactly:
`Walkable = Land + ShallowWater − HillsL2` → 18632 + 2403 − 6639 = 14396 ✓
(before: 18632 + 10369 − 6639 = 22362 ✓).
`Height.min` = (0.35 − 0.15) · 0.472 = 0.0944 ✓.

### Caveat on reproducibility
The `Showcase` `MapGenerationPreset` asset is **not present in the package tree** as
captured 2026-08-18 (`Runtime/PCG/Samples/Presets/` contains `Default.asset` and
`WarpTest.asset` only). Until that asset is committed under a confirmed name and path,
these numbers cannot be reproduced from the repository alone.

### Reserved slot CLOSED as irrecoverable (user decision, 2026-08-21)
The Phase W.a world-scale console golden (seed 56, 64×64, world preset) **was never
recorded and will not be**. The run happened on 2026-08-09 and was smoke-validated
visually; its ten hashes existed only in that session's console and are in no governed
file, test constant or captured log.

Re-running the capture cannot fill this slot, for two independent reasons:

1. **The pipeline is no longer the one that produced those values.** W-aux.b (submarine
   relief), W-aux.d (vegetation quantile mapping), W-aux.f (`waterThreshold01`
   0.472 → 0.412119, which moves `Land` and therefore every field derived from it),
   W-aux.g (Hills area-quantile window) and W.b all landed afterwards. Any capture taken
   now would be a different measurement wearing a 2026-08-09 label.
2. **The input is missing.** The `Showcase` world preset asset is not in the package tree
   — re-verified against the directory listing on 2026-08-21: `Runtime/PCG/Samples/Presets/`
   holds `Default.asset` and `WarpTest.asset` only.

The slot is therefore closed rather than left open. `Phase_W_Pending_Doc_Updates.md` §3 is
closed with it and the queue is archived. A world-scale reference capture remains worth
taking against the *current* pipeline — the `logGoldenHashes` toggle on
`PCGMapTilemapVisualization` still emits the ten-hash line — but it would be a new entry
with today's date, not this one.


## Phase N6 — Noise Preview Visualization
Date: 2026-04-09

### What changed
- **Scalar overlay system on `PCGMapTilemapVisualization` replaced with Texture2D +
  SpriteRenderer approach.** Two independent overlay slots replace the single-slot heatmap
  tilemap + per-cell tint system. Each overlay renders as a `Texture2D` displayed via a
  child `SpriteRenderer`, aligned pixel-to-cell with the base tilemap.
- **New `ScalarOverlaySource` enum** with 7 data sources:
  - Pipeline fields: `Height`, `CoastDist`, `Moisture` (read from `MapContext2D`).
  - Noise previews: `TerrainNoise`, `WarpNoiseX`, `WarpNoiseY`, `HillsNoise` (computed
    on-demand via `MapNoiseBridge2D.FillNoise01` with exact stage-matching salts).
  - Gap in numbering (3–9) reserves space for future Phase M pipeline fields.
- **New `ScalarOverlayRenderer` helper class** manages the child GameObject, SpriteRenderer,
  Texture2D, Sprite, and Color32 buffer for one overlay. `FilterMode.Point` for crisp cell
  edges. `HideFlags.DontSave | HideFlags.NotEditable` prevents scene serialization clutter.
  Alignment reads `tilemap.layoutGrid.cellSize` and scales the sprite transform.
- **Two overlay slots** in the Inspector, each with: enable toggle, `ScalarOverlaySource`
  dropdown, min/max range, color low/high ramp, and alpha slider. Auto-applies sensible
  min/max defaults when the source changes (CoastDist: −1 to 20; all others: 0 to 1).
- **Performance improvement:** one `tex.Apply()` per overlay per rebuild replaces 65,536
  `SetTile()` calls at 256×256 resolution. This is a bulk memory upload vs. N² individual
  Unity API calls.
- **Noise preview salts match governed stages exactly:**
  `TerrainNoise = 0xF2A10001u`, `WarpNoiseX = 0xF2A20002u`, `WarpNoiseY = 0xF2A30003u`,
  `HillsNoise = 0xF3D50001u`. Noise settings read from resolved `MapTunables2D`, guaranteeing
  the preview shows the exact same noise the pipeline consumed.
- **Legacy overlay paths fully removed:** `ApplyScalarOverlay`, `ApplyScalarHeatmapTilemap`,
  `ApplyScalarOverlayTint`, `ResetTintColors`, `SetHeatmapRendererAlpha`,
  `ApplyOverlayFieldDefaults`, `HeatmapPaletteSteps`, `_overlayWasApplied`.
- **Custom Editor updated** with two conditional overlay sections (fields expand on enable).

### Serialization break
Fields removed from `PCGMapTilemapVisualization`: `enableScalarOverlay`, `overlayField`
(MapFieldId), `overlayMin`, `overlayMax`, `overlayColorLow`, `overlayColorHigh`,
`scalarHeatmapTilemap`, `heatmapAlpha`. New overlay fields start disabled with defaults.
Sample-side only — no runtime contract impact.

### Golden impact
No golden impact. No pipeline stages modified. No `MapLayerId` or `MapFieldId` changes.
Pure adapter/visualization change.

### New files
- `ScalarOverlaySource.cs` — `Runtime/PCG/Adapters/Tilemap/` (enum, 58 lines).
- `ScalarOverlayRenderer.cs` — `Runtime/PCG/Adapters/Tilemap/` (helper class, 210 lines).

### Modified files
- `PCGMapTilemapVisualization.cs` — overlay system replaced (net +83 lines: 972 from 889).
- `PCGMapTilemapVisualizationEditor.cs` — overlay Inspector sections updated (269 from 249).

### No new MapLayerId or MapFieldId.


## Phase N5.e — Hills Threshold UX Remap
Date: 2026-04-08

### What changed
- **Hills threshold sliders reparameterized from raw Height [0,1] to relative fractions [0,1].**
  `hillsL1` and `hillsL2` on `MapTunables2D` now express relative position within the
  available land height range, rather than absolute height values.
  - `hillsL1` [0,1]: fraction of [waterThreshold, 1.0]. Effective threshold =
    `waterThreshold + hillsL1 × (1 − waterThreshold)`.
  - `hillsL2` [0,1]: fraction of [L1_effective, 1.0]. Effective threshold =
    `L1_effective + hillsL2 × (1 − L1_effective)`.
  - L2 ≥ L1 is guaranteed by construction (L2 starts above L1_effective); no explicit
    clamping needed.
- **Remap computed in `MapTunables2D` constructor.** `Stage_Hills2D` unchanged — it reads
  the effective raw thresholds exactly as before. The remap is a pure input-side transform.
- **New defaults:** `hillsL1 = 0.30`, `hillsL2 = 0.43`. At the default `waterThreshold = 0.50`,
  effective thresholds are ≈ 0.65 / 0.8005, closely matching the prior absolute defaults.
- **`MapGenerationPreset` updated** with renamed fields (`hillsL1`, `hillsL2`). `ToTunables()`
  passes the relative values to `MapTunables2D`, which computes the remap.
- **Serialization break:** `MapGenerationPreset` and all visualization components carry
  renamed fields (from `hillsThresholdL1`/`hillsThresholdL2` to `hillsL1`/`hillsL2`).
  No `FormerlySerializedAs` — this is a semantic change (relative vs. absolute), so silent
  migration would produce incorrect values. Existing preset assets must re-enter values.
- **`PCGMapVisualization` and `PCGMapCompositeVisualization`** received compile-fix field
  renames only (no new feature wiring), per the visualization maintenance policy. Lantern
  and composite remain frozen at N5.d feature set.
- **`PCGMapTilemapVisualization` and `PCGMapTilemapVisualizationEditor`** updated with
  renamed fields and relative-fraction semantics.

### Golden impact
Golden break for F3, F6, and StageHills2D tests (new default effective thresholds differ
from prior absolute defaults). Re-locked. F4, F5, G pipeline goldens unchanged.

### Test additions
- `StageHills2DTests.cs`: 5 new remap tests —
  `N5e_RelativeL1_MapsToExpectedEffective`,
  `N5e_RelativeL2_MapsToExpectedEffective`,
  `N5e_L2AlwaysAboveL1_ByConstruction`,
  `N5e_ZeroFractions_MapToWaterThreshold`,
  `N5e_OneFractions_MapToOne`.
- `MapGenerationPresetTests.cs`: 4 new/updated tests for relative-fraction defaults and
  forwarding. Old L2-below-L1 clamping test removed (impossible by construction).

### Modified files
- `MapTunables2D.cs` — remap logic in constructor; fields renamed to `hillsL1`/`hillsL2`.
- `MapGenerationPreset.cs` — field rename + `ToTunables()` updated.
- `PCGMapVisualization.cs` — compile-fix rename only.
- `PCGMapCompositeVisualization.cs` — compile-fix rename only.
- `PCGMapTilemapVisualization.cs` — field rename + relative-fraction semantics.
- `PCGMapTilemapVisualizationEditor.cs` — field rename.
- `StageHills2DTests.cs` — 5 new remap tests.
- `StageBaseTerrain2DTests.cs` — updated for new effective defaults.
- `MapGenerationPresetTests.cs` — 4 new/updated tests; L2-below-L1 test removed.
- `MapPipelineRunner2DGoldenF3Tests.cs` — golden re-locked.
- `MapPipelineRunner2DGoldenF6Tests.cs` — golden re-locked.

### No new MapLayerId or MapFieldId.

### Authority
- `MapTunables2D` is runtime implementation truth (remap logic lives here).
- `Stage_Hills2D.cs` is runtime implementation truth (unchanged by N5.e).
- Visualization consumers are sample-side only.

## Phase N5.d — Hills Noise Modulation
Date: 2026-04-08

### What changed
- **`hillsNoiseBlend` tunable on `MapTunables2D`.** Float [0,1], default 0.0. Controls
  per-cell noise modulation of hill classification thresholds. 0.0 = pure height-threshold
  (F3b behavior, golden-safe). > 0 = thresholds shift by `blend * (noise - 0.5) * 0.30`,
  producing organic hill boundaries that loosely follow height but with irregular edges.
  Both thresholds (L1 and L2) shift by the same offset, preserving the L1–L2 gap and all
  invariants (HillsL1 ∩ HillsL2 == ∅, both ⊆ Land).
- **`hillsNoise` field on `MapTunables2D`.** `TerrainNoiseSettings` struct configuring the
  noise algorithm for hill threshold modulation. Default `DefaultHills` (Perlin, freq 6,
  oct 2). The `amplitude` field is ignored — modulation depth is controlled by
  `hillsNoiseBlend`. Default-struct check: frequency=0 maps to `DefaultHills`.
- **`TerrainNoiseSettings.DefaultHills` static property added.** Perlin, frequency 6,
  octaves 2, lacunarity 2, persistence 0.5, amplitude 1.0, Standard fractal mode.
  Medium-scale organic variation suitable for hill boundary modulation.
- **`Stage_Hills2D` modified.** When `hillsNoiseBlend > 0`, fills a noise array via
  `MapNoiseBridge2D.FillNoise01` (salt `0xF3D50001u`, `Allocator.Temp`) and offsets both
  effective thresholds per cell. When `blend == 0`, no allocation, no noise fill — identical
  code path to pre-N5.d. Zero ctx.Rng consumption. Doc comment updated to note optional
  coordinate-hashed noise.
- **`ModulationRange = 0.30f` constant** in `Stage_Hills2D`. At blend=1.0, thresholds shift
  by ±0.15 in height-space. Fixed for now; can be exposed as a tunable later if needed.
- **`MapGenerationPreset` extended** with `hillsNoiseBlend` (float), `hillsNoiseSettings`
  (TerrainNoiseSettings, DefaultHills), and `hillsNoiseAsset` (NoiseSettingsAsset, nullable).
  `ToTunables()` resolves asset → inline struct following the N5.b override-at-resolve pattern.
  Hills (F3b) header updated to include blend slider. New Hills Noise (N5.d) header added
  for noise struct.
- **All three visualization Inspectors updated** (`PCGMapVisualization`,
  `PCGMapCompositeVisualization`, `PCGMapTilemapVisualization`): `hillsNoiseBlend` field,
  `hillsNoiseAsset` + `hillsNoiseSettings` fields, `ResolveHillsNoise()` helper,
  dirty-tracking cache + comparison, tunables construction wiring.
- **`PCGMapTilemapVisualizationEditor` updated** with `hillsNoiseBlend`, `hillsNoiseAsset`,
  `hillsNoiseSettings` serialized properties and Inspector drawing.

### Golden impact
No golden break at defaults. `hillsNoiseBlend = 0.0` (default) produces bit-identical
output to pre-N5.d. All existing F3b–G pipeline golden tests pass unchanged.

### Test additions
- `StageHills2DTests.cs`: 5 new tests — `N5d_Blend0_MatchesPreN5dGoldens`,
  `N5d_BlendPositive_IsDeterministic`, `N5d_BlendPositive_DiffersFromBlend0`,
  `N5d_BlendPositive_Invariants_Hold`, `N5d_BlendPositive_SeedVariation`.
- `MapGenerationPresetTests.cs`: 8 new tests — `DefaultValues_HillsNoiseBlend_IsZero`,
  `DefaultValues_HillsNoiseSettings_MatchDefaultHills`, `DefaultValues_HillsNoiseAsset_IsNull`,
  `ToTunables_HillsNoiseBlend_IsForwardedCorrectly`,
  `ToTunables_HillsNoiseSettings_AreForwardedCorrectly`,
  `ToTunables_DefaultPreset_HillsNoiseMatchesDefault`,
  `ToTunables_WithHillsNoiseAsset_ReadsFromAsset`,
  `ToTunables_NullHillsNoiseAsset_ReadsInlineSettings`.

### No new MapLayerId or MapFieldId.

### Authority
- `Stage_Hills2D.cs` is runtime implementation truth.
- `MapTunables2D` is runtime implementation truth.
- `TerrainNoiseSettings` is runtime implementation truth.
- Visualization consumers are sample-side only.

## Phase N5.c — Extended Noise Palette + Ridged Multifractal
Date: 2026-04-08

### What changed
- **Worley noise parameterized dispatch.** The `TerrainNoiseType.Worley` enum entry is now
  a parameterized family. `WorleyDistanceMetric` (Euclidean, SmoothEuclidean, Chebyshev) ×
  `WorleyFunction` (F1, F2, F2MinusF1, CellAsIslands) = 12 generic `Voronoi2D<>` instantiations
  dispatched via `MapNoiseBridge2D.FillWorleyNoise01` (flat switch on `metric * 4 + function`).
  No new `TerrainNoiseType` enum entries were added. Default (Euclidean + F1) produces
  bit-identical output to the pre-N5.c hardcoded Worley case.
- **`FractalMode` enum migrated** from `Islands.PCG.Layout.Maps` (TerrainNoiseSettings.cs) to
  the `Islands` namespace (Noise.cs). This is a noise-runtime concept consumed by
  `Noise.Settings`. All consumers updated with `using Islands;`.
- **`Noise.Settings` extended** with 3 new fields:
  - `FractalMode fractalMode` (default Standard = 0, zero-init safe).
  - `float ridgedOffset` (default 1.0, Musgrave canonical).
  - `float ridgedGain` (default 2.0, Musgrave canonical).
  `Settings.Default` updated with explicit defaults.
- **`Noise.GetFractalNoise<N>()` modified.** Early-return branch when `fractalMode == Ridged`
  delegates to new private `GetRidgedFractalNoise<N>()`. Standard path is unchanged —
  no code difference for `FractalMode.Standard`.
- **`GetRidgedFractalNoise<N>()` implemented** (~35 lines). Musgrave ridged multifractal:
  `signal = (offset - |noise|)^2` with inter-octave feedback `weight = clamp(signal * gain, 0, 1)`.
  Returns `Sample4` with `.v` only (derivatives zero — abs() breaks continuity).
  Applies to all `INoise` types (Perlin, Simplex, Value, all Worley variants).
- **`MapNoiseBridge2D.FillNoise01`** populates the 3 new `Noise.Settings` fields from
  `TerrainNoiseSettings`. Worley case delegates to `FillWorleyNoise01`. `FillNoise01Core`
  is unchanged (ridged branching happens inside `Noise.GetFractalNoise`).
  `FillSimplexPerlin01` (F3 legacy path) is unchanged.
- **Assembly references updated:** `Islands.PCG.Editor.asmdef` and
  `Islands.PCG.Tests.EditMode.asmdef` now reference `Islands.Runtime` directly for
  `FractalMode` resolution after namespace migration.
- **`TerrainNoiseSettings.cs`** updated: `FractalMode` enum declaration removed (migrated).
  Doc comments updated from "not functional until N5.c" to "functional as of N5.c".
  `Worley` enum entry doc updated to describe parameterized family.
  All field declarations, defaults, `IEquatable`, `GetHashCode` unchanged.
- **`TerrainNoiseSettingsDrawer.cs`** updated: added `using Islands;` for `FractalMode`.
  Functional code unchanged.

### New files
- `Runtime/PCG/Tests/EditMode/Maps/MapNoiseBridge2DTests.cs` — 22 tests covering
  Worley parameterized dispatch (parity, differentiation, all 12 combos via `[Values]`),
  ridged multifractal (differs from standard, determinism, valid range, applies to all
  types), Standard mode isolation (ridged/Worley fields don't affect non-relevant paths),
  ridged edge cases (offset=0, gain=0, single octave), seed variation, and
  `FillSimplexPerlin01` legacy path stability.

### Golden impact
No golden break at defaults. `FractalMode.Standard` (zero-init) + `Euclidean` + `F1`
(zero-init) produce bit-identical output to pre-N5.c. `FillSimplexPerlin01` constructs
`Noise.Settings` without the new fields (zero-init = Standard), unchanged codepath.
All existing F3–F6/G pipeline golden tests pass.

### Serialization note
`Noise.Settings` layout changed (3 new fields). Existing scene-serialized `Noise.Settings`
instances in sample/visualization code (`NoiseVisualization`, `ProceduralSurface`) will
reset new fields to zero on deserialization. Since `FractalMode.Standard = 0` is the
default and the Standard path ignores `ridgedOffset`/`ridgedGain`, this is harmless.
Samples only need re-entering values if switching to Ridged mode.

### Known observation
Worley-family noise biases toward bright values (0.5–1.0 range) in the scalar heatmap
visualization. Cause: the `n * 0.5 + 0.5` remap in `FillNoise01Core` assumes [-1,1]
centered output, but Voronoi distances are non-negative [0,1]. Not a bug — a normalization
mismatch tracked as a potential post-N5.c follow-up (Worley-aware remap mode).

### Test additions
- `Worley_EuclideanF1_MatchesPreN5cWorleyCase`: determinism + golden parity
- `Worley_SmoothEuclideanF1_DiffersFromEuclideanF1`: metric dispatch confirmed
- `Worley_ChebyshevF1_DiffersFromEuclideanF1`: metric dispatch confirmed
- `Worley_EuclideanF2_DiffersFromEuclideanF1`: function dispatch confirmed
- `Worley_F2MinusF1_DiffersFromF1`: function dispatch confirmed
- `Worley_CellAsIslands_DiffersFromF1`: function dispatch confirmed
- `Worley_AllCombinations_ProduceValidRange` (×12): range [0,1] + non-flat for all combos
- `Ridged_Perlin_DiffersFromStandard`: ridged ≠ standard
- `Ridged_Perlin_IsDeterministic`: same seed → identical
- `Ridged_Perlin_ProducesValidRange`: [0,1] + non-flat
- `Ridged_Simplex_DiffersFromStandard`: ridged applies cross-type
- `Ridged_Worley_DiffersFromStandard`: ridged applies to Voronoi
- `Ridged_WorleyCellAsIslands_ProducesValidRange`: exotic combo validation
- `Standard_RidgedFieldValues_DoNotAffectOutput`: isolation guarantee
- `Standard_WorleyFieldValues_DoNotAffectNonWorleyOutput`: isolation guarantee
- `Ridged_OffsetZero_ProducesValidRange`: degenerate edge case
- `Ridged_GainZero_ProducesValidRange`: no-feedback edge case
- `Ridged_SingleOctave_ProducesValidRange`: no-loop edge case
- `Ridged_DifferentSeeds_ProduceDifferentOutput`: seed variation
- `FillSimplexPerlin01_UnchangedByN5c`: legacy path stability


## Phase N5.b — Noise Settings Assets
Date: 2026-04-08

### What changed
- New `NoiseSettingsAsset` ScriptableObject at `Runtime/Layout/Maps/NoiseSettingsAsset.cs`.
  `[CreateAssetMenu]` (Islands/PCG/Noise Settings). Wraps a single `TerrainNoiseSettings`
  struct. Reusable across multiple presets and visualization components.
- `MapGenerationPreset` extended with two optional `NoiseSettingsAsset` slots:
  `terrainNoiseAsset` and `warpNoiseAsset`. Override-at-resolve pattern: when assigned,
  `ToTunables()` reads from the asset; when null, reads from inline struct (backward
  compatible).
- **Serialization break:** `MapGenerationPreset` and all three visualization components
  refactored from 11 individual noise fields (`terrainNoiseType`, `terrainFrequency`, ...)
  to 2 embedded `TerrainNoiseSettings` structs (`terrainNoiseSettings`, `warpNoiseSettings`).
  Serialized field names changed — existing preset assets and scene-serialized components
  must re-enter noise values.
- `TerrainNoiseSettings` extended with 5 new fields (Phase N5.b, carried but not
  functional in noise runtime until N5.c):
  - `WorleyDistanceMetric` enum (Euclidean, SmoothEuclidean, Chebyshev) — default Euclidean.
  - `WorleyFunction` enum (F1, F2, F2MinusF1, CellAsIslands) — default F1.
  - `FractalMode` enum (Standard, Ridged) — default Standard.
  - `ridgedOffset` (float, default 1.0) — ridged multifractal offset parameter.
  - `ridgedGain` (float, default 2.0) — ridged multifractal gain parameter.
- `IEquatable<TerrainNoiseSettings>` implemented on the struct for dirty-tracking.
  Replaces 11+ individual `Mathf.Approximately` / enum comparisons per consumer with
  a single `Equals()` call.
- New `TerrainNoiseSettingsDrawer` custom PropertyDrawer at `Editor/TerrainNoiseSettingsDrawer.cs`.
  Conditional field visibility: Worley fields hidden when noiseType != Worley; ridged fields
  hidden when fractalMode == Standard. Applies automatically wherever the struct is serialized.
- All three visualization components (PCGMapVisualization, PCGMapCompositeVisualization,
  PCGMapTilemapVisualization) updated: NoiseSettingsAsset slots, embedded noise structs,
  simplified dirty-tracking. Resolution chain: preset → asset → inline struct.
- `PCGMapTilemapVisualizationEditor` updated: draws noise asset slots with info boxes
  when asset overrides are active; uses PropertyDrawer for struct fields.

### Golden impact
No golden break at defaults. All new enum/float fields have identity defaults that produce
bit-identical output to pre-N5.b. New fields are carried in the struct but ignored by
`MapNoiseBridge2D.FillNoise01` until N5.c adds the corresponding case branches.

### Test additions
- `DefaultValues_TerrainNoise_N5bFieldsHaveIdentityDefaults`: verifies new field defaults.
- `DefaultValues_WarpNoise_N5bFieldsHaveIdentityDefaults`: same for warp.
- `DefaultValues_NoiseAssets_AreNull`: verifies null-by-default asset slots.
- `ToTunables_WithTerrainNoiseAsset_ReadsFromAsset`: asset override resolution.
- `ToTunables_NullTerrainNoiseAsset_ReadsInlineSettings`: inline fallback.
- `ToTunables_WithWarpNoiseAsset_ReadsFromAsset`: warp asset override.
- `TerrainNoiseSettings_Equals_DefaultsAreEqual`: IEquatable identity.
- `TerrainNoiseSettings_Equals_DifferentFieldsAreNotEqual`: base field inequality.
- `TerrainNoiseSettings_Equals_DifferentN5bFieldsAreNotEqual`: new field inequality.

### Modified files
- `TerrainNoiseSettings.cs` — extended struct + 3 new enums + IEquatable.
- `NoiseSettingsAsset.cs` — **new** ScriptableObject.
- `MapGenerationPreset.cs` — asset slots + struct embed + ToTunables update.
- `PCGMapVisualization.cs` — struct embed + asset slots + dirty tracking.
- `PCGMapCompositeVisualization.cs` — same.
- `PCGMapTilemapVisualization.cs` — same.
- `PCGMapTilemapVisualizationEditor.cs` — asset slot drawing + PropertyDrawer.
- `TerrainNoiseSettingsDrawer.cs` — **new** Editor-only PropertyDrawer.
- `MapGenerationPresetTests.cs` — extended test coverage.

### No new MapLayerId or MapFieldId.


## Phase N5.a — Base Shape Selector
Date: 2026-04-08

### What changed
- New `IslandShapeMode` enum at `Runtime/PCG/Layout/Maps/IslandShapeMode.cs`:
  Ellipse (default), Rectangle, NoShape, Custom. Future: PolarCoords.
- `MapTunables2D` extended with `shapeMode` field (default Ellipse).
  Constructor parameter is last with default, so all existing call sites are
  backward compatible with no code changes.
- `Stage_BaseTerrain2D` extended with shape mode switch in the hot loop:
  - Ellipse: unchanged F2b radial smoothstep + domain warp (bit-identical).
  - Rectangle: Chebyshev-normalized distance (max(|v.x|/halfX, |v.y|/halfY)),
    same smoothstep(fromSq, toSq, distSq) semantics as Ellipse. Domain warp
    displaces before edge evaluation. Half-extents from radius * aspect.
  - NoShape: h01 = noise sample directly. No mask, no perturbation formula.
    Water threshold alone carves coastlines.
  - Custom: falls back to Ellipse when no MapShapeInput is provided.
  - F2c `MapShapeInput.HasShape` takes unconditional priority over shapeMode.
- `BaseTerrainStage_Configurable` updated with identical shape mode switch
  (lantern twin kept in sync).
- `MapGenerationPreset` extended with `shapeMode` field + `ToTunables()` updated.
- All three visualization Inspectors (PCGMapVisualization, PCGMapCompositeVisualization,
  PCGMapTilemapVisualization) updated with shapeMode field, dirty tracking, tunables wiring.
- `PCGMapTilemapVisualizationEditor` updated to draw shapeMode when no preset assigned.
- Console log lines updated to include `shape=` in debug output.

### Golden impact
No golden break at defaults. `IslandShapeMode.Ellipse` (default) produces bit-identical
output to pre-N5.a. Rectangle and NoShape modes produce new distinct output (expected).
New Rectangle and NoShape goldens locked.

### Test additions
- `N5a_Ellipse_Default_MatchesPreN5aGoldens`: proves backward compatibility.
- Rectangle: determinism, differs-from-Ellipse, invariants, golden lock, seed variation.
- NoShape: determinism, differs-from-Ellipse, produces-land-and-water, invariants,
  golden lock, seed variation.
- `N5a_Custom_WithoutShapeInput_MatchesEllipse`: Custom fallback verified.
- `N5a_ShapeInput_TakesPriorityOverShapeMode`: F2c priority contract verified.
- `MapGenerationPresetTests`: shapeMode default, forwarding for all four enum values.

### No new MapLayerId or MapFieldId.

## Phase F3b — Height-Coherent Hills (Clean Break)
Date: 2026-04-08


## Phase F3b — Height-Coherent Hills (Clean Break)
Date: 2026-04-08

### What changed
- `Stage_Hills2D` rewritten: topology-based hill placement (independent noise on
  LandInterior + MaskTopologyOps2D neighbor counting) replaced with height-threshold
  classification from the Height scalar field.
- New contract: `HillsL2 = Land AND Height >= thresholdL2`;
  `HillsL1 = Land AND Height >= thresholdL1 AND NOT HillsL2`.
- HillsL1 and HillsL2 are now disjoint (`HillsL1 ∩ HillsL2 == ∅`);
  previously `HillsL2 ⊆ HillsL1` (overlap).
- Hills domain broadened from `LandInterior` to `Land` (coastal cliffs can be hills).
- LandEdge / LandInterior derivation unchanged (MaskTopologyOps2D.ExtractEdgeAndInterior4).
- All MapNoiseBridge2D usage and independent noise removed from Stage_Hills2D.
  Zero RNG consumption (continues N4 pattern — entire pipeline uses coordinate hashing).
- `MapTunables2D` extended with `hillsThresholdL1` (default 0.65) and
  `hillsThresholdL2` (default 0.80). Constructor-validated (L2 clamped >= L1).
- `MapGenerationPreset` extended with matching fields + `ToTunables()` updated.
- All three visualization Inspectors updated (PCGMapVisualization,
  PCGMapCompositeVisualization, PCGMapTilemapVisualization) with Hills (F3b) header,
  dirty tracking, tunables wiring.
- `PCGMapTilemapVisualizationEditor` updated to draw the new fields when no preset assigned.

### Golden impact
Full golden break for F3+ hashes (F3, F4, F5, F6, Phase G). All pipeline and stage
golden hashes re-locked. F0–F2 goldens unaffected.

### Test corrections
- `StageTraversal2DTests.Stage_Traversal2D_Invariants_Hold`: corrected `Walkable ⊆ Land`
  to `Walkable ⊆ (Land ∪ ShallowWater)`. This was a latent test bug since Post-N2 Issue 3
  (ShallowWater walkability), surfaced by the F3b golden break.

### Authority
- `Stage_Hills2D.cs` is runtime implementation truth.
- `MapTunables2D` is runtime implementation truth.
- Visualization consumers are sample-side only.

## 2026-04-04 (Phase H4 — Animated Tiles)
- Phase H4 — Animated Tiles implemented and smoke-test verified.
- `TilesetConfig.LayerEntry` struct (`Runtime/PCG/Adapters/Tilemap/TilesetConfig.cs`) extended:
  - New field `animatedTile` (`TileBase`, default null). Typed as `TileBase` so `AnimatedTile`
    from 2D Tilemap Extras is accepted at the Inspector slot without a compile-time asmdef
    reference to the Extras package.
  - `ToLayerEntries()` tile resolution updated to three-way priority:
      enabled + animatedTile assigned → emit animatedTile
      enabled + tile assigned        → emit tile
      enabled + both null            → emit null (skipped)
      disabled                       → emit null (skipped)
  - Backward compatible: existing `.asset` files and all call sites unchanged; `animatedTile`
    defaults to null on deserialization.
  - `BuildDefaultLayers()` explicitly initializes `animatedTile = null` alongside existing fields.
  - Class summary updated with Phase H4 note.
- `PCGMapTilemapVisualization.ComputeTilesetConfigHash()` extended:
  - `animatedTile.GetInstanceID()` (defaulting to 0 when null) added as an extra FNV-1a round
    per layer entry, immediately after the static tile round.
  - Inspector edits to animated tile slots now trigger real-time rebuild on the next frame,
    matching the existing behavior for tile, enabled, layerId, and fallback fields.
  - Per-frame cost remains O(MapLayerId.COUNT) = 12 iterations — negligible.
  - Method comment updated; class summary updated with Phase H4 note.
- No asmdef changes required. No new MapLayerId, MapFieldId, or runtime stage contracts.
  Adapters-last invariant preserved.
- 3 new EditMode tests green (`TilesetConfigTests.cs`, total: 17):
  - `DefaultLayers_AllAnimatedTilesNull` — default state guard.
  - `ToLayerEntries_AnimatedTileWinsOverStaticTile` — animated tile precedence contract.
  - `ToLayerEntries_AnimatedTileNull_FallsBackToStaticTile` — backward-compatible fallback.
  Tests use `ScriptableObject.CreateInstance<Tile>()` (engine base type, no Extras dependency).
  All pre-existing 14 tests unchanged.
- `PCG_Roadmap.md` updated: Phase H4 marked Done; Phase H5 marked Next.
- `CURRENT_STATE.md` updated: H4 recorded as resolved; immediate next focus set to Phase H5.

## 2026-04-04 (Phase H3 — Post-merge fixes)
- TilesetConfig.ToLayerEntries() bug fix:
  Unassigned/disabled entries now emit null tile instead of fallbackTile, matching
  the TilemapAdapter2D null-means-skip contract. fallbackTile is the per-cell adapter
  fallback only, not a per-entry tile. Root cause: high-priority subset layers
  (LandCore, LandEdge, etc.) were overwriting their parent layer tile (Land) with the
  fallback, making all land appear as water when fallbackTile was assigned.
- TilesetConfig real-time dirty detection:
  Added ComputeTilesetConfigHash() to PCGMapTilemapVisualization — FNV-1a over
  (layerId int + tile InstanceID + enabled bool) × COUNT + fallback InstanceID.
  Detects tile swaps, enabled-toggles, layerId changes, and fallback edits made
  directly to the SO asset while assigned. Now matches MapGenerationPreset's
  real-time field-edit behavior.
- TilesetConfig.LayerEntry explicit layerId field:
  Added public MapLayerId layerId to LayerEntry. LayerId is now stored explicitly
  per entry, decoupled from array position. Reordering entries in the Inspector
  changes stamp priority without scrambling the LayerId-to-tile mapping.
  BuildDefaultLayers() now uses visual priority order (low→high):
    DeepWater → ShallowWater → Land → LandInterior → LandCore → Vegetation
    → HillsL1 → HillsL2 → Stairs → LandEdge → Walkable → Paths
  Hills appear after Vegetation so mountain tiles correctly overwrite forest tiles.
  (Previously HillsL1=3 < Vegetation=7 by MapLayerId integer, causing Vegetation
  to overwrite Hills — visually wrong for overlapping cells.)
- TilesetConfigTests updated: new tests for visual priority order, explicit layerId
  contract, and fallbackTile-not-propagated-to-entries regression gate.
- ComputeTilesetConfigHash() updated to include layerId in the FNV-1a hash.
- Migration note: existing TilesetConfig .asset files need their layerId field
  re-assigned per entry after the script update (Unity serializes new fields as
  default=0=Land). Recommend deleting and recreating the asset to get correct defaults.

## 2026-04-04 (Phase H3)
- Phase H3 — Sample Infrastructure (Presets & Configuration) implemented and smoke-test verified.
- New `MapGenerationPreset` ScriptableObject (`Runtime/PCG/Samples/Presets/MapGenerationPreset.cs`):
  - Fields: seed (uint), resolution (int), stage toggles (Hills/Shore/Veg/Traversal/Morphology),
    F2 tunables (islandRadius01, waterThreshold01, islandSmoothFrom01, islandSmoothTo01,
    islandAspectRatio, warpAmplitude01), noise settings (noiseCellSize, noiseAmplitude, quantSteps),
    clearBeforeRun. `[CreateAssetMenu]` under Islands/PCG/Map Generation Preset.
  - `ToTunables()` produces a `MapTunables2D` from the preset's shape fields; MapTunables2D clamps/orders values.
  - Default field values match the component defaults (noiseAmplitude=0.18f, quantSteps=1024,
    noiseCellSize=8, seed=1u, resolution=64, all stage toggles=true, islandAspectRatio=1.0,
    warpAmplitude01=0.0).
- New `TilesetConfig` ScriptableObject (`Runtime/PCG/Adapters/Tilemap/TilesetConfig.cs`):
  - `LayerEntry` serializable struct: label (string) + TileBase tile + bool enabled.
  - `layers LayerEntry[]` array initialized to MapLayerId.COUNT entries with default labels.
  - `fallbackTile TileBase`: used for disabled entries or entries with no tile assigned.
  - `ToLayerEntries()`: converts to `TilemapLayerEntry[]` for TilemapAdapter2D.Apply.
    Returns null if layers.Length != MapLayerId.COUNT and logs a warning; caller falls back
    to its inline array. Tile resolution per entry: enabled+tile→tile; enabled+no tile→fallback;
    disabled→fallback.
  - `[CreateAssetMenu]` under Islands/PCG/Tileset Config.
- Architecture improvement (required for thin shared asmdef approach):
  - New `Islands.PCG.Samples.Shared.asmdef` at `Runtime/PCG/Samples/Presets/`:
    references Islands.PCG.Runtime only; contains MapGenerationPreset.cs.
  - New `Islands.PCG.Samples.asmdef` at `Runtime/PCG/Samples/`:
    references Islands.Runtime + Islands.PCG.Runtime + Islands.PCG.Samples.Shared + math/collections/burst.
    Covers PCGMapVisualization, PCGMapCompositeVisualization, PCGDungeonVisualization,
    PCGMaskVisualization, PCGMaskPaletteController, MaskGrid2DBooleanOpsSmokeTest.
    Islands.PCG.Runtime is now clean of sample-side code; no scene references broken.
  - `Islands.PCG.Adapters.Tilemap.asmdef` updated: adds Islands.PCG.Samples.Shared reference.
  - `Islands.PCG.Tests.EditMode.asmdef` updated: adds Islands.PCG.Samples.Shared +
    Islands.PCG.Samples references.
- Four visualization/sample components patched (override-at-resolve pattern):
  - `PCGMapVisualization.cs`: preset slot added; effective values resolved at top of
    UpdateVisualization(); CacheParams() caches effective values; ParamsChanged() compares
    effective values + preset reference. Resolution excluded (controlled by base Visualization class).
  - `PCGMapCompositeVisualization.cs`: same pattern; resolution IS overridable from preset.
  - `PCGMapTilemapVisualization.cs`: preset slot + tilesetConfig slot; tile resolution priority:
    Procedural > TilesetConfig.ToLayerEntries() > inline priorityTable.
    _lastTilesetConfig tracked by reference; SO field edits do not auto-refresh (documented in tooltip).
    Three `[ContextMenu]` palette presets (Classic/Prototyping/Twilight) preserved from H2d.
  - `PCGMapTilemapSample.cs`: preset slot + tilesetConfig slot; effective values resolved at
    top of Generate(); TilesetConfig.ToLayerEntries() ?? priorityTable fallback pattern.
- Recommended asset storage conventions established:
  - MapGenerationPreset .asset files → Runtime/PCG/Samples/Presets/
  - TilesetConfig .asset files       → Runtime/PCG/Samples/PCG Map Tilemap/Tilesets/
- 12 new EditMode tests green: 8 in MapGenerationPresetTests (defaults, ToTunables, clamping,
  auto-ordering), 4 in TilesetConfigTests (default length/labels/enabled, ToLayerEntries shape,
  LayerId mapping, disabled entry, mismatch guard).
  All pre-existing tests unchanged.
- No new MapLayerId, MapFieldId, or runtime stage contracts. Adapters-last invariant preserved.
- Smoke tests passed: preset swap triggers map regeneration with correct console hash;
  TilesetConfig swap updates tilemap tiles; null slots correctly fall back to inline fields.
- `PCG_Roadmap.md` updated: Phase H3 marked Done; Phase H4 marked Next.
- `CURRENT_STATE.md` updated: H3 recorded as resolved; immediate next focus set to Phase H4.

## 2026-04-04 (Phase H2d)
- Phase H2d — Procedural Tile Generation implemented and smoke-test verified.
- New `ProceduralTileEntry` `[Serializable]` struct (`Runtime/PCG/Adapters/Tilemap/ProceduralTileEntry.cs`):
  - Maps one `MapLayerId` to a solid `UnityEngine.Color`. Priority is positional (low→high),
    matching `TilemapLayerEntry` semantics.
- New `ProceduralTileFactory` static class (`Runtime/PCG/Adapters/Tilemap/ProceduralTileFactory.cs`):
  - `GetOrCreate(Color)`: returns a cached runtime `Tile` (ScriptableObject). Backing sprite is a
    shared white 1×1 `Texture2D` (`FilterMode.Point`); `Tile.color` carries the tint. Cache key
    is `Color32` (avoids float-equality edge cases).
  - `BuildPriorityTable(ProceduralTileEntry[])`: converts a color table into a
    `TilemapLayerEntry[]` for `TilemapAdapter2D.Apply`. Null/empty input → empty array (never null).
  - `ClearCache()`: releases all cached tiles and the shared sprite via `DestroyImmediate`.
    Safe to call on an empty cache. Domain reload wipes the static cache automatically.
- `PCGMapTilemapVisualization` patched (`Runtime/PCG/Adapters/Tilemap/PCGMapTilemapVisualization.cs`):
  - New `[Header("Procedural Tiles")]` Inspector section: `useProceduralTiles` bool toggle,
    `ProceduralTileEntry[] proceduralColorTable`, `Color proceduralFallbackColor` (default dark grey).
  - When `useProceduralTiles` is true, the pre-authored Priority Table and Fallback Tile are
    bypassed; `ProceduralTileFactory.BuildPriorityTable` + `GetOrCreate` resolve the active table.
  - Dirty tracking extended: FNV-1a hash (`ComputeProceduralHash`) over LayerId int + RGBA bytes;
    fallback Color compared directly. Three new `last*` cache fields.
  - Console log gains `proceduralTiles=` field.
  - Three `[ContextMenu]` palette presets (one-click color table population from the Inspector):
    - **Procedural Palette / Classic (Natural)**: earthy navy, steel blue, grass green, tan, brown,
      forest green, sandy yellow, olive, deep olive.
    - **Procedural Palette / Prototyping (Debug)**: high-contrast saturated hues (blue, cyan,
      green, yellow, orange, magenta, white, red, dark red) — maximally distinct per layer.
    - **Procedural Palette / Twilight (Moody)**: deep purples, teals, and warm gold accents.
  - Private helpers `Entry(id, hex)` and `Hex(hex)` (via `ColorUtility.TryParseHtmlString`).
  - `TilemapAdapter2D` unchanged. Adapters-last invariant preserved.
- 13 EditMode tests in `ProceduralTileFactoryTests`
  (`Tests/EditMode/PCG/Adapters/Tilemap/ProceduralTileFactoryTests.cs`):
  - Cache identity (same color → same instance; different colors → different instances;
    Color32-equal values share slot).
  - Tile properties (non-null sprite, correct Color32 channel fidelity, Tile type).
  - BuildPriorityTable (null/empty guards, LayerId order, all tiles non-null,
    same-color entries share instance).
  - ClearCache (fresh instance after clear, multiple calls safe, empty cache safe).
- No new `MapLayerId`, `MapFieldId`, or runtime stage contracts. No asmdef changes.
- Smoke tests passed: baseline sanity, mode toggle (art ↔ procedural, no errors), LandCore
  priority cross-check (dark olive interior only, not overwriting land), seed variation,
  all three palette presets verified in the Game Window.
- `PCG_Roadmap.md` updated: Phase H2d marked Done; Phase H3 marked Next.
- `CURRENT_STATE.md` updated: H2d recorded as resolved; immediate next focus set to Phase H3.

## 2026-04-03 (Phase H2c)
- Phase H2c — Live Tilemap Visualization implemented and smoke-test verified.
- New `PCGMapTilemapVisualization` component (`Runtime/PCG/Adapters/Tilemap/PCGMapTilemapVisualization.cs`):
  - `[ExecuteAlways]` MonoBehaviour; regenerates in Editor without entering Play mode.
  - Full Inspector: Tilemap target, seed, resolution, stage toggles (Hills/Shore/Veg/Traversal/Morphology),
    all `MapTunables2D` fields (islandRadius01, waterThreshold01, islandSmoothFrom01, islandSmoothTo01,
    islandAspectRatio, warpAmplitude01, noiseCellSize, noiseAmplitude, quantSteps),
    flipY, clearBeforeRun, `TilemapLayerEntry[]` priorityTable, fallbackTile.
  - Dirty tracking on all fields: per-float `Mathf.Approximately`, per-int/bool `!=`,
    TileBase object identity (`!=`), FNV-1a hash over priority table entries (LayerId int + tile InstanceID).
  - `MapContext2D` allocated `Persistent`, kept alive between runs, reallocated only on resolution change.
    Disposed in `OnDisable`.
  - Per-rebuild: `MapPipelineRunner2D.Run` → `MapExporter2D.Export` → `TilemapAdapter2D.Apply`.
  - Console log on each rebuild: `seed`, `tilesStamped/total`, stage flags, flipY.
  - `BaseTerrainStage_Configurable` private nested class (sync note: must stay bit-identical to
    `PCGMapVisualization` and `PCGMapCompositeVisualization` copies).
  - Coexists with `PCGMapTilemapSample`; same asmdef (`Islands.PCG.Adapters.Tilemap`).
- `Islands.PCG.Adapters.Tilemap.asmdef` updated: `"Unity.Mathematics"` added to references array.
  Required by `BaseTerrainStage_Configurable` (`math`, `float2`, `NativeArray` math ops).
- No new `MapLayerId`, `MapFieldId`, or runtime stage contracts. Adapters-last invariant preserved.
- Smoke tests passed: baseline sanity, stage isolation (HillsL1), morphology cross-check (LandCore
  priority ordering confirmed), seed variation, flipY mirror.
- LandCore priority note confirmed: must be placed above Land and below Vegetation in the priority
  table. Placing it last causes it to overwrite all other land features.
- `PCG_Roadmap.md` updated: Phase H2c marked Done; Phase H2d marked Next.
- `CURRENT_STATE.md` updated: H2c recorded as resolved; immediate next focus set to Phase H2d.

## 2026-04-03 (Phase H2)
- Phase H2 — Data Export / Map Adapters implemented and test-gated.
- New `MapDataExport` sealed class (`Runtime/PCG/Layout/Maps/MapDataExport.cs`):
  - Managed snapshot of a completed `MapContext2D`. Produced by `MapExporter2D.Export`.
  - Holds `bool[]` per created layer and `float[]` per created field (row-major, index = x + y * Width).
  - Absent slots (layer/field not created in the run) stored as null; `HasLayer`/`HasField` guards.
  - Access: `HasLayer`, `GetLayer`, `GetCell`; `HasField`, `GetField`, `GetValue`.
  - `GetCell` and `GetValue` throw `ArgumentOutOfRangeException` on OOB coordinates.
  - `GetLayer`/`GetField` throw `InvalidOperationException` on absent slot.
  - Lifetime: independent of source context; snapshot survives `ctx.Dispose()`.
  - `internal` constructor; instantiation only via `MapExporter2D`.
- New `MapExporter2D` static class (`Runtime/PCG/Layout/Maps/MapExporter2D.cs`):
  - Adapters-last: read-only adapter; never writes to the context.
  - Enumerates all `MapLayerId` and `MapFieldId` values; exports all present ones.
  - Layer copy: row-major scan via `MaskGrid2D.GetUnchecked(x, y)`.
  - Field copy: flat `NativeArray<float>` index scan via `ScalarField2D.Values[j]`.
  - Returns a `MapDataExport` with width, height, seed, and all populated slots.
  - Deterministic: same context state ⇒ identical export output.
  - Extensible: later phases that add new layers/fields are automatically exported with no adapter changes.
- Key decisions recorded:
  - Output type: managed class (`bool[][]` / `float[][]`), not struct, not ScriptableObject.
    Rationale: headless, Unity-free, directly testable; class avoids copy-by-value of large arrays.
  - Scope: all-present export (not a declared subset). Extensible by construction.
  - Tilemap adapter: deferred to Phase H2b (separate slice; requires Unity.Tilemaps dependency).
  - Static adapter: context is all state needed; no streaming or instance required at this stage.
- New `MapExporter2DTests` (14 tests, `Runtime/PCG/Tests/EditMode/Maps/MapExporter2DTests.cs`):
  - Empty-context export: all layers/fields absent, correct width/height/seed/length.
  - Layer round-trip fidelity: diagonal pattern, all-ones, all-zeros.
  - Unrelated layer absent after single-layer export.
  - Field round-trip fidelity: gradient pattern, absent field.
  - Determinism: two exports from same context state produce identical arrays.
  - Snapshot independence: post-export context mutation does not affect snapshot values.
  - Guard paths: null context, absent layer GetLayer, absent field GetField, OOB GetCell, OOB GetValue.
- No new `MapLayerId`, `MapFieldId`, or runtime stage contracts. No PCGMapVisualization patch.
  Adapters-last invariant preserved: `MapExporter2D` is a pure read adapter.
- Smoke test: no visual smoke test required (no new MaskGrid2D layer written).
  Optional console check: `Debug.Log` of exported layer/field counts and a single cell spot-check.
  Expected full-pipeline output: `layers=10, fields=2` (Paths and Moisture not yet written).
- `PCG_Roadmap.md` updated: Phase H2 marked Done; Phase H2b added as Next.
- `CURRENT_STATE.md` updated: Phase H2 recorded as resolved; immediate next focus set to Phase H2b.
- `map-pipeline-by-layers-ssot.md` updated: boundary advanced to Phase H2; adapter contracts and surface entry added.

## 2026-04-02 (Phase H1)
- Phase H1 — Composite Map Visualization implemented (sample-side, smoke-test verified).
- New `PCGMapCompositeVisualization.cs` (`Runtime/PCG/Samples/PCG Map/`).
- Composites all active pipeline layers into a single `Texture2D` via CPU `SetPixels32`.
  One cell at a time; per-cell color determined by a fixed priority table (low → high,
  later entries overwrite earlier):
    DeepWater → ShallowWater → Land → LandCore → Vegetation → HillsL1 → HillsL2
    → Stairs → LandEdge
  LandCore is positioned above Land but below all terrain features, so it tints the
  deep interior (teal) while Vegetation, Hills, Stairs, and LandEdge render on top.
- Layer configuration uses a `[Serializable] CompositeLayerSlot` struct (label + color +
  enabled) replacing two parallel arrays, so the Inspector shows each layer by name.
- Optional multiplicative scalar-field tint overlay (Height or CoastDist); off by default.
- Composite pixel hash (FNV-1a over Color32 array) logged to Console on each dirty rebuild;
  use this as an informal visual golden baseline — no formal test gate required for
  sample-side code.
- Does NOT replace `PCGMapVisualization` (single-layer diagnostic lantern); both coexist.
- No new `MapLayerId`, `MapFieldId`, or runtime stage contracts.
- `BaseTerrainStage_Configurable` duplicated from `PCGMapVisualization` (sample-side;
  sync note in both files; factoring out as `internal` deferred until a third consumer exists).
- `PCG_Roadmap.md` updated: Phase H1 marked Done; Phase H2 marked Next.
- `CURRENT_STATE.md` updated: Phase H1 recorded as resolved; immediate next focus confirmed H2.
- `map-pipeline-by-layers-ssot.md` updated: boundary note, implemented surface, known limitations.

## 2026-04-02 (Phase H)
- Phase H — Extract + Adapters (visualization half) implemented.
- `PCGMapVisualization.cs` patched with `PCGViewMode` enum and scalar field visualization:
  - New `PCGViewMode` enum: `MaskLayer` (existing binary ON/OFF behavior), `ScalarField` (new).
  - `viewMode` Inspector field selects the active mode.
  - `viewField` (MapFieldId) + `scalarMin` / `scalarMax` Inspector fields govern scalar view.
  - `PackFromFieldAndUpload` packs normalized field values into the existing GPU float buffer.
    No shader changes required: existing lerp between maskOffColor/maskOnColor provides the ramp.
  - Normalization: `saturate((v - scalarMin) / (scalarMax - scalarMin))`.
    CoastDist recommended defaults: scalarMin=−1, scalarMax=20.
    Height recommended defaults: scalarMin=0, scalarMax=1.
  - `Moisture` (Phase M) and any unwritten field: shows all-low ramp (PackZerosAndUpload).
  - Palette header renamed: "MaskLayer: OFF/ON — ScalarField: Low/High ramp".
  - Layer preset colors: `useLayerPresetColors` toggle + `layerPresetOnColors Color[12]` array.
    When enabled, maskOnColor is overridden per active viewLayer at display time (MPB only;
    Inspector field unchanged). Color array edits do not trigger dirty detection; toggle the
    field or change seed to refresh.
  - Console log line updated to include `mode=` and `field=`.
- `MapContext2D.cs` extended with additive `GetField(MapFieldId)` public method (mirrors the
  existing `GetLayer` pattern). No contracts changed. No new MapLayerId/MapFieldId entries.
- Phase H2 — Data Export / Map Adapters added to roadmap as the next planned slice (before Phase I).
  Phase H2 completes the "Adapters" half of the original Phase H intent.
- `PCG_Roadmap.md` updated: Phase H marked done; Phase H2 added as next; sequence updated.
- `CURRENT_STATE.md` updated: Phase H recorded as resolved; CoastDist/Height visualization
  limitations removed; immediate next focus set to Phase H2.
- `map-pipeline-by-layers-ssot.md` updated: boundary advanced to Phase H2+; Phase H implemented
  surface entry added; known limitations updated.

## 2026-04-02 (Phase F2c)
- Phase F2c — Arbitrary Shape Input implemented and test-gated.
- New `MapShapeInput` companion struct (`Runtime/PCG/Layout/Maps/MapShapeInput.cs`):
  `HasShape` flag + `MaskGrid2D Mask`. Default (`None`) preserves F2b ellipse+warp path.
  Caller owns and disposes the mask; `MapInputs` holds by value.
- `MapInputs` extended with optional 4th constructor parameter `MapShapeInput shapeInput = default`.
  All existing call sites unchanged (backward compatible).
- `Stage_BaseTerrain2D` extended with F2c shape-input branch:
  - When `HasShape = true`: `mask01 = shape.GetUnchecked(x, y) ? 1f : 0f` replaces ellipse+warp.
  - All three RNG arrays (island noise, warpX, warpY) are always filled in the same order
    regardless of path, so downstream stages see identical RNG state with or without shape input.
  - Dimension guard: throws `ArgumentException` if shape mask dimensions differ from domain.
- No new `MapLayerId` or `MapFieldId` entries.
- No `PCGMapVisualization` patch required: no new stage, no new layer; lantern always runs F2b
  path (no shape injection); shape-path visual testing deferred to future editor tooling.
- F2b goldens unchanged (no-shape path is bit-for-bit identical).
- New F2c shape-path goldens locked: Land=`0xD986402B40273547`, DeepWater=`0xD5F1514F5471CC2F`
  (64×64, seed=12345, center-circle radius=20).
- New test coverage: `Stage_BaseTerrain2D_WithShapeInput_IsDeterministic`,
  `Stage_BaseTerrain2D_WithShapeInput_LandSubsetOfShape`,
  `Stage_BaseTerrain2D_WithShapeInput_GoldenHashes_Locked`,
  `MapPipelineRunner2D_GoldenHash_F2cShapePath_IsLocked`.
- `map-pipeline-by-layers-ssot.md` updated: boundary advanced to Phase H; F2c contracts added.
- `PCG_Roadmap.md` updated: F2c marked Done; Phase H marked Next.
- `CURRENT_STATE.md` updated: F2c recorded as resolved; immediate next focus set to Phase H.

## 2026-04-02 (Phase F2b)
- Phase F2b — Island Shape Reform implemented and test-gated.
- `Stage_BaseTerrain2D` reformed: circular radial falloff replaced with ellipse + domain-warp silhouette.
- Shape pipeline: ellipse (x-axis scaled by 1/islandAspectRatio) → domain warp (two WarpCellSize=16 noise
  arrays displacing the sampling point) → smoothstep radial falloff → height perturbation noise.
- New `MapTunables2D` fields: `islandAspectRatio` (clamped [0.25, 4.0], default 1.0),
  `warpAmplitude01` (clamped [0, 1], default 0.0).
- Both warp noise arrays always consumed from ctx.Rng regardless of warpAmplitude01 value,
  keeping total RNG consumption count tunable-independent for all downstream stages.
  RNG consumption order: island noise → warpX → warpY (stable regardless of tunables).
- aspect=1.0 + warp=0.0 => geometrically identical circle to pre-F2b; goldens differ.
- No new `MapLayerId` or `MapFieldId` entries introduced.
- All F2–Phase G golden hashes re-locked in one migration pass. Phase G goldens locked for first time.
- `PCGMapVisualization` patched: new Inspector header "F2 Tunables (Island Shape — Ellipse + Warp)"
  with `islandAspectRatio` and `warpAmplitude01` fields; dirty tracking and MapTunables2D construction
  updated; `BaseTerrainStage_Configurable` updated to mirror Stage_BaseTerrain2D exactly (including
  WarpCellSize=16 constant and BilinearSample helper).
- `map-pipeline-by-layers-ssot.md` updated: boundary advanced to F2c; tunables list extended
  with new F2b fields; F2b shape pipeline contracts added under Stage_BaseTerrain2D.
- `PCG_Roadmap.md` updated: F2b marked Done; F2c marked Next; status snapshot updated.
- `CURRENT_STATE.md` updated: F2b noted as resolved; immediate next focus set to F2c.

## 2026-04-02 (Phase G)
- Expanded the implemented Map Pipeline by Layers slice from F0–F6 to F0–F6 + Phase G.
- Recorded Phase G — Morphology as implemented and test-gated rather than planning-only.
- Added `MaskMorphologyOps2D` as the deterministic morphological operator surface:
  - `Erode4Once`: single-pass 4-neighborhood erosion (cell is ON iff all 4 cardinal neighbors are ON in src)
  - `Erode4(radius)`: multi-pass erosion via ping-pong with one Allocator.Temp buffer
  - `BfsDistanceField`: multi-source BFS distance field; seeds enqueued row-major; unreached cells receive -1f sentinel
- Added `Stage_Morphology2D` as the implemented morphology stage for the active slice.
- Authoritative outputs: `LandCore` mask, `CoastDist` scalar field.
- New append-only IDs: `MapLayerId.LandCore = 11` (COUNT → 12), `MapFieldId.CoastDist = 2` (COUNT → 3).
- Stage tunables are stage-local: `ErodeRadius` (default 3), `CoastDistMax` (default 0 = auto: min(w,h)/2).
- Contracts:
  - `LandCore ⊆ Land`; `LandCore ⊆ LandInterior` (guaranteed when ErodeRadius >= 1).
  - `CoastDist == 0f` at all LandEdge cells.
  - `CoastDist > 0f` at all LandInterior cells reachable within CoastDistMax steps.
  - `CoastDist == -1f` at all non-Land cells and cells beyond CoastDistMax.
- `Stage_Morphology2D` does not consume `ctx.Rng` (no noise, no randomness).
- Added Phase G stage-level golden gate (`StageMorphology2DTests`: LandCore mask hash + CoastDist field hash).
- Added Phase G pipeline golden gate (`MapPipelineRunner2DGoldenGTests`).
- Field hash uses FNV-1a over float bits (math.asuint), matching the spirit of MaskGrid2D.SnapshotHash64.
- Patched `PCGMapVisualization` with `enableMorphologyStage` toggle and `stagesG` array.
- Updated `PCG_Roadmap.md`:
  - Phase G marked done; entry expanded with implementation details.
  - Phase F2b added (planning only): island shape reform — domain warping, parameterized silhouettes, golden migration.
  - Phase F2c added (planning only): arbitrary shape input — image/mask/Voronoi cell as base terrain outline.
  - Phase J and K enriched with explicit archipelago support intent (Level 3 island shape vision).
  - Status snapshot updated: F6 done, Phase G done, F2b next (later), F2c later.
- Updated `CURRENT_STATE.md`: implemented slice reads F0–F6 + Phase G; next focus is Phase F2b.
- Updated `map-pipeline-by-layers-ssot.md`:
  - Scope and boundary extended to Phase G.
  - Phase G contracts added under `Stage_Morphology2D` and `MaskMorphologyOps2D`.
  - `LandCore` and `CoastDist` added to active registry contracts.
  - Phase G added to implemented surface (operators + stage + outputs + lantern).
  - Test-gated behavior list extended with morphology stage gates and Phase G pipeline golden.
  - Determinism rules extended with scalar field hash gate note.
  - Known limitations updated: CoastDist lantern limitation noted.
  - "Not governed here" updated from Phase G+ to Phase F2b+.
- No new subsystem SSoTs created. No authority decisions changed.
- Advanced the active roadmap so Phase F2b becomes the next planned implementation slice.

## 2026-04-01 (F6)
- Expanded the implemented Map Pipeline by Layers slice from F0–F5 to F0–F6.
- Recorded F6 — Traversal as implemented and test-gated rather than planning-only.
- Added `Stage_Traversal2D` as the implemented traversal stage for the active slice.
- Authoritative outputs: `Walkable` mask, `Stairs` mask.
- Contracts:
  - `Walkable` = `Land AND NOT HillsL2`; shore-edge land (LandEdge) is included; only hill peaks excluded.
  - `Stairs` = `HillsL1 AND NOT HillsL2` cells 4-adjacent to at least one `HillsL2` cell.
  - `Stairs ⊆ Walkable`; `Walkable ∩ HillsL2 == ∅`; `Stairs ∩ HillsL2 == ∅`.
  - `Stairs` may be empty on flat maps; not a defect.
- `Stage_Traversal2D` does not consume `ctx.Rng` (no noise, no randomness).
- Decided and recorded: `MapLayerId.Paths` write deferred to Phase O; F6 does not produce it.
  Paths depends on Phase N (POI placement) as a design prerequisite — paths connect places, and
  the places are not known until Phase N.
- Added F6 stage-level golden gate (`StageTraversal2DTests`) and F6 pipeline golden gate
  (`MapPipelineRunner2DGoldenF6Tests`).
- Patched `PCGMapVisualization` with `enableTraversalStage` toggle and `stagesF6` array.
- Updated `PCG_Roadmap.md`:
  - F6 entry rewritten: Walkable + Stairs only; Paths removed from scope.
  - Added Phase O — Traversal Network / Paths after Phase N.
  - Phase N enriched with RPG-style POI suitability examples (coastal village, forest dungeon,
    cave entrance at Stairs cells, open-plains camp).
  - Phase O records `MapLayerId.Paths = 5` as pre-registered; write ownership assigned here.
  - Status snapshot updated: Phase O added as "later (planning only)".
- Updated `CURRENT_STATE.md`: implemented slice reads F0–F6; immediate next focus is Phase G.
- Updated `map-pipeline-by-layers-ssot.md`:
  - Scope and boundary extended to F6.
  - F6 contracts added under `Stage_Traversal2D`.
  - F6 added to implemented surface (stage + outputs + lantern).
  - Test-gated behavior list extended with traversal stage gates.
  - `Paths` deferral note added (Phase O).
  - "Not governed here" updated.
- No new subsystem SSoTs created. No authority decisions changed.
