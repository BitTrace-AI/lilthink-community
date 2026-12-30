# BitTrace LilThink

**Using .NET 10, Godot 4.8 .NET or Linux x64?** Follow the [1.2.0 portable starter guide](portable/README.md) and its [runtime schedule](portable/legal/Runtime.md). The instructions below cover the Windows 1.1.0 SDK for Unity and .NET Framework.

[Community home](../README.md) · [Start or continue](GETTING_STARTED.md) · [Choose a download](DOWNLOADS.md) · [Example source](../examples/README.md) · [Licensing](../TERMS.md)

[Host responsibilities](HOST.md) · [Standalone C#](STANDALONE.md) · [Unity](UNITY.md) · [Windows IL2CPP](IL2CPP.md)

**LilThink 1.1.0** · Windows x64 · SDK `1.1.0` · Guide revision 10

[Signing and shipping a Windows game](SIGNING.md) · Verify the runtime files for your backend, retain notices and check publisher responsibilities.

Start with [Millhaven’s baker](../showcases/millhaven/README.md). See how yesterday’s customers affect today’s price, then [give two sellers different histories](TWO-BAKERS.md) in a small C# program. Your game supplies choices, constraints and outcomes. LilThink keeps bounded personal state that you can save with the world.

The examples run offline without Forge or an LLM. NPCs adapt within the actions you define. The experimental acquired-skills prototype is outside this package. See [what four bytes of habit memory cover](CHARACTERS.md#how-small-is-a-habit) and [how Alderwick uses a subset of its city](../showcases/alderwick/README.md).

## Start with a result you can check

| I want to… | Open | What success looks like |
| --- | --- | --- |
| Test the SDK without Unity | [Run Shop in two processes](STANDALONE.md) | An unfinished delivery survives restart. Bread drops from 2p to 1p after five unsuccessful offers. |
| Try LilThink in Unity | [Install and run Two Markets](UNITY.md) | Two residents encounter a shortage. At day six Sarah favors west and Eli favors east. |
| Give this to a coding agent | [Agent instructions](AGENTS.md) | The agent builds a working example and checks that reloading produces the same result. |
| Restore gameplay and memory together | [Reopen a bakery](DECISION-SAVE.md) | Restore the chapter, scores and a partially settled price in a new process. |
| Add decisions to my game | [Decision sessions](DECISION-SESSION.md) · [C# reference](REFERENCE.md) | A pending trip and a partly filled order resume together. |
| Understand a surprising choice | [Trace a delivery](WEIGHTED-CHOICES.md) | See every option, a hard restriction, scores with and without memory, and the final choice. |

**Which example is where?** **Two Markets** and [Bridge News](NEWS.md) appear in Unity Package Manager. **Shop** ships inside the same tarball at `package/Samples~/Shop/Shop.cs`. The route and checkpoint walkthroughs are copyable examples in this guide.

## Choose the smallest integration that fits

| Game requirement | Guides |
| --- | --- |
| A choice between destinations with feedback on arrival | [Little Lockport](LOCKPORT.md) · [Several habits](ACTIVITIES.md) |
| Scored alternatives or a standing price | [Decision sessions](DECISION-SESSION.md) · [Lower-level API for existing integrations](DECISIONS.md) |
| Multiple needs and daily priorities | [Characters](CHARACTERS.md) · [Separate needs planner](NEEDS.md) |
| Visitors or large populations | [Arrivals and departures](POPULATION.md) · [Fixed schedules](SCHEDULED.md) · [Streaming](STREAM.md) · [Background routines](BACKGROUND.md) |
| Travel, interruptions and shifts | [Timelines](LIFECYCLE.md) · [History](HISTORY.md) · [Calendars](CALENDAR.md) |
| Individual reactions, witnesses and duties | [Reactions](REACTIONS.md) · [Social cues](SOCIAL.md) |

A game can use different systems for different activities. Give each decision one owner. For example, if the unified character planner already handles a grocery trip, avoid starting a second trip for that errand in a decision session.

## Before you build

[Install or upgrade the compiled SDK](COMPILED.md). The outer guides describe the `com.bittrace.lilthink-1.1.0.tgz`. Use the version in `SHA256SUMS.txt`. Keep the tarball intact, including its notices. These examples need no trained model, hosted inference or external package registry.

Read [release scope, troubleshooting and feedback](BETA.md) for tested configurations, security warnings, save compatibility and what to include in an issue report.
