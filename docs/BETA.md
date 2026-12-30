# Compatibility · Scope and troubleshooting

**Using .NET 10, Godot 4.8 .NET or Linux x64?** Follow the [1.2.0 portable starter guide](portable/README.md) and its [runtime schedule](portable/legal/Runtime.md). The instructions below cover the Windows 1.1.0 SDK for Unity and .NET Framework.

[Install or migrate the compiled SDK](COMPILED.md) · Windows x64 · Standalone C# or Unity Mono / IL2CPP

[Guide index](README.md) · [Unity](UNITY.md) · [Standalone C#](STANDALONE.md) · [C# reference](REFERENCE.md)

## What this release covers

| Item | Scope |
| --- | --- |
| Identity | BitTrace LilThink compiled SDK. Package `com.bittrace.lilthink@1.1.0`. Companion documentation revision 9. |
| Verified targets | Windows x64, Unity 6.3 LTS 6000.3.31f1 Mono or IL2CPP and standalone C# 8 with Visual Studio 2022 Build Tools and .NET Framework 4.8. |
| Other targets | See [1.2.0](portable/README.md) for Linux, .NET 10 and Godot. The Windows 1.1.0 package has no qualification for these targets, macOS, mobile or consoles. The managed session API is C#. |
| Runtime | Local decisions and memory. Use one simulation thread. No model training, hosted inference or remote LilThink service is required. |
| Game responsibilities | Stable IDs, allowed actions, execution, timing, feedback, presentation and storing the matching game state. |
| Compatibility | Use SaveGame and DecisionSave for a combined LDG1 record. Keep the matching field schema. Use the same package and original plan to resume an LDS1 decision checkpoint. Other LilThink systems and older game save schemas may have their own formats. Use separate test slots and keep backups. |

Read the game license and runtime schedule before shipping. Retain `package/Third Party Notices.md` and its referenced notices. Check the SDK version in `package/package.json`.

## Diagnose the first failure

| Symptom | What to check |
| --- | --- |
| Hash mismatch | Stop. Compare the inner `.tgz` against `SHA256SUMS.txt`. The outer ZIP and inner SDK have different digests. Get a verified replacement if needed. |
| Unsigned package or publisher warning | This release is unsigned. Verify provenance and follow your organization’s trust policy. If a trusted signature is mandatory, stop and report that requirement. Keep security controls enabled. |
| Compiler missing or language version rejected | Follow [Roslyn discovery](STANDALONE.md). Check `& $csc /version` and the installed .NET Framework reference assemblies. A legacy `csc.exe` can be first on PATH. |
| Missing DLL or wrong architecture | Use x64. For Shop, keep all four native DLLs beside the executable and `BitTrace.LilThink.dll`. For Unity, let the local package manage the plugins. Check for obsolete manual copies. |
| No LilThink editor menu | Read the first Console error. Verify the tarball path relative to Packages and the assembly reference. Wait for import and script compilation. |
| Shop missing from Package Manager | Two Markets and Bridge News are registered there. Extract a separate copy of the tarball and use `package/Samples~/Shop/Shop.cs` with the [standalone commands](STANDALONE.md). |
| A legal option is absent from `Available` | In weighted decisions, only the top eligible scores reach the final choice. Log the [full host menu](WEIGHTED-CHOICES.md). |
| No adaptation | Keep the same session and actor ID. Check that actual outcomes reach `Complete` or `Record`. Advance to a new period for price feedback. A favorite can stay unchanged after a lesson. |
| Duplicate or stale work | Resolve each issued trip once. Skip feedback on a skipped trip. After loading, retrieve `Pending` and the current posting again. A new posting retires the old one. |
| Checkpoint rejected | Compare tick, plan ID, seed, actor order, labels, weights, price sides and initial styles. Validate the host state too. Keep the current game alive and reload the last known-good slot. Never edit a checksum to force a load. |

## Offline and automated builds

The SDK is a local dependency. Unity itself can still attempt registry, licensing, configuration or analytics requests. Check that the editor is installed and licensed, Windows support is present and every other project dependency is available locally before an offline run. A project using only LilThink and built-in Unity modules avoids third-party package downloads.

On the tested editor, `UPM_NO_REGISTRY` and `UPM_LOG_FILE` did not reliably control registry traffic or log placement. Use explicit editor arguments `-logFile` and `-upmLogFile` with writable paths for batch diagnostics. Create the parent directories first. For a fresh test, point `UPM_CACHE_ROOT` to a new writable folder for that process. These settings do not enforce network isolation. Check the resolved dependency in `Packages/packages-lock.json` and the actual logs.

## Report a problem privately

Contact [orders@bittrace.ai](mailto:orders@bittrace.ai?subject=LilThink%20support). Include the SDK version and tarball SHA-256, OS, editor or compiler version, scripting backend and the smallest reproduction you can share. State the expected and observed result and the first relevant error. For a decision, include the actor alias, tick, allowed flags, scores, shortlist, selected action, eventual feedback and whether the result survived restart.

Use synthetic identifiers. Remove personal paths, credentials and proprietary game data. Keep production saves and full logs private unless you have approval to provide them.
