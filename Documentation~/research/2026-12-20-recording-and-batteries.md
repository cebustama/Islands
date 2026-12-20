# Recording a play and running batteries of tests in NoiseLab (2026-12-20)

Asked by Claudio (2026-12-20) to make every later test easier: the legend of the signs must not cover the map; a toggle beside a play records a video,
labelled with version, slider and date, in a folder of outputs; and a list of tests, imported as JSON, is played and recorded by itself.
Sample only: `Samples/0.1.0-preview/NoiseLab/NoiseLab.Record.cs`, `NoiseLab.Battery.cs`, and the legend in `NoiseLab.Cells.cs`.

## 1. What exists (how a play can be recorded)

| Way | Editor | Android player | Notes |
| --- | --- | --- | --- |
| **A. One PNG per step + ffmpeg on the PC** | yes | yes | Only the `imageconversion` module. The same code in both. **Chosen.** |
| B. `UnityEditor.Media.MediaEncoder` | yes | no | Not in builds (docs 6000.3). A second path, different from the phone's. |
| Unity Recorder | yes | no | Editor and Play mode only (manual 5.1); a package to install. |
| C. GIF made in the app (uGIF, Moments) | yes | yes | 256 colours spoil the gradients; old third-party code (uGIF MIT, Moments Zlib, by their repo pages only). |
| `MediaCodec` / `MediaMuxer` by JNI | no | yes | No small open implementation found; the most work. |
| `adb shell screenrecord` | no | from the PC | The whole screen with the interface; 180 s at most. |

Why A: the map is already a `Texture2D` on the CPU and changes once per step, so a frame per step is all there is to keep; no loss; no dependency;
and a battery is only a folder per play.

## 2. What was built

- **Legend** (`DrawBigPicture`, `LegendColumnsBeside`): to the left of the picture, in one column or two, when that room is free with the picture at its
  size; the picture and the legend are centred together. If not (the phone), inside the panel, under the *Signs* and *Legend* buttons. Never over the picture.
- **Record** (`NoiseLab.Record.cs`): a round button to the left of every play, one switch for all. A play started with it on keeps the picture on screen
  (the big one, or the view's panel) after each step, once Update has computed it: the pixels are copied in the main thread, and a chain of tasks in another
  thread adds a strip (app and version, date, slider and value, in the 3 × 5 font of the snapshot, with `.` and `:` added), encodes with
  `ImageConversion.EncodeArrayToPNG` (thread safe by its docs) and writes the file.
  Folder `<outputs>/<date>/<version>_<slider>_<time>/`: `frame_0000.png`…, `list.txt` (ffmpeg concat, 0.1 s a frame, the last 1.5 s) and `info.txt` (the
  code and the summary of `cells:` at the first and the last value, each value and the ms since the frame before).
  `<outputs>` is `<project>/NoiseLab-outputs` in the editor and `persistentDataPath/NoiseLab-outputs` on a phone.
  In the editor, the `ffmpeg` of the PATH joins them into `<name>.mp4` beside the folder; a phone keeps the folder, joined on the PC with the same `list.txt`.
- **Battery** (`NoiseLab.Battery.cs`, button *Run battery* under *Run all tests*): JSON from the clipboard or `<outputs>/battery.json`. Each test: a code
  (or the battery's, with `set` changing keys such as `x`, `y`), colour, scale, signs and a list of plays `{slider, from, to, steps}`; none = one picture.
  It does only what a hand would (ApplyCode, Colour, Signs, Open, play: `playAsk` is taken by the slider of that label when it is drawn). It leaves
  `<outputs>/<date>/<battery>_<time>/` with a recording per play, the JSON as read and `battery.txt`. Format in the header of the file.
  First battery: `2026-12-20-recording-and-batteries/battery-chile-fields.json` (the five tests of the fields Chile asks for, as six plays, and a still).

The ffmpeg line (run and checked with ffprobe, ffmpeg 9.0.2):
`ffmpeg -y -f concat -safe 0 -i list.txt -vf "fps=30,scale=trunc(iw/2)*2:trunc(ih/2)*2:flags=neighbor,format=yuv420p" -c:v libx264 -crf 18 -movflags +faststart out.mp4`

## 3. What was measured (2026-12-20)

- **ffmpeg concat** (ours, synthetic frames of 513 × 531): without repeating the last file its duration is lost (0.43 s of 1.9); repeated, the last one lasts
  twice what `duration` says. So the last entry carries half of 1.5 s and is given twice: 1.93 s. Output H.264, yuv420p, even sides.
- **Editor, one play by hand** (Claudio, *Aspect* at 1.2 km with signs): 51 pictures, 2.1 MB of PNG, a video of 6.5 s and 125 KB; 110–150 ms between steps,
  one of 350 (the play waits 100 ms by itself).
- **Editor, the battery** (7 tests, 09:44): 102 pictures, 32 MB; videos of 51–242 KB. First and last frame of each play looked at: the expected change is
  in each (`battery_first-and-last_*.png`).
- **S22, the same battery** (build of 09:50, 10:07, read by adb): 7 of 7, 30 MB; median between steps 98–136 ms, 182 at most: recording does not slow the
  play. Joined on the PC with each `list.txt`.
- **Editor against S22, the same frames:** not the same bits. 0.1–1.7 % of the pixels differ, nearly all by one level of colour; but 8 to 77 pixels of
  262,144 in the last frame of five plays differ by more (up to 211 levels), and none in the two pictures with signs. Not explained yet: the checks of
  each device (C# against Burst) give 0, so it is between the x64 and the ARM builds. See limits.
- Suite 415/415 after each step (batch, then by the bridge at 09:35 and 09:53).

Estimates that the measures corrected: a PNG of a map is 20–400 KB, not 0.3–1.5 MB; a play of 50 steps is 2 MB, not 15–75.

## 4. Limits and what is open

- **The editor and the S22 do not paint the same picture to the bit** (above). To look at: whether the pixels that differ a lot are things (dots of one
  pixel) or types of cell, with the two folders in `<host>/NoiseLab-outputs/` (`2026-12-20/chile-fields_094443` and `s22/2026-12-20/chile-fields_100708`).
- The first battery and the first play were recorded before a fix: their `at the start` was the summary before the play set its first value. The code now
  takes it at the first frame (`at its first value`); not run again after the fix, in the editor nor in the S22 (the build of 09:50 does not have it).
- «Leak Detected: Persistent allocates 295 individual allocations» in the editor console with the battery's log. An old note says that warning is the
  editor's; not checked today whether the battery adds to it.
- One size per recording: a play that changes the picture's size stops keeping frames. What is kept is the picture, not the screen (no legend, no panel).
- A phone has no ffmpeg: its videos need the PC. Nothing deletes old outputs.
- The app's version was not raised (0.14.5): a build with these tools is told apart by the *Run battery* button.

## 5. Access log

Research by a sub-agent (2026-12-20). Read through the automatic summary of the fetch tool, with quotes: Unity docs 6000.3 (`EncodeArrayToPNG`,
`EncodeNativeArrayToPNG`, `MediaEncoder`, `VideoTrackAttributes`), Recorder 5.1 manual and `RecorderController`, ffmpeg-formats (the first 100,000 of
223,605 characters), two Unity forum threads (the only published times: 30 ms to encode 1024², machine not given), the repo pages of uGIF, Moments and
NatCorder (their LICENSE files not read). In part, from the original: developer.android.com/tools/adb (`screenrecord`). Failed: trac.ffmpeg.org/wiki/Slideshow
(bot wall); ticket 6128 and the palette recipes only as search snippets. A `curl` for the licences and the wiki was blocked by the permission system and not
tried again. The ffmpeg lines are ours, and were run here.

## 6. Editor against S22, looked at (2026-12-20, midday)

The last frame of each play of the two folders, without the strip of the label (script of the session; a picture of the fog test was shown
to Claudio):

- **The pixels that differ by much are cells of another type**, 8 to 77 of 262,144 in five plays: forest or grass, scrub or gravel, snow or
  bog. Single pixels (of 148 groups, 139 are one pixel), nearly all on the edge between two types: a cell at a threshold falls to one side
  on x64 and to the other on ARM. Not things, not the river.
- **One level of colour**, 0.03–1.5 % of the pixels: the rounding of the shading, half brighter and half darker.
- **With signs**, 80 and 4,400 pixels, all by one level and in one channel: a flat colour that rounds differently. No type changes.
- The shares of each type in `battery.txt` are the same on both; the things per hectare move by a tenth (190.9 against 191).
- **What it means:** nothing to the eye. The hash of a picture cannot be compared between devices, and a game that needed the same world
  to the bit on two machines would not have it. **The cause is not known**: C# and Burst agree inside each device, so it should lie before
  the cells (our guess: a function of the maths library whose last bit differs by architecture; not checked). `Runtime/` not touched.
