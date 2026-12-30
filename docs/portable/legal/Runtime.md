# BitTrace LilThink 1.2.0 · Portable runtime schedule A

**Version 1.2 · 30 December 2026**

This schedule applies to the 1.2.0 portable C# SDK under its [game terms](Game.md) and [materials schedule](Materials.md). Title, version, update, closed-test and end-user conditions continue to apply. Use the Windows SDK and its own schedule for Unity, IL2CPP or .NET Framework. This schedule adds no engine rights.

## Covered builds

Windows x64 and glibc Linux x64 with .NET 10, including standalone games and Godot 4.8 stable .NET desktop exports. A Linux x64 dedicated server serving only the same title is included under that title. A .NET Standard 2.1 class library may integrate into these applications. It requires a supported host.

During authorized development, verify the original unsigned inputs below before packaging. During a qualifying closed test or under an effective title license, distribute only one listed managed binding with the four native libraries for the actual platform, integrated into that game. Use the net8.0 library normally selected by NuGet for .NET 10. If a supported host uses the netstandard2.1 binding instead, include only that binding. Keep file names intact. The two managed files have the same name and are alternatives.

| Path in BitTrace.LilThink.1.2.0.nupkg | SHA-256 |
| --- | --- |
| lib/net8.0/BitTrace.LilThink.dll | A301CC88956EF30E050946859345303F50B9CBA0D8AEAD09100B4FA87E4C4ADC |
| lib/netstandard2.1/BitTrace.LilThink.dll | 2FDE8718E8C41A9B92B2908953A4462BD00C3B9A49B5047C0EA5E2BA5283D93D |
| runtimes/linux-x64/native/liblilthink_core.so | 674BC0CB134DCAD3D0892EEFFBF59C6B95DDA5232923F4E3515358CBAD780EF9 |
| runtimes/linux-x64/native/liblilthink_decisions.so | 15E8BA96C646BA0FC2482EB165E31E8533C0310D91E914AC358E578D74677188 |
| runtimes/linux-x64/native/liblilthink_reactions.so | 5677B057EBCF80B66268FED8CF2D40791B65F19E6BFC8E434166A75E9186D94A |
| runtimes/linux-x64/native/liblilthink_social.so | 3A6F70D86DBCFCF41B129BD5FBFB032BE4E44A8BA207BB2E0DD3FD8603667C87 |
| runtimes/win-x64/native/lilthink_core.dll | 1377F0D2446FA6FF3E9A5CCCE08D2E4D54145A1D5F174B77183D30779B2504E5 |
| runtimes/win-x64/native/lilthink_decisions.dll | 957AE001914C707C75ACB2755E861A31DB551A9B7F2446F96B6C112EF47CE0B1 |
| runtimes/win-x64/native/lilthink_reactions.dll | 6111AC6735688E02553B53B5D760DAE3960CF190BB131736BCB5BF33922EE9F3 |
| runtimes/win-x64/native/lilthink_social.dll | 318F5576BF54342F30ACAAE9E33FC486696766A4E65280C10E63AB6796008803 |

## Export layout

- Standalone .NET 10 applications keep the five matching libraries alongside the application in its platform-specific output folder.
- Godot players and dedicated servers keep them in the exported data directory, beside the game assembly. Retain the executable, resource pack and correctly named data directory as a unit. Do not move individual plug-ins into a different version.
- Keep the application's compiled output, necessary generated dependency and runtime configuration metadata and exported resources. Only the listed BitTrace runtime files are approved. Single-file embedding, trimming or converting the binding, adding platforms and redistribution as a separate library or service require separate authorization.
- Keep SDK archives, feeds, example source, projects, editor tools, symbols, package metadata and API XML out of game distributions. Keep original SDK checksums with the development records. Existing signing responsibilities remain with the game publisher. A checksum identifies bytes and does not authenticate a publisher.

## Publisher signing

BitTrace supplies the SDK and the designated input libraries unsigned as development tools. You, the licensee releasing or testing the game, are responsible for the finished build, its testing and distribution. You must identify and meet applicable platform and storefront requirements, including any certificates, code signing, certification and submissions. You remain responsible when a publisher acts for you. BitTrace requires no certificate. We do not provide certificates, sign your game or obtain approvals for you.

For an integrated game covered by a title license or an authorized closed test, you or your authorized publisher acting on your behalf may apply Windows Authenticode signatures and timestamps to staged copies of the listed libraries that ship individually for your configuration on Windows x64. Use the signer's own authorized identity and protect the signing credentials. Do not claim BitTrace signed or endorsed your release.

Verify the original SHA-256 values above before signing. This permission covers only the signature, timestamp and file metadata strictly necessary to apply them. Preserve the code, behavior, resources, assembly identity and notices. Signing grants no additional modification rights. Do not patch, strip or relink the native libraries, repackage the SDK or distribute libraries separately.

Each individually shipped unsigned library must match its listed hash. A copy changed solely by permitted signing may have a different whole-file hash and needs no new schedule or separate BitTrace approval for signing. All other license conditions still apply.

## Required notices

Ship these three unmodified files in an accessible notices folder with each game and server distribution. Keep the three files together and preserve their names. The paths are relative to the kit or NuGet package.

| Notice | SHA-256 |
| --- | --- |
| notices/NOTICE.md | 1EE959E89627D9DB1078C89122C5BF5B16E660A2BE6ABA70A3F34491AD43D061 |
| notices/RUST-COPYRIGHT.html | 025C0DD1236493FCD5B6386B68453852E6528722BD5F8DCE5949E94D225E7A60 |
| notices/THIRD-PARTY.txt | DBB49BB02C83DDEFA5F030E93451664D96DC5A59DB52909EC5500266FEF0A220 |

Retain applicable third-party rights and notices. Developers remain responsible for their own application, engine, runtime, platform and distribution requirements. Check the license and notices for any Godot or .NET components included in the actual export. The SDK does not supply rights to those components.
