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

# LilThink 1.0.0 for Windows x64

**Legacy SDK archive.** Use the [original Windows SDK](https://github.com/BitTrace-AI/lilthink-community/releases/tag/v1.0.0) only when an existing project needs that exact build. The [original release notes](https://github.com/BitTrace-AI/lilthink-community/blob/v1.0.0/RELEASES.md), [license](https://github.com/BitTrace-AI/lilthink-community/blob/v1.0.0/LICENSE.md) and [checksums](https://github.com/BitTrace-AI/lilthink-community/blob/v1.0.0/SHA256SUMS.txt) remain available.

For new work, use [Windows 1.1.0](docs/DOWNLOADS.md) for Unity Mono, IL2CPP or standalone .NET Framework 4.8. Choose [1.2.0](docs/portable/README.md) for Linux, Godot 4.8 .NET or standalone .NET 10. When upgrading, back up the project and its saves and [test in a copy](docs/COMPILED.md). Keep matching files together.

## Try the demos

All three demos remain available at their original URLs. No SDK installation is required.

| Download | What to try |
| --- | --- |
| [Millhaven Persistence 0.12.1](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64-r4.zip) | [Advance two mornings](showcases/millhaven/README.md). Compare Cora’s actual price with her price without sales memory. |
| [Alderwick 0.8.2](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Alderwick-0.8.2-LilThink-1.0.0-Win64-r4.zip) | [Change one relationship](showcases/alderwick/README.md) and replay the incident. |
| [Bridge News](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Bridge-News.html) | Open the offline replay in a browser. Compare who hears the correction across 16 scenarios. [Explore the C# sample](docs/NEWS.md). |

[Verify the downloads](docs/DOWNLOADS.md#verify-before-opening) and follow the [Windows launch instructions](docs/DOWNLOADS.md#windows-first-launch) for the two games. Both use self-contained 1.0.0 runtime builds. Retain the supplied player and sample permissions.
