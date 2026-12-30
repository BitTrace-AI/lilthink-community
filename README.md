# BitTrace LilThink

## Small brains. Living worlds.

LilThink is a small, offline AI brain for game characters. Your game gives an NPC choices and reports what happened. LilThink keeps that character’s experience, so yesterday’s sale can change tomorrow’s price, even after the player saves and quits.

**Start with ordinary C#.** Choose [Linux, Godot 4.8 or modern .NET](docs/portable/README.md) for LilThink 1.2.0 on Windows or Linux x64. Choose the Windows 1.1.0 SDK for Unity 6.3 LTS with Mono or IL2CPP or for .NET Framework 4.8. Your game owns the world, rules and rendering. Use the matching runtime files from your chosen SDK. Unity IL2CPP embeds the managed code in the game.

[**Windows Framework sample**](docs/STANDALONE.md) · [**Give this to a coding agent**](AGENTS.md) · [Integration guide](docs/HOST.md) · [Unity setup](docs/UNITY.md) · [IL2CPP builds](docs/IL2CPP.md) · [Downloads and hashes](docs/DOWNLOADS.md) · [Community discussions](https://github.com/BitTrace-AI/lilthink-community/discussions)

[**Linux, Godot and .NET 10 kits**](docs/portable/README.md) · [**Try Bridge News offline**](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Bridge-News.html) · [**Windows 1.1.0 SDK**](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.1.0/LilThink-1.1.0-Win64.zip) · [Play Millhaven](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64-r4.zip) · [Play Alderwick](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Alderwick-0.8.2-LilThink-1.0.0-Win64-r4.zip)

**Just trying the demos?** Alderwick and Millhaven include their own runtime. Bridge News runs offline in a browser. All three downloads stay at their original links, even though the 1.0.0 SDK is now a legacy archive. You can try them without installing any SDK.

Free to try. No sign-up or activation. Review the [portable terms](docs/portable/legal/Game.md), [Windows 1.1.0 terms](docs/legal/Game.md) or [player license](docs/legal/Players.md) before use. Use the [ZIP checksums](docs/DOWNLOADS.md#verify-before-opening) and [how to run the games on Windows](docs/DOWNLOADS.md#windows-first-launch) for these unsigned ZIPs.

**Start in Millhaven.** Cora the baker sold bread to every eligible customer yesterday. Today she asks **1p**. With the same stock and goals but no memory of those sales, she would ask **2p**.

[**Play Millhaven**](showcases/millhaven/README.md) · [**Watch Alderwick**](showcases/alderwick/README.md) · [**Try two bakers in C#**](docs/TWO-BAKERS.md)

[![Millhaven on day five. The Bread panel shows Cora’s current price of 1p and fresh quote of 2p.](assets/millhaven.png)](showcases/millhaven/README.md)

Open **Shop prices**, advance two mornings and select **Bread**. Yesterday, all 56 eligible customers bought bread. **Fresh** recalculates one quote without Cora’s experience. Only **Now** is charged. [Follow the flour from mill to bakery →](showcases/millhaven/README.md)

**Quit halfway through a trading day.** [Reopen the bakery in a second process](docs/DECISION-SAVE.md). One refusal before the save and four after it count as five. The baker remembers them even after the game closes.

## One pricing rule. Two different bakers.

Give Mara and Jo identical stalls. Start both at 2p. Report five refusals to Mara and five sales to Jo. Save and reload before opening the next day.

| Baker | Yesterday | Today | Today without memory |
| --- | --- | --- | --- |
| Mara | 0 of 5 sold | **1p** | 2p |
| Jo | 5 of 5 sold | **2p** | 2p |

[Run this small C# example](docs/TWO-BAKERS.md) and change only Jo’s sales. Set her sales to zero and both bakers ask 1p. The example supplies the sales counts. LilThink supplies the quotes. The same code handles both people.

## What you can reuse

A fixed quest price is easy to script. The work adds up when each shopkeeper, courier and resident needs a personal history that survives a save. LilThink gives you tested building blocks for those decisions.

| Your game | LilThink |
| --- | --- |
| Set stock, permitted prices and who can actually buy. | [Post a price](docs/DECISION-SESSION.md) and track eligible offers for its owner. |
| Define routes, close a narrow gate and move the courier. | [Rank eligible routes](docs/WEIGHTED-CHOICES.md) and show where memory affected the score. |
| Decide who saw an incident and what actions are allowed. | [Choose a response](docs/REACTIONS.md) using traits, experience and [social cues](docs/SOCIAL.md). |
| Choose which game fields to save and where the file goes. | [Save and reopen one record](docs/DECISION-SAVE.md) with those fields, the tick, open offers and pending decisions. |

**How small?** A core habit uses [four bytes of preference memory](docs/CHARACTERS.md#how-small-is-a-habit) per character per activity. Character state, pending actions, other systems and your world use additional space. LilThink keeps bounded state. Saving a preference does not require a permanent log of every event.

**What can an NPC learn?** A resident can [switch markets after failed visits](docs/LOCKPORT.md) and keep that preference when the parking lot reopens. Your game defines the available actions. This release does not teach a character a new profession or invent a recipe. Experimental acquired skills are outside this SDK.

**Do I need Forge?** Both demos and the SDK examples run locally without an LLM, a trained model or a cloud service. Forge is a separate, optional product. These examples use LilThink’s built-in decisions.

## Family ties and player choices

Imagine you bring the miller’s runaway horse home. His sister Mara runs the bakery. What does she say when you walk in?

- **She hasn’t heard.** “The usual?”
- **She’s heard a rumor.** “Was that you chasing a horse down Market Street?”
- **Her brother told her himself.** “Take a loaf for the road. Thanks for helping my brother.”

Your game keeps the family tree and player history. Use [gossip and trust](docs/NEWS.md) to track what Mara has heard and how much she believes. Turn that knowledge into [weighted choices](docs/WEIGHTED-CHOICES.md) such as greeting you, asking a question or offering a gift. LilThink selects an allowed response. Your game supplies the words and hands over the bread.

## See a city respond in Alderwick

[![Rio flees after a bad experience and freezes under neutral feedback](assets/alderwick-memory.png)](showcases/alderwick/README.md)

Rio froze the first time a crowd gathered. When it happens again, Rio **flees**. With neutral feedback, Rio **freezes again**. In this comparison 12 of 32 staff changed their response. Feedback changed for the whole group.

[Alderwick](showcases/alderwick/README.md) tracks 100,000 persistent residents and shows a subset in street detail. The incident involves 32 people. The city count measures persistent identities. It gives no frame-rate guarantee.

## One decision API across hosts

| Start here | What you need | What you can verify |
| --- | --- | --- |
| [Mara's Bakery](docs/portable/README.md) | .NET 10 on Windows or glibc Linux x64, optionally Godot 4.8 .NET | Compare tomorrow's price with and without memory after a restart. |
| [Standalone Shop](docs/STANDALONE.md) | Windows x64, .NET Framework 4.8, C# 8 compiler and PowerShell 7 for the walkthrough | A delivery survives a process restart. No Unity installation is required. |
| [Bridge News](docs/NEWS.md) | Standalone C# or Unity 6.3 LTS with Mono or IL2CPP on Windows x64 | Follow one bridge closure through gossip, radio and two TV stations. Compare who changes route when the correction arrives. |
| [Two Markets](docs/UNITY.md) | Unity 6.3 LTS with Mono or IL2CPP on Windows x64 | Two residents form different habits after the same shortage. |
| [Play the showcases](docs/DOWNLOADS.md) | A Windows x64 PC with compatible graphics | Play the compiled games without installing the Unity editor, a compiler or a shell. |

The showcases are self-contained. Use the five matching files from the SDK for your own integration. The supported API is C#. Godot uses the .NET editor. Unreal and additional platforms remain unverified. See [where LilThink fits](docs/HOST.md) before planning an integration.

## Try one decision in your game

- **.NET 10 or Godot** · [Save and reload a bakery](docs/portable/README.md).
- **Windows Framework** · [Run Shop](docs/STANDALONE.md) and finish a pending delivery in a second process.
- **Unity** · [Import Two Markets](docs/UNITY.md) and follow Sarah and Eli through the same shortage.
- **Coding agent** · [Use these instructions](AGENTS.md) with the prompt below.

> Run the two-baker exercise using the verified SDK. Change only Jo’s sales. Show both quotes with and without memory, then verify a process restart with Shop. Identify which code I could reuse and which rules my game still owns.

[Example source](examples/README.md) · [C# reference](docs/REFERENCE.md) · [All guides](docs/README.md) · [Continue an existing game](docs/GETTING_STARTED.md#continue-an-existing-game)

## What are your characters learning?

[Ask a question](https://github.com/BitTrace-AI/lilthink-community/discussions/categories/q-a) · [Show what you built](https://github.com/BitTrace-AI/lilthink-community/discussions/categories/show-and-tell) · [Suggest an improvement](https://github.com/BitTrace-AI/lilthink-community/discussions/categories/ideas)

Did your shopkeeper change prices after a slow day? Share the choices, what happened and what the character did next. [Search past discussions](https://github.com/BitTrace-AI/lilthink-community/discussions) or [give your coding agent the search guide](SUPPORT.md#search-with-a-coding-agent).

## Free to develop. Licensed per game.

Private game development is free for teams of any size. Use your group’s worldwide gross revenue plus qualifying funding for the 12 months before the first release containing LilThink or covered example code. Public demos, open tests and early access count. If your game already shipped, use the first release that includes either. Under $200,000, an Indie title can ship free. Professional costs $995 per title and Studio costs $2,995. Enterprise terms are negotiated. No royalties, seat fees or per-NPC charges.

[Find your tier](TERMS.md) · [License](LICENSE.md) · [Request an invoice or quote](mailto:orders@bittrace.ai?subject=LilThink%20licensing)

This repository contains documentation, screenshots and two editable examples. The proprietary SDK and players are separate, unsigned downloads. For paid tiers, request an invoice or quote from [orders@bittrace.ai](mailto:orders@bittrace.ai?subject=LilThink%20licensing). Payment of a Professional or Studio invoice covers that title.

[Release notes](RELEASES.md) · [All guides](docs/README.md) · [Support](SUPPORT.md) · [Report a security concern](SECURITY.md)
