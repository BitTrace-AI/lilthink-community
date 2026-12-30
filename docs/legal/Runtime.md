# BitTrace LilThink 1.1.0 · Windows runtime schedule A

**Version 1.1 · Revision 3 · 30 December 2026**

This schedule applies to the LilThink 1.1.0 Windows x64 SDK under its [game terms](Game.md) and [materials schedule](Materials.md). The title, version, closed-test, end-user and notice conditions in those terms continue to apply. It grants no additional title, platform, update entitlement or engine rights.

## Covered configuration

Windows x64 standalone C# on .NET Framework 4.8 or Unity 6.3 LTS on Windows x64 using Mono or IL2CPP. Keep the release checksums and terms with the SDK. Verify the five original unsigned files in `package/Plugins/x86_64/` against the table before building.

## Redistribution list

Only the forms below may be distributed as part of a game under an effective title license covering this SDK version or in an authorized closed test. Include all three notices in every case. The following table identifies the five SDK inputs.

| Runtime file | Original unsigned SHA-256 |
| --- | --- |
| `BitTrace.LilThink.dll` | `EF718B1135D98C98E821FE71F4BC89F3D0AF53A56FB4F81CFA60B85C9D523A69` |
| `lilthink_core.dll` | `1377F0D2446FA6FF3E9A5CCCE08D2E4D54145A1D5F174B77183D30779B2504E5` |
| `lilthink_decisions.dll` | `957AE001914C707C75ACB2755E861A31DB551A9B7F2446F96B6C112EF47CE0B1` |
| `lilthink_reactions.dll` | `6111AC6735688E02553B53B5D760DAE3960CF190BB131736BCB5BF33922EE9F3` |
| `lilthink_social.dll` | `318F5576BF54342F30ACAAE9E33FC486696766A4E65280C10E63AB6796008803` |

**Standalone C# and Unity Mono.** Ship all five libraries. Place them beside the standalone executable. In a Unity Mono player, place the managed assembly under `Managed` and the four native libraries under `Plugins/x86_64` in the player data folder.

## Unity IL2CPP conversion

**Unity IL2CPP.** During authorized development, you may use Unity’s normal build process on the original `BitTrace.LilThink.dll`. This includes managed code stripping, generation of intermediate C++ code and metadata, ahead-of-time compilation and linking into the player. Keep the generated sources and development files within the authorized build environment.

In a covered distribution you may include the resulting compiled LilThink code and the corresponding runtime metadata solely as integrated parts of that game. In the tested player these reside in `GameAssembly.dll` and `<Game>_Data/il2cpp_data/Metadata/global-metadata.dat`. They are build-specific outputs. The original managed input hash applies before conversion. It cannot identify those outputs.

Ship the four listed native libraries in `<Game>_Data/Plugins/x86_64`. Do not include a separate `BitTrace.LilThink.dll`, generated C++ files, Unity development backups, SDK or debug output. This conversion permission applies only to the managed assembly. It does not permit modifying the four native libraries, extracting proprietary code or distributing any LilThink component for separate use.

## Publisher signing

BitTrace supplies the SDK and the five input libraries unsigned as development tools. You, the licensee releasing or testing the game, are responsible for the finished build, its testing and distribution. You must identify and meet applicable platform and storefront requirements, including any certificates, code signing, certification and submissions. You remain responsible when a publisher acts for you. BitTrace requires no certificate. We do not provide certificates, sign your game or obtain approvals for you.

For an integrated game covered by a title license or an authorized closed test, you or your authorized publisher acting on your behalf may apply Windows Authenticode signatures and timestamps to staged copies of the listed libraries that ship individually for your configuration (five for standalone and Mono, four native libraries for IL2CPP). Use the signer's own authorized identity and protect the signing credentials. Do not claim BitTrace signed or endorsed your release.

Verify the original SHA-256 values above before signing. This permission covers only the signature, timestamp and file metadata strictly necessary to apply them. Preserve the code, behavior, resources, assembly identity and notices. Signing grants no additional modification rights. The only conversion exception is the managed IL2CPP process above. Do not patch, strip or relink the native libraries, repackage the SDK or distribute libraries separately.

Each individually shipped unsigned library must match its listed hash. A copy changed solely by permitted signing may have a different whole-file hash and needs no new schedule or separate BitTrace approval for signing. All other license conditions still apply. See the [signing guide](../SIGNING.md) for verification steps.

## Required notices

Include these notices with the game in an accessible notices folder. Preserve their relative layout, text and applicable third-party rights. This requirement also applies when Unity converts the managed assembly.

| Notice path within the SDK package | SHA-256 |
| --- | --- |
| `package/Third Party Notices.md` | `5C76101EE3964BE56B03899BE704F459CC187EF86DB41012BB20B56D12F83C90` |
| `package/Documentation~/THIRD-PARTY.txt` | `4A4244DC9E1B72CA353D801C60687679A999F461981F1F1C184296A901A2C5C5` |
| `package/Documentation~/RUST-COPYRIGHT.html` | `025C0DD1236493FCD5B6386B68453852E6528722BD5F8DCE5949E94D225E7A60` |

Exclude the development archive, editor and verification code, API XML, package metadata, sample source, debug data and any unlisted BitTrace software. Follow the [materials schedule](Materials.md) for compiled application code. Engine, operating system, storefront and other licenses apply independently. Retain applicable downstream notices and restrictions.

For any other modification, additional BitTrace runtime file, SDK version or platform, obtain a matching schedule before distribution. Unity and third-party components remain subject to their separate terms. A hash identifies bytes. It cannot establish ownership, permission, publisher identity or safety.

Standalone games require no Unity runtime. Games made with Unity or another engine must separately satisfy that engine’s licensing and notice requirements. The five BitTrace libraries may never be distributed as a stand-alone SDK under a title license.
