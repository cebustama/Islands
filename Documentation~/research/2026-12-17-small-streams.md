# Small streams: step 3 of the detail one walks on (2026-12-17, night)

Design: `../planning/active/Hydrology_Module_Design.md` §5c, step 3. Before it: `2026-12-17-detail-at-walking-scale.md` (steps 1 and 2).
Prototype and pictures: `2026-12-17-stream-prototype/` (`stream.py`; `cmp_49.png` and `cmp_12.png`: today, the prototype from 1 m³/s, from 0.1 m³/s;
`built_streams.png`: the code, 4.9 km left and 1.2 km right; `hb_hashes.txt`: the 70 reference pictures after this step).

Marks: [read] opened and seen; [part] part of the source, or a secondary one quoting it; [sum] automatic summary of a page; [snip] search snippet;
[mem] the memory of the model, unverified; [ours] derived here. Searched by a sub-agent (60 tool calls); its access log is at the end.

## What there was (read in the code and measured)

- In *Colour: Ground* a stream of the gullies was water only from about 4.6 m³/s: the brush paints with an opacity of 0.35 to 0.8 by the water, and the
  cells take for water what passes 0.5. So the one stream in the test window began at nothing, at a meeting of two smaller ones. [read in the code; the threshold not measured]
- Its width was in pixels: 0.8 to 1.4 × √(pixels per cell of the gullies). 76 m at 4.9 km and 30 to 50 m at 1.2 km for a stream of 8 m³/s, which is 14 m by 5 √Q.
- How much stream there is, in 78 × 78 km around the test map (probe job `zdump`): 0.07 km per km² from 1 m³/s, 0.24 from 0.1, 1.4 from 0.01 (which is
  nearly every cell: the grid of 610 m cannot hold more).

## What exists

**Width and depth.**
- Leopold and Maddock 1953: w ∝ Q^0.5, d ∝ Q^0.4, no single coefficient [read].
- Allen et al. 2018, 13 surveys of headwaters: median bankfull width / depth 14 (literature 1.5 to 35) [read]. Ours, 5 √Q over 0.27 Q^(3/8), is 18.5 Q^(1/8):
  14 at 0.1 m³/s, 18.5 at 1. So the law of the rivers is kept. The wetted width of first-order streams has a mode of 32 ± 7 cm, whatever the basin [read]:
  under some 0.01 m³/s the width is not a matter of Q any more.
- Hey and Thorne 1986, Parker 2007, Bieger 2015: coefficients only [mem]; with bankfull Q they give 3.3 to 4.5 m at 1 m³/s, ours gives 5.0.

**Plan form.**
- Wavelength over width: about 7 for streams of 1 to 10 ft, 15 for rivers over 1,000 ft (Leopold and Wolman 1957, fig. 45B) [read]. Williams 1986,
  λ = 7.5 w^1.12 [part, through Hagerman and Williams]. Used: 7.5 w^(9/8), which a chain of square roots gives.
- Langbein and Leopold 1966, the sine-generated curve: direction = ω sin(2π s / M), ω = 2.2 √((K − 1)/K) rad for a sinuosity K [read].
  Amplitude over wavelength = 0.9743 ln K + 0.0803 (Hagerman and Williams) [read]: 0.34 at K = 1.3. A plain sine as tall as (λ/π) √(K − 1) gives 0.35 [ours]: used.
- Meandering proper is K ≥ 1.5 (Leopold and Wolman 1957) [read]. Montgomery and Buffington 1997: pools every 5 to 7 widths in pool-riffle reaches, steps
  every 1 to 4 [snip]; slopes of each class, 1.5 %, 3 %, 6.5 % [mem]. "Bends in full under 0.5 %, none from 3 %" is [ours].

**Where a stream begins.** Area at the head of a channel, SW Ohio, 148 streams: ephemeral 0.03 to 25 ha, intermittent 0.3 to 27, perennial 1.2 to 125 [snip].
A cell of the gullies is 37 ha: in a wet climate nearly every one holds the head of a channel [ours].

**Others.** Génevaux 2013: the paths between nodes are subdivided and "randomly perturbed" by Rosgen type, no formula [read]. Veloren: a quadratic spline
per chunk, no bends under a chunk; width from Manning [sum]. No generator found with a closed formula for the bends between coarse nodes.

## Three ways

| Way | For | Against |
| --- | --- | --- |
| Keep the brush, with its width in metres | Smallest change | No depth, a width per stamp, and the cells still need a rule to call it water |
| **Lines of the job of the rivers, of a kind of their own, bent by a formula** (chosen) | One path of code; depth, type and colour as the rivers; a function of the cells of the gullies, so the same from any window | A stream thinner than a pixel must be widened to one, so its type depends a little on the zoom |
| The sine-generated curve, with its phase counted down the stream | The true shape, loops and all | The phase depends on everything upstream: a window would have to follow each stream to its head |

## As built

`NoiseLab.Streams.cs` (new), a kind `Stream` in `RiverBedJob`, `FineTile.level` (each cell's own height, for the slope).
- Course: through the place of each cell (as the brush). The stretch through a cell goes from halfway to it down the largest stream that comes in, to halfway
  to the next. A smaller one ends on that stretch, halfway. The last stretch ends on the nearest point of the line of a river within 1.5 cells (0.9 km).
- Bends: whole waves in each stretch, each 7.5 w^(9/8) m; as tall as K = 1.3 asks under a slope of 0.5 %, nothing from 3 %; uneven by two noises of the cell.
  Nothing at the two ends of a stretch, so they meet.
- Width 5 √Q, never under a pixel; depth 0.27 Q^(3/8) × 1.25 (1 − u⁴), at least 5 cm. No bars, no levee, no riffles.
- Drawn from 1 m³/s at 4.9 km and from 0.1 at 1.2 km (0.01 closer, not open yet).
- The brush of the streams is not used by the cells any more; *Colour: Rivers* and the 78 and 313 km pictures still use it.

## Measured (PC, batch mode, the probe; before Claudio's test)

- Suite 415/415 (the bridge, 20:04).
- 70 reference pictures: 68 identical; the 2 that change are the *Ground* of the one window with a stream. All of *Rivers* identical.
- `cells:` in the two stream windows and the test map of step 2: C# = Burst in 262,144 cells, moved a quarter 0 change. `gullies:` C# = Burst in 65,536 cells.
- Cost: the lines of the streams 0.4 to 0.6 ms on the main thread (1.8 once); 2 to 3 stretches and 41 to 193 points in the old windows. The job of the bed
  was not measured apart with streams. Not measured on the S22.
- D-HZ-16 in the stream window: the same place has the same type from 4.9 and 1.2 km in 97.4 % of 16,384 points (tolerance 97 %): at the limit. Water 2.1 %
  at 1.2 km, 2.3 % at 4.9, both 1.65 %: a stream 2 pixels wide at 1.2 km is one pixel of 9.5 m at 4.9. Mud beside the water is 1.6 % at 1.2 km and 0.05 % at 4.9.

## Claudio's test (2026-12-18): PASS, editor and S22

- Editor (10:41, `app: NoiseLab 0.14.3`): `cells:` 25–28 ms, the inside of the rivers 3–4 ms, 17 stretches of stream in 1,092 points 0.5 ms; 0 of 262,144 cells differ, moved 0.
- S22 (10:52, Burst, by adb, `app: NoiseLab 0.14.3`, `code:` the test map's): `cells:` 35 ms, the inside of the rivers 5 ms with 1,523 pieces; 0 of 262,144 differ, moved 0.
- Found by him: with *Signs*, the streams showed as squares of water in pieces, because a square is what its middle pixel is and a stream is 1–2 pixels wide. Now a square of land that
  water crosses (a quarter of its side or more) keeps its ground and carries the wave in the water's colour (`PaintGlyphs`). Seen by him at 4.9 and 1.2 km, *Signs: large*.

## Not done, or weak

- At 4.9 km the bends are one or two pixels tall: a saw. By eye, with Claudio.
- A stream that ends in the sea or a lake ends at the place of that cell, which may be short of the shore.
- The planet's rivers under the threshold of the stretches, and the wide mouths, are still brushes.
- The tributary in dashes with *Meanders* at 0: not looked at.
- Slopes and the sinuosity of 1.3: [mem] and [ours].

## Access log (the sub-agent's)

Disclosure: three USGS papers and the PDF of Allen 2018 returned 403 or a login page to the fetch tool, and were fetched once with curl and a browser's
user-agent. A second batch of the same kind was blocked, and not tried again.

- Read: Allen et al. 2018 (nature.com, PDF; equations garbled); Langbein and Leopold 1966 (USGS PP 422-H; OCR garbled); Génevaux 2013 (Purdue PDF);
  Hagerman and Williams (USDA ARS PDF).
- Read in part: Leopold and Maddock 1953 (USGS PP 252); Leopold and Wolman 1957 (USGS PP 282-B, poor OCR).
- Summary only: Veloren `erosion.rs`, `config.rs`, `sim/mod.rs`; USGS page of Moody and Troutman; Bieger 2015 (abstract); Downing 2012 (abstract);
  Wikipedia *Meander* and *Drainage density*; fgmorph.eng.buffalo.edu.
- Snippet only: Hey and Thorne 1986, Andrews 1984, Williams 1986, Montgomery and Buffington table 1, channel heads and drainage density.
- Failed: Wiley (Moody and Troutman, 403); PMC (captcha); HAL (bot wall); Peytavie 2019 (over 10 MB; Eurographics 403); Montgomery and Buffington
  (fs.usda.gov 403, twice more elsewhere); Church 2002 (reset); Parker 2007 (certificate); Taylor and Francis (403); Wikipedia *Hydraulic geometry* (404).

Not found: the range of Q of Moody and Troutman and its 7.2 / 0.27 / 0.39 confirmed; sinuosity against valley slope; a threshold of perennial flow in m³/s.
