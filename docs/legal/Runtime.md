# BitTrace LilThink 1.0.0 · Runtime schedule A

**Version 1.0 · Revision 2 · 30 December 2026**

This schedule is part of the [game terms](Game.md). It covers BitTrace LilThink 1.0.0 for Windows x64. Keep this schedule and the release checksums with your copy of the SDK.

## Covered configuration

Windows x64 standalone C# on .NET Framework 4.8 or Unity 6.3 LTS Mono. The five original unsigned file hashes apply to both. No other OS, engine or backend is qualified here.

## Redistribution list


Only these five BitTrace runtime libraries may accompany an integrated licensed game under an effective title license or an authorized closed test. The source directory in the tarball is `package/Plugins/x86_64/`. Preserve the binaries except for the publisher signing expressly permitted below. Unity places the managed assembly under `Managed` and the four native files under `Plugins/x86_64` in the player data directory. For standalone use, place all five beside the executable.

| Runtime file | Original unsigned SHA-256 |
| --- | --- |
| `BitTrace.LilThink.dll` | `EF718B1135D98C98E821FE71F4BC89F3D0AF53A56FB4F81CFA60B85C9D523A69` |
| `lilthink_core.dll` | `1377F0D2446FA6FF3E9A5CCCE08D2E4D54145A1D5F174B77183D30779B2504E5` |
| `lilthink_decisions.dll` | `957AE001914C707C75ACB2755E861A31DB551A9B7F2446F96B6C112EF47CE0B1` |
| `lilthink_reactions.dll` | `6111AC6735688E02553B53B5D760DAE3960CF190BB131736BCB5BF33922EE9F3` |
| `lilthink_social.dll` | `318F5576BF54342F30ACAAE9E33FC486696766A4E65280C10E63AB6796008803` |

## Publisher signing

BitTrace supplies the SDK and these five libraries unsigned as development tools. You, the licensee releasing or testing the game, are responsible for the finished build, its testing and distribution. You must identify and meet applicable platform and storefront requirements, including any certificates, code signing, certification and submissions. You remain responsible when a publisher acts for you. BitTrace requires no certificate. We do not provide certificates, sign your game or obtain approvals for you.

For an integrated game covered by a title license or an authorized closed test, you or your authorized publisher acting on your behalf may apply Windows Authenticode signatures and timestamps to staged copies of any of the five libraries above. Use the signer's own authorized identity and protect the signing credentials. Do not claim BitTrace signed or endorsed your release.

Verify the original SHA-256 values above before signing. This permission covers only the signature, timestamp and file metadata strictly necessary to apply them. Preserve the code, behavior, resources, assembly identity and notices. It does not permit patching, stripping, relinking, repackaging the SDK or distributing libraries separately.

An unsigned copy must match the listed hash. A copy changed solely by permitted signing may have a different whole-file hash and needs no new schedule or separate BitTrace approval for signing. All other license conditions still apply. See the [signing guide](../SIGNING.md) for verification steps.

## Required notices

Include these notices with the game in an accessible notices folder. Preserve their relative layout, text and applicable third-party rights. These notice files are separate from the five libraries.

| Notice path within the SDK package | SHA-256 |
| --- | --- |
| `package/Third Party Notices.md` | `546D70DF132987111CB12BB85B0CB92F21231DA03BA9DF52D4923166C17037BC` |
| `package/Documentation~/THIRD-PARTY.txt` | `4A4244DC9E1B72CA353D801C60687679A999F461981F1F1C184296A901A2C5C5` |
| `package/Documentation~/RUST-COPYRIGHT.html` | `025C0DD1236493FCD5B6386B68453852E6528722BD5F8DCE5949E94D225E7A60` |

Exclude the development archive, editor and verification code, API XML, package metadata, sample source, debug data and any unlisted BitTrace software. Follow the [materials schedule](Materials.md) for compiled application code. Engine, operating system, storefront and other licenses apply independently. Retain applicable downstream notices and restrictions.

If your build makes any other change to a listed binary, uses a different release or requires other runtime files, obtain a matching schedule before distribution. A hash identifies bytes. It cannot establish ownership, permission, publisher identity or safety.

Standalone games require no Unity runtime. Games made with Unity or another engine must separately satisfy that engine’s licensing and notice requirements. The five BitTrace libraries may never be distributed as a stand-alone SDK under a title license.
