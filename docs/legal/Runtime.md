# BitTrace LilThink 1.0.0 · Runtime schedule A

**Version 1.0 · 29 December 2026**  
This schedule is part of the [game terms](Game.md). It covers BitTrace LilThink 1.0.0 for Windows x64. Keep this schedule and the release checksums with your copy of the SDK.

## Covered configuration

Windows x64 standalone C# on .NET Framework 4.8 or Unity 6.3 LTS Mono. The same five binary hashes apply to both. No other OS, engine or backend is qualified here.

## Redistribution list


Only these five BitTrace runtime libraries may accompany an integrated licensed game under an effective title license or an authorized closed test. The source directory in the tarball is `package/Plugins/x86_64/`. Preserve the binaries. Unity places the managed assembly under `Managed` and the four native files under `Plugins/x86_64` in the player data directory. For standalone use, place all five beside the executable.

| Runtime file | SHA-256 |
| --- | --- |
| `BitTrace.LilThink.dll` | `F99FDE2BBD162268CA05F0BE963764B36BB57C1E42792F679B23AA69EEF1185F` |
| `lilthink_core.dll` | `0BFE7E49B92A3214D1476B6DB7CB64A559B0F763F33145C09BEA1B61DA18B670` |
| `lilthink_decisions.dll` | `FB6614896B4BC3B695DD7A8919A306A479D750DC08F7866832B6D04F11D421A2` |
| `lilthink_reactions.dll` | `6C4C33EE2DE3EF313189EEAA73097B0064F69E3C8EEBDCA4A176F5790002E476` |
| `lilthink_social.dll` | `69835C8F85F1837C6DDF666F951937B127489032D6AE7FA3B6FB9F192731C2B3` |

Include these notices with the game in an accessible notices folder. Preserve their relative layout, text and applicable third-party rights. These notice files are separate from the five libraries.

| Notice path within the SDK package | SHA-256 |
| --- | --- |
| `package/Third Party Notices.md` | `A13D5E58F3FBD2613C8B5AA48FC9A41DE3DD994ADB384155AD997548E45DB1B3` |
| `package/Documentation~/THIRD-PARTY.txt` | `4A4244DC9E1B72CA353D801C60687679A999F461981F1F1C184296A901A2C5C5` |
| `package/Documentation~/RUST-COPYRIGHT.html` | `025C0DD1236493FCD5B6386B68453852E6528722BD5F8DCE5949E94D225E7A60` |

Exclude the development archive, editor and verification code, API XML, package metadata, sample source, debug data and any unlisted BitTrace software. Follow the [materials schedule](Materials.md) for compiled application code. Engine, operating system, storefront and other licenses apply independently. Retain applicable downstream notices and restrictions.

If your build changes or strips a listed binary, uses a different release or requires other runtime files, get a matching schedule before distribution. A hash identifies bytes. It cannot establish ownership, permission, publisher identity or safety.

Standalone games require no Unity runtime. Games made with Unity or another engine must separately satisfy that engine’s licensing and notice requirements. The five BitTrace libraries may never be distributed as a stand-alone SDK under a title license.
