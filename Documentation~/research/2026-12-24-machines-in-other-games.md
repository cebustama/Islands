# Machines in other games

Research, not authority. 2026-12-24. Asked by Claudio: which other games do something like the machines of Brogue? Dwarf Fortress, Terraria, Minecraft, others?

**Short answer:** almost all write places as data with rules for where they go. Of the three he named, **Terraria is the nearest in method**. None of those seen joins at once relations to the ground, a signal from afar and a reaction; that is what NoiseLab's places try.

| Game | Like a machine? | What it does | What is worth taking |
| --- | --- | --- | --- |
| **Dwarf Fortress** | in part | places come out of a simulated history: a ruin is there because somebody destroyed it. The locals say where something is by direction and days on foot, only the region, or that they do not know | the cause before the place; directions with doubt in them |
| **Terraria** | yes, in the method | tries a point, checks ground and room, and if it fails tries again or gives up. The pyramid wants pure sand, near the middle of a dune, 220 tiles from another. The sword shrine has 1 chance in 3 of a shaft up to the surface | a signal that is not always there |
| **Minecraft** | in part | pieces that fit by their joints, over a large grid with least distances and zones that shut others out. It looks at biome and height, and bends the ground to the building | exclusion by groups; the eye of ender gives only a direction |
| **Valheim** | in part | a table of what each place asks: biome, height, slope around, group, priority | the slope measured in a radius |
| **Caves of Qud** | in the story | picks a fact of the life of a sultan and then makes up a cause | a chain told backwards |
| **Unexplored 1 and 2** | yes, in the chain | loops of lock and key, with hard and soft locks | soft locks: one can pass, at a cost |
| **Dungeon Crawl Stone Soup** | by hand | rooms drawn by hand; sounds that tell how far, not where | a signal by bands |
| **Cogmind** | in part | rooms by hand that shut one another out | groups |

**Rewards that even out.** Slay the Spire (from a search summary): a rare card starts 5 points down and gains 1 for each common one offered; potions start at 40 % and move 10 up or down. Terraria's floating islands give their first four things in turn.

## What it leaves for us
1. A chain is **one machine of two places**; put the last one first, and lock softly.
2. The area of the story: **its middle is moved by the seed and it always holds the place.** Done in 0.14.32.
3. A vestibule is a part a place can demand, like any other.
4. Evening out in two levels: a cycle shuffled by the seed for the world; a count as one plays would need its own state, or the same seed would stop giving the same world.
5. One try for each region, with groups that shut one another out.

## Sources
Mostly read through a summariser, so the figures may lack context. Read whole: Grinblat and Bucklew 2017 (http://www.pcgworkshop.com, `grinblat2017subverting.pdf`) and two files of the code of DCSS (`lm_tmsg.lua`, `sewer.des`). Others: minecraft.wiki (Structure set, Jigsaw Block, Explorer Map, Eye of Ender); terraria.wiki.gg (Enchanted Sword Shrine, Pyramid, Floating Island, World generation); Jotunn, `LocationConfig` (Valheim); wiki.cavesofqud.com (Historic site); dwarffortresswiki.org (Lair, Quest); boristhebrave.com (Unexplored; lock and key); gamedeveloper.com (Unexplored 2); gridsagegames.com, 2017-01; slaythespire.wiki.gg (Potions).

**Failed:** Dwarf Fortress wiki on world generation, sites and caves (429), which leaves its placement as the weakest row; Valheim's Vegvisir (402). **Not looked at:** Spelunky, RimWorld, NetHack, No Man's Sky, Noita.
