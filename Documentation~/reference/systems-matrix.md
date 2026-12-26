# Who listens to what

Reference, not authority. The living matrix of the systems of NoiseLab: what each one gives out, and who takes any notice. Accepted by Claudio on 2026-12-26, from the capture of *The Rise of the Systemic Game* (Game Maker's Toolkit): «vamos a mantener esta super matriz y la actualizamos a medida que integramos sistemas y entidades».

The code is `Samples/0.1.0-preview/NoiseLab/`, read on 2026-12-26 (0.14.41) and not played for this. `obstacles-and-ways.md` asks how one gets past a thing; this sheet asks how things get at one another.

## How it is kept

1. **Before a system or an entity is built, its row and its column are written:** what it gives out, and what it hears. In the design, as *design*.
2. **At the close of a session that built it,** the cells it changed are filled with the rule and the file, and a line goes to «Changes».
3. **An empty cell is a question, not a debt.** One is filled when the player can notice it. A crossing that nobody notices does not exist, and each one has to be tested.
4. **A general stimulus before a pair.** «It is wet», «it burns», «it sounds this loud», and whoever cares reads it; not «the rain puts out the campfire». `SoundsAt` and `LightAt` are already so.

- `—` the crossing makes no sense.
- **gap** it would make sense, and no rule does it.
- *design* asked for or written, not built.

## The matrix

Rows give out; columns take notice.

| | You | Guanaco | Frogs and fireflies | Campfire | Torch | Loose things | Ground |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **Fire** | Warms, dries, lights (`HeatRule`); burns who stands on it (`BurnsHere`) | Only light by which it sees one (`LightAt`). Its steps do not go round it (`StepOf`): **gap** | **gap** | *Spreads: design* | **gap:** a torch always costs a stick, even beside a fire (`SetTorch`) | A stone that rolls stops there (`BurnsAt`). *A stick beside it catches: design* | Leaves ash (`BurnFires`). *Dry plants catch: design* |
| **Sun** | Warms by the slope and the hour; a crown lets a quarter through, a roof none (`HeatRule.Sky`). **Nothing casts a shadow: gap.** *Shadows that move and cool: design* | *as you: design* | — | — | — | — | Lights the slope that faces it. Shadow: *design* |
| **Water** | Wets, cools, carries, drowns. *Drinking: design (session of the body)* | Drinks when thirsty (`GoDrink`); does not swim (`StepOf`) | They live by it | **None can reach it today** (see below) | Swimming puts it out; wading does not (`BurnTorch`) | A stick floats and strands; stone, bone and dung are lost (`Falls`) | Mud keeps a print 48 h; water, none (`PrintLasts`) |
| **Wind** | The **breeze of the coast** cools (`OpenWind`) and dries clothes (`Pass`). Both winds bring smells | Brings it one's smell (`Smell`); covers one's steps (`Calm`) | **gap** | **gap** | **gap** | Drags on still water the stick one threw (`WindDrags`) | **gap** |
| **Cold and heat** | Cools, warms, tires | No herd is born over 22 °C (`HerdWarmest`) | Out only over 6 °C (`fliesOut`) | **gap** | — | — | Snow by the date (`NoiseLab.Season`) |
| **Dark** | One sees less | Sees less, not as much less (`Sight`) | Out only by night | — | — | Found from nearer (`LightAt`) | Signs, from half as far |
| **Sound** | Hears the herd call and the frogs go quiet | Looks to where it sounded (`SoundsAt`). River and frogs cover steps (`riverLoud`) | They mind who is near, not how loud (`Startles`) | — | — | — | — |
| **Smell** | Carrion and dung heap, down the wind (`OdourOf`) | One's own | — | — | — | — | — |
| **What is thrown or rolls** | *Hits one: design (session 4)* | Alerts, stuns; one that a roll meets runs (`RollStep`) | Go quiet (`FallStartles`) | A stick or dung feeds it (`FeedsFire`) | — | They pile up. The bones of a guanaco break into some (`Breaks`) | — |
| **You, going by** | — | Sees, hears, smells one | Go quiet, by one's gait (`PlacesGoBy`) | Light it, feed it | Light it | Take, throw | A furrow where one slid |
| **Guanaco** | One sees and hears it, touches it | Its call tells the herd (`Act`) | Go quiet, by its gait | **gap** | — | — | Prints, dung, browsed branches; eaten grass takes three days (`EatenFor`) |
| ***Puma*** | *design* | *design: a belief about it* | *as any that goes by* | *design: it minds the fire itself* | *design* | *design* | Its tracks and its kill are there already, without it |

**Rain is not a row: it does not fall while one walks.** It makes the climate of the map and nothing else.

## The rule of what burns

Accepted on 2026-12-26 as a rule; the wording is the agent's. It applies to the campfire and the torch, and to dry grass and sticks when they burn.

**All that burns asks the same four questions, by one rule:**

| Question | Today | The rule |
| --- | --- | --- |
| **What fuel has it left?** | Campfire: sticks and embers (`Campfire`). Torch: seconds (`torchLeft`). Two counts | One idea of fuel for all, each with its own amount |
| **Does water reach it?** | Only the torch, and only by swimming | Water puts out anything lit, whoever brought it |
| **What does the wind do to it?** | Nothing | It burns faster, and says to which side it spreads |
| **What does it set alight?** | Nothing | Only what is dry and beside it, the same for a stick, grass or a torch |

And the limit, after *Breath of the Wild*: **fire, water and wind change things, and change one another; things do not change things.** That keeps the number of crossings down.

**What this changes in the order of work.** No water can reach a campfire today: there is no rain on foot, no way to carry water, and the ground one walks on already keeps the sea at its highest. **Wind there is.** So the first cell to fill is wind on fire; water waits for rain or for something to carry it in.

**Missing, for the session of the fire that spreads:** how much faster fuel burns by wind speed, how wet is too wet, and what burns by biome. To be read before any number is written (`project_instructions.md`, «Research before a new technique»).

## Traits, not names
Accepted on 2026-12-26, from the capture of the *Systemic Game Series*. **A rule asks what a thing is like, not which thing it is.** Each thing is a row of `Items`; what a rule asks of it is a column. To be done as the first step of «Tanda 5», with no change in what happens.

| Trait | Asked by name today | |
| --- | --- | --- |
| floats | no, a column already | `NoiseLab.Items.cs` |
| burns, and how much | `FeedsOf`: stick, dung | `NoiseLab.Act.cs` |
| rolls | `Rolls`: stone, rock | `NoiseLab.Roll.cs` |
| breaks where it falls | `Falls`: dung | `NoiseLab.Items.cs` |
| needs both hands | `== Rock`, in several files | `Bag`, `Items`, `Roll`, `Act` |

Read in 0.14.41 (commit f52d916). On the same day another session was adding things (a stone with an edge, whole bones that are lifted and break): read the list again before starting. A new trait (is eaten, cuts) comes in only with the rule that asks for it.

## Beliefs are about someone

Accepted on 2026-12-26. Today each animal holds one belief, `ofYou` (`Belief`, `NoiseLab.Animals.cs`), and that is why its column hears only one. **A belief will say who it is about.** Then the puma, a fire or another herd come in by the same door: the same `Learn`, the same decay, the greatest fear wins in `Act`.

It goes in the session of the herd, with no change in what a guanaco does until there is a puma: `../planning/active/NEXT_SESSION.md`, «Tanda 4».

## Which gaps first

In the order of the route, not of the matrix. 💡 agent, except where it says otherwise.

| Gap | With | How the player would notice |
| --- | --- | --- |
| What rolls hits one | session 4 (asked for) | the warning, and stepping aside |
| Belief about another | session 5 (accepted) | nothing yet: it prepares the puma |
| Wind on fire, and fire on what is dry | the fire that spreads (accepted, in the queue) | the flame leans; the fire is gone sooner on an open summit |
| Animals go round a fire | the puma | a camp with fire is left alone |

The others wait until somebody misses them.

## Changes

- 2026-12-26 · Design only, no cell changed: herds that flee together, a call that carries 60 m for all, one male to a family, and two groups with no mind (upland goose, puye) before the puma. Their rows are written before they are built. `../research/2026-12-26-herds-shoals-and-flocks.md`.
- 2026-12-26 · 0.14.42. Row **Sun**, split from cold and heat, as design for `ARRANQUE_sol_y_sombras.md`. Bones that break when thrown.
- 2026-12-26 · «Traits, not names» added. No cell changed.
- 2026-12-26 · Made, from the code of 0.14.41. Finer than the one-pager it comes from: the wind that cools is the breeze of the coast alone, and no water reaches a campfire.
