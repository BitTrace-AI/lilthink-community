# Get started with LilThink

**Using .NET 10, Godot 4.8 .NET or Linux x64?** Follow the [1.2.0 portable starter guide](portable/README.md) and its [runtime schedule](portable/legal/Runtime.md). The instructions below cover the Windows 1.1.0 SDK for Unity and .NET Framework.

[Home](../README.md) · [Package selection](DOWNLOADS.md) · [SDK index](README.md)

Read [where LilThink fits](HOST.md). Start with [Shop in standalone C#](STANDALONE.md) or skip to [Unity setup](UNITY.md). For either path, [download the free development kit](DOWNLOADS.md).

**Prefer a visual walkthrough?** Start with [Cora’s bread price](../showcases/millhaven/README.md). Compare **Now** with **Fresh** at the same stock and goal. Then [try two bakers in C#](TWO-BAKERS.md). You can test whether a choice changed because of experience before you connect a scene.

## Prompt for your agent

> Use the approved Windows x64 LilThink kit. Verify its identity and check my target. In an isolated working folder, run a supplied sample. Show me one character's choices before and after feedback, then resume unfinished work and compare the result. Identify which rules I own. Ask before replacing any existing integration.

## Pick one starting point

| Goal | First action | Pass condition |
| --- | --- | --- |
| See a character respond | Open [Alderwick](../showcases/alderwick/README.md) | Toggle trust and observe Help versus Watch. |
| See an economy respond | Open [Millhaven](../showcases/millhaven/README.md) | See the stalled flour deal recover, then compare Fresh with Now. |
| Try C# without Unity | [Compile Shop](STANDALONE.md) | The second process finishes the first process's delivery. |
| Explore different sources of news | [Run Bridge News](NEWS.md) | A correction changes two routes. One neighbor checks the sign and learns which source to trust. |
| Try Unity | [Install the local tarball](UNITY.md) and import Two Markets | Two residents react differently after different outcomes. |

For either developer path, first [verify and extract the SDK ZIP](DOWNLOADS.md). Run SDK guide commands in its extracted folder, where the tarball and checksum files sit together. The repository's docs folder contains reading copies only.

## Integrate one choice

1. Pick an event in your game, such as a courier accepting a job. Use stable identities for the courier, decision and alternatives.
2. Supply a legal set and a reason for each blocked option. Inspect [the route trace](WEIGHTED-CHOICES.md). Test a hard limit before varying feedback.
3. Execute the choice in your world. Separate an attempted failure from an interruption. [Finish or cancel](DECISION-SESSION.md) once.
4. Compare the next decision against a fresh actor under the same conditions. A legal action can stay the same even when its score changes.
5. [Save the game fields and decision session](DECISION-SAVE.md) during a pending action. Resume in a clean process with the same plan, world and tick. Compare the action, resulting stock or position, feedback count and next choice.

## Continue an existing game

Read the [compiled SDK migration steps](COMPILED.md). Identify the installed SDK and existing save format. Retain a copy of both. Use that version's guide to reproduce the current result first. Review [release differences](../RELEASES.md) before testing a change in a separate slot. An LDS1 checkpoint covers its session only. LDG1 adds the tick and declared game fields. Persist other LilThink systems and game data separately as needed. No cross-version migration is promised.

[API reference](REFERENCE.md) · [Troubleshooting](BETA.md) · [Report a result](../SUPPORT.md)
