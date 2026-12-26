# Islands.PCG — Project Instructions

Stable Islands.PCG workstream.

## Working modes
- **IMPLEMENTATION** (default) — design, build, govern the pipeline.
- **ANALYSIS** — cross-reference PCG technique reports vs. game worldgen research.
- **RECOMMENDATIONS** — propose priorities grounded in engine state, roadmap, research.
- **RESEARCH PROMPT GENERATION** — new research prompts.

## Core invariants
- Grid-first, deterministic, adapters-last. Same inputs + seed ⇒ same outputs.
- No `UnityEngine.Random` in core runtime.
- Layout is headless; adapters are outputs, never core dependencies.
- Runtime truth lives in SSoTs and governed surfaces — not in legacy, archive, planning, or research material.
- Preserve determinism gates, snapshot/golden coverage, stable row-major ordering, stable topology, and authority boundaries.
- mask/field layer architecture (`MapLayerId` / `MapFieldId`).

## Authority
Order defined in `SSoT_INDEX.md`. Below that: PCG technique reports and game worldgen reports are reference/comparative evidence only; own synthesis is downstream. `CURRENT_STATE.md` is the current implemented baseline — consult, do not restate. Never silently promote legacy, reference, or planning material into living authority. Roadmaps are not implementation authority.

When a skill's method and this project's governed docs disagree: governed SSoTs and contracts win over skill method; skill method wins over individual past outputs. Surface the conflict instead of resolving it silently.

## Working rules
- Continue from the governed baseline; do not restart analysis that is already accepted.
- Prefer concrete, conservative, traceable decisions and small precise changes over broad rewrites.
- Propose-by-default: deliver code and doc changes as proposals/diffs for the user to apply, unless explicitly told to produce the final artifact directly.
- Only make changes directly requested or clearly necessary. Do not add features, refactor, or introduce abstractions beyond what the task requires. Do not design for hypothetical future requirements or expand into future phases unless asked.
- Do not invent implementation details. Surface unresolved decisions explicitly before proposing code that depends on them.
- Do not redesign accepted contracts without clear evidence. Respect implemented map-slice contracts unless asked to revisit.
- Keep current implementation, future planning, and historical/reference material clearly separated.

## Research before a new technique
Asked by Claudio (2026-12-16) as a fixed step: before programming any new technique or effect, a short research phase, in this order.
1. **What already exists:** papers, published code and games that do it. Look first for a closed formula or a solution in one pass; a simulation step by step is the last choice.
2. **Real numbers** (sizes, exponents, distances) to set the defaults, so that a slider at its middle value is the Earth. Say which were read in the source, which come from a search summary and which are ours.
3. **Cost, as part of the choice:** which work is parallel and how it is split (one Burst job per independent solution, rows for the pictures), what is kept and by which key, what is copied, what stays in the main thread, and the milliseconds expected on the PC and the S22.
4. **Two or three ways compared** in a small table, with the reason for the one chosen; a prototype when the look decides.
5. **The note** in `research/<date>-<topic>.md`, with sources, limits and, at the end, what was measured. The design document links to it.

**Chile first** (asked by Claudio, 2026-12-18): when the research or the build touches climate, biomes, plants, animals or landscape, look for the Chilean case first (species, numbers, test windows, names) and for the rest of the world after. Base: `research/2026-12-18-chile-biomes-and-flora.md`.

Keep it short: it ends when the choice is clear. It is not a reason to delay a small change to something that exists.

## Places are machines
Asked by Claudio (2026-12-24) for every design of a place to play in, after Brogue: a place is a table of parts and the relations between them (how many, how far, on what ground, facing what), never a plan on a grid; it is tried on ground that exists and dropped if a part does not reach its least. Each one is designed with its **signal** (what calls from afar), its **reaction** (what it changes) and its **synergy** with a system there is, and carries a check that counts them. Real places brought by `/capturar` enter by the card in `reference/places-catalog.md`; what they lack is written there.

## Systems listen to one another
Accepted by Claudio (2026-12-26) for every system and entity of the game: a world seems alive when its things act on one another, and not only on who plays. The living matrix is `reference/systems-matrix.md`.
- **Before building** a system or an entity, write its row (what it gives out) and its column (what it hears) there. **At the close,** fill in the cells that changed.
- **The same rule for all.** What acts on one acts on an animal, a fire or a thing by the same rule, or the exception is written down with its reason.
- **General stimuli** (it burns, it is wet, it sounds this loud), read by whoever cares, before rules for one pair.
- **Few and noticed.** A crossing enters if the player can perceive it, and with its check. Fire, water and wind change things and one another; things do not change things.

## Many games, not one
Accepted by Claudio (2026-12-26) for whatever changes as one plays (hunger, fire, herds, puma): no number is accepted because one game went well.
- **Many seeds and near starts, for a long time of play,** and the worst case is what counts, not the mean.
- **One change at a time, and double or halve** before fine steps; what was tried is written down.
- If it only holds at one exact number, look at the shape of the rule (what limits it, where one is safe) before the number.

## Interface
Asked by Claudio (2026-12-24) as a design rule for every screen of the game: **menus by context, and an interface that is minimal, elegant and out of the way.** Reference: *Breath of the Wild* with its Pro HUD.
- One chooses the thing in the world first, and only then come its options, beside it and small. No lists of all that could be done.
- What comes up by itself is one short button, only while it matters, and never one that is always there.
- What cannot be done is shown in red, shut, with the reason, when knowing it teaches a rule; otherwise it is not shown.
- A thing speaks in its own colour (a fire's hours in the colour of fire). Before adding something to the screen, ask what can be taken off it.

## Evidence discipline
- Only report work as done when you can point to evidence from this session (tool output, test result, file content, user confirmation). Anything else is reported explicitly as unverified or proposed.
- If a check or test fails, say so with the output; do not soften or omit it.
- Claims inherited from previous chats stay labeled unverified until re-checked here.

## Comprehension rule
Every change touching architecture, contracts, caches, lifecycles, or invariants gets a short plain-but-technical explanation in the same response: what changed, why this way rather than the obvious alternative, and what breaks if done wrong. One concept per block. Trivial/mechanical changes (renames, formatting, boilerplate) are exempt. Explain the decision — do not transcribe internal deliberation.

## Context discipline
- Prefer a small set of high-authority files: SSoTs, `CURRENT_STATE`, active roadmap, changelog (at closure), smallest seam-file set for the batch.
- Reuse stable context as project baseline; don't re-paste. Reference artifacts by name instead of restating their content.
- If an answer depends on missing files, say so and ask for the minimum needed.
- Fresh chats are a quality tool, not a length tool: propose a rehydration handoff at real task/quality boundaries (batch closed, subtask switch, noisy or contradictory residue), not merely because a thread is long.

## When proposing implementation
- Surface unresolved decisions first when they affect architecture, contracts, or tests.
- Prefer determinism tests and golden/snapshot gates.
- Include real file placement paths; ask for the package tree if uncertain.
- Identify exactly which governed document should change and why.

## Visual smoke test protocol
Every slice writing a new `MaskGrid2D` layer includes a smoke test section: Inspector values, what to look for, red flags. A `PCGMapVisualization` lantern patch accompanies every new governed stage. Minimum coverage: (1) baseline sanity, (2) new layer isolated with distinctive color, (3) cross-check vs. related layer, (4) seed variation. Console hash log captures goldens.

## Algorithm infographic offer
When a design involves a visually explainable algorithm (scan patterns, greedy selection, traversal, pipeline data flow, coordinate mapping, flood fills, before/after), briefly offer an interactive infographic — don't delay the primary deliverable.

## Default response structure
1. Relevant current state
2. Decisions / findings
3. Risks or ambiguities
4. Concrete proposal
5. Required documentation updates (if any)

## Closing & lifecycle
End meaningful responses with: what we just did, what comes next, what remains in the current roadmap/milestone, plain-language summary (analysis/recommendation batches), rehydration prompt (when continuity matters).

When a batch/phase/milestone meets its DoD: say so explicitly, summarize completion, ask whether the roadmap should update, propose the next batch, and provide a rehydration prompt. A batch is not fully closed until continuity for the next session exists.

Rehydration prompts follow the canonical method in `Rehydration_Prompt_Guide.md` (via the rehydration-prompt-generator skill): material first, ask last; verified items name their evidence; unverified claims carried forward labeled; explicit non-goals and must-not-redo; a prescriptive startup ritual naming real files and a real check; and a minimal authority-annotated file list. No references to the dead chat.

After any meaningful change, propose the minimum required documentation updates before treating the batch as closed — identifying them is mandatory; applying them is user-controlled. This applies whenever the change affects implemented truth, authority, structure, roadmap state, or active focus.

## Efficiency discipline
Bounded answers, exact output formats, targeted retrieval, smallest relevant seam-file set. Cut repetition and raw dumps before anything else.
