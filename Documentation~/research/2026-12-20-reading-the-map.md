# Reading the map: what a cell is under the pointer, and signs from 20 km out

Date: 2026-12-20 (evening). PL-14, NoiseLab sample only. Chosen by Claudio («A, let's go») among the three of the next-session file.
No new technique and no outside source: it shows what the rules already compute. So there is no access log; the numbers are ours.

## 1. The need

With 14 kinds of thing and 13 grounds, a point of the 1.2 km picture had to be guessed from its colour; on 2026-12-20 the agent had to dump
`cellThings` with the probe to count nalcas. And *Signs* stopped at 4.9 km: from 20 km out there are no cells.

## 2. Ways compared

**What the rules read at a cell (temperature, moisture, sun, fog, slope, water):**

| Way | Cost with reading off | Cost with reading on | Risk |
| --- | --- | --- | --- |
| Compute it again in C# for the one cell under the pointer | none | small | a second copy of `CellJob`'s formulas that can drift from the first |
| **`CellJob` writes 7 numbers per cell, only while reading is on (chosen)** | none: an array of one value, a test per pixel | 7 floats × 262,144 = 7.3 MB written and copied per picture | none: they are the job's own values |
| Always write them | 7.3 MB per picture, always | the same | pays for what is seldom used |

**The rivers in the signs from 20 km out** (a square is what the pixel at its middle is, so a river thinner than a square needs its rule, D-HZ-26):

| Way | What came out |
| --- | --- |
| A wave if any pixel of the picture's rivers is in the square (the rule of the close pictures) | at 313 km nearly every square of a rainy land carried a wave: the picture also draws the fine streams (1 % of *River from*) |
| A wave only with twice the side of the square in river pixels (a river two pixels wide) | the dense net went, but at 78 km a river one pixel wide showed in pieces (seen by Claudio) |
| **The rivers drawn once more without the fine streams; a wave if they give a quarter of the side or more (chosen)** | rivers continuous at 20, 78 and 313 km with their tributaries; one more `DrawRivers` per picture with signs |

## 3. What was built

- **`NoiseLab.Read.cs` (new).** Button *Tap: moves / Tap: reads* beside *Signs*, in every *Ground* or biome picture closer than the view. With *reads*:
  the pointer (PC) or a tap (also the phone) shows a box by the cell. Closer than 20 km: ground (depth of the water, or a bar of the river), thing
  and its size, the sign when signs are on, biome with temperature and moisture, sun and fog when their controls are on, slope in degrees, height,
  distance to water (up to 76 m) and height over the water it drains to. From 20 to 313 km: sea and its depth, or biome, temperature, moisture and
  height. The last line gives latitude and `x=…;y=…` of a view centred there. A tap pins the cell; the arrows and *View x / y* still move.
  With signs on the whole square is outlined and its middle pixel is read.
- **`CellJob.facts`**: 7 floats per cell (`FactTemp … FactOver`), written only when the array is longer than one value.
- **Signs from 20 to 313 km** (`PaintFarGlyphs` in `NoiseLab.Zoom.cs`): two waves for the sea, one for a lake or a river, and on land the sign of what
  covers the biome of the middle pixel, by the same table as the cells (`CellCover`). The ground colour of a square is taken without the rivers,
  so a stream through its middle does not tint it. `SquareSign` is now one function for painting and for reading.
- *Signs by default according to the scale*: not done, on purpose (the agent's advice, not objected to): a value that changes by itself with the scale
  would overwrite what was chosen by hand, and with reading the colours no longer have to be guessed.

## 4. What was measured

- **Same bits from close.** Probe, 49 fingerprints before and after (42 *Ground* pictures at 4.9 and 1.2 km and 7 with signs): the 42 and the 3
  close ones with signs identical (`0d3982e5`, `a4625f82`, `c6d6aea5`), also after the two later changes to the far rule.
- Suite 415/415 by the bridge (14:19 before, 14:42, 14:54 and 21:24 with the final code).
- **Claudio, editor:** battery `far-signs` (`2026-12-20-reading-the-map/battery-far-signs.json`), 5 of 5 (21:12, and again with the final rule);
  reading by hand at 1.2 km and 78 km, with and without signs: PASS. He saw the river in pieces at 78 km: fixed (table above), PASS after.
- **S22** (build installed 22:10, 0.14.5): *Run all tests* of 22:12, `cells:` 0 of 262,144 differ, types in Burst 29 ms; battery 5 of 5 (22:12),
  read by adb; the river at 78 km continuous in its picture. Claudio tried reading by taps and said «listo», with no written verdict.

**Not measured:** what reading costs (the 7.3 MB per picture) and the extra `DrawRivers`, on the PC or the S22. In the S22 battery the types of
the nalca picture took 44 ms against 24–29 ms in *Run all tests*; whether reading was on then is not known.

## 5. Limits

- From 20 km out the fine streams carry no sign; they appear at 4.9 km.
- The legend from 20 km out lists the 13 grounds though only some can appear.
- A battery cannot ask for a reading: the box is not in its pictures.
- «Leak Detected: Persistent allocates 295» appeared once in Claudio's console during the battery. The new code allocates only `TempJob` inside
  `using`; where the warning comes from was not looked for.
- A smooth light-blue line seen over the 78 km picture in Claudio's capture is not drawn by the signs; not identified.
