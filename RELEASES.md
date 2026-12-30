# LilThink 1.2.0 for Linux, Godot and modern .NET

[Choose a starter and verify its SHA-256](docs/portable/README.md) · [Game terms](docs/portable/legal/Game.md) · [Shipping](docs/portable/SHIPPING.md)

The three downloads share one local C# package. Start with a small bakery, save a character’s experience and compare a fresh quote after reopening the game. The checkpoint guide covers matching the game and news when they use separate files.

- Linux x64 standalone and modern .NET applications use .NET 10. The modern kit includes an optional .NET Standard 2.1 example.
- Godot 4.8 stable .NET includes a C# project and presets for Windows and Linux desktop and a Linux dedicated server.
- Linux testing used Ubuntu 24.04 x64 in WSL2. Physical Steam Deck controls, graphics and suspend or resume have not been qualified.

Choose the matching SDK and keep its files together. Windows Unity and .NET Framework integrations continue to use 1.1.0. Keep existing saves backed up and test migration on a copy before changing a live project.

# LilThink 1.1.0 for Windows x64

[Get the SDK](docs/DOWNLOADS.md) · [Unity quickstart](docs/UNITY.md) · [Standalone C#](docs/STANDALONE.md)

**Windows IL2CPP support.** Unity 6.3 LTS developers can now use Mono or IL2CPP. See [the build walkthrough](docs/IL2CPP.md), [Schedule A](docs/legal/Runtime.md) and [signing guide](docs/SIGNING.md). The staged IL2CPP player includes four native LilThink DLLs, converted managed code, matching metadata and three notices. Leave generated C++, loose managed assemblies and development backups out of the player.

The five original runtime libraries match 1.0.0 Distribution 7. The managed assembly version remains 1.0.0.0. Update the complete SDK for the new package version, verification helper and terms. Existing save formats, title tiers and signing responsibilities are unchanged. The two showcase downloads and offline Bridge News replay remain at their original versions.

## Previous release

The following notes describe 1.0.0 only. Retain the terms supplied with that SDK. The IL2CPP instructions above apply to 1.1.0.

# LilThink 1.0.0 for Windows x64

[Community](README.md) · [Downloads and checksums](docs/DOWNLOADS.md) · [Install or upgrade](docs/COMPILED.md)

**1.0.0 · Windows x64 SDK and separate showcases** · [License](LICENSE.md)

The SDK runs without an engine through its standalone C# interface. The Unity integration is optional. Download the SDK and games directly. No sign-up or activation is required. Choose the game ZIPs ending in `-r4.zip`. Both now include `START HERE.txt` beside the executable with [Windows launch help](docs/DOWNLOADS.md#windows-first-launch). The SDK includes Bridge News. The game downloads demonstrate earlier builds and do not include the Bridge News scenario. The SDK includes instructions and an optional PowerShell helper for packaging notices. Both game ZIPs have updated support contacts. The game binaries are unchanged. Use the [current checksums](docs/DOWNLOADS.md).

BitTrace supplies the SDK unsigned. As the game licensee, you handle release testing, any required certificates, signing, certification and storefront submissions. [Schedule A](docs/legal/Runtime.md#publisher-signing) permits you or your authorized publisher to sign staged copies of the five listed DLLs for your integrated game. [Check the originals and verify your release](docs/SIGNING.md).

## Guide updates

[Town news](docs/NEWS.md#state-and-compatibility) explains when to store a separate synchronized news snapshot. Use the [working profiles](docs/EXAMPLE-PROFILES.md) for the four advanced guides. Two Markets has a shortage on days 3–5 of its six-day run. Shop counts five eligible shoppers who declined. The SDK runtime files and r4 games are unchanged.

## Bridge News

[Get the offline replay](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Bridge-News.html) or [run the sample](docs/NEWS.md) in C# or Unity. Watch a false report spread and see which listeners hear the correction. The replay is for local evaluation. [Schedule B](docs/legal/Materials.md) covers the C# sample.

## First LilThink build

Install `com.bittrace.lilthink@1.0.0`. Each game includes its own runtime. Use matching libraries from the SDK for development. Earlier integrations need the new package, assembly, namespace and type prefixes. [Recompile in a copy](docs/COMPILED.md). Preserve all existing IDs, serialized field names and configuration schema tags. Earlier saves may contain historical display text.

## Choose a starting point

| Download | What to try |
| --- | --- |
| [Millhaven Persistence 0.12.1](showcases/millhaven/README.md) | Advance two mornings. Compare Cora’s actual price with her price without sales memory. |
| [Alderwick 0.8.2](showcases/alderwick/README.md) | Change one relationship, replay the incident and compare learned responses with neutral feedback. |
| [LilThink 1.0.0 SDK](docs/GETTING_STARTED.md) | Run Shop in two processes, import Two Markets or try [Bridge News](docs/NEWS.md). Then try [two bakers](docs/TWO-BAKERS.md). |

The games keep their own version numbers. Both use LilThink 1.0.0. The SDK includes a compiled managed assembly, four native libraries, XML API documentation, the Unity installation check and editable host samples. The supported developer interface is C#.

## Upgrade in a copy

Keep each game and save set together. Use a fresh extraction and new slots. Back up projects, dependencies and saves. Replace older source imports and adjust assembly references using the [migration guide](docs/COMPILED.md). Do not mix runtime files or copy SDK components out of the games.

[SaveGame and DecisionSave](docs/DECISION-SAVE.md) capture a session, simulation tick and the game fields you declare. Session-only saves still use LDS1. Your host supplies stable IDs, game validation, storage and recovery. Test a restart before adopting an existing save.

## Scope

Windows x64, Unity 6000.3.31f1 Mono and standalone C# 8 on .NET Framework 4.8. The desktop exercises cover repeated decisions and exact continuation. The city tracks 100,000 residents. A local incident involves 32 participants. Rendering and simulation costs depend on your game. Linux and IL2CPP are unqualified for this release.

These unsigned files require a permitted Windows environment. See [first launch](docs/DOWNLOADS.md#windows-first-launch), [troubleshooting](docs/BETA.md) and [support](SUPPORT.md).
