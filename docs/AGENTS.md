# Integrate LilThink into this project

**Using .NET 10, Godot 4.8 .NET or Linux x64?** Follow the [1.2.0 portable starter guide](portable/README.md) and its [runtime schedule](portable/legal/Runtime.md). The instructions below cover the Windows 1.1.0 SDK for Unity and .NET Framework.

[Host responsibilities](HOST.md) · [Start without Unity](STANDALONE.md) · [Search community answers](../SUPPORT.md#search-with-a-coding-agent)

Use `com.bittrace.lilthink@1.1.0` and `BitTrace.LilThink`. Recompile older integrations. Keep game IDs, save fields and schema tags unchanged. Never combine DLLs from different builds.

[Download and verify the SDK](DOWNLOADS.md) first. Run commands from the extracted SDK folder. Use the five matching DLLs from this version.

[Install or migrate the compiled SDK](COMPILED.md) · Windows x64 · Standalone C# or Unity Mono / IL2CPP

For game data and decisions in one checkpoint, start with [SaveGame](DECISION-SAVE.md).

[Guide index](README.md) · Windows x64 compiled SDK · `com.bittrace.lilthink@1.1.0`

Start with the user's game and its build target. Use the local tarball and the accompanying guides. Preserve existing assets, save slots and package dependencies. Respect the license and keep proprietary SDK inputs within the authorized team.

## 1. Establish a working baseline

- **Ordinary C#** — follow [Shop](STANDALONE.md). The commands locate Roslyn even if `csc.exe` is missing from PATH. Run both processes. Expect a resumed price of 1p and a fresh price of 2p.
- **Unity** — follow [Unity installation](UNITY.md). Look for an existing `com.bittrace.lilthink` dependency or manual DLL import first. Resolve duplicate or customized installations before adding anything. Verify the package digest and run the editor check. Expect Sarah to favor east 3/5.
- Report a platform, toolchain or trust blocker with the first relevant error. Preserve security settings. Use [troubleshooting](BETA.md) before changing the project.

## 2. Connect one real decision

For a new weighted choice or price read [Decision sessions](DECISION-SESSION.md), then use the [signature tables](REFERENCE.md). For needs and schedules start with [Characters](CHARACTERS.md). For existing `LilThinkWorld` integrations see [Little Lockport](LOCKPORT.md) and [Decisions v1](DECISIONS.md).

1. Map stable actor IDs, named activities and ordered options to game objects. Keep display names separate. Keep the session alive between decisions and dispose it at the end of its timeline.
2. Have the game determine reachability, stock, funds and restrictions. Supply each legal flag explicitly. Preserve the full menu with scores and restriction reasons for debugging. For weighted calls, `Available` is the highest-scoring eligible subset. See [the route trace](WEIGHTED-CHOICES.md).
3. Execute the returned action. If the trip was skipped, defer. If it started, resolve it once on the actual outcome. Use `Cancel()` when no lesson is possible. For standing prices, record eligible transactions and post again at the next period.
4. Persist the host state and LilThink bytes at the same tick. On restart validate and reconnect to the original pending work. Keep the old session until the new state passes validation. Use a new save slot for an incompatible schema.

## 3. Prove it works

- Show a legal choice and a high-scoring forbidden alternative. Change one world input and record the effect.
- Compare the decision to a fresh session at identical inputs. Distinguish a memory effect from a changed menu, inventory or schedule. Report ties or unchanged results honestly.
- Exit with a trip pending. Relaunch, resume and compare final host state and LilThink bytes with uninterrupted play. Test rejection of a changed tick or corrupt checkpoint and recovery with the valid one.
- Report changed files, SDK digest, target, commands, expected and observed results and any limits. Separate host rules, SDK decisions and presentation. Leave out credentials, personal paths, private save data and proprietary assets.
