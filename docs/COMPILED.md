# LilThink 1.1.0 · compiled SDK

[Unity setup](UNITY.md) · [Standalone Shop](STANDALONE.md) · [C# contracts](REFERENCE.md) · [Save and restore](DECISION-SAVE.md)

This Windows x64 package contains one managed library, four native libraries, API documentation, one editor installer check and three editable application samples. The supported integration surface is C#. Keep the tarball intact in Unity. Standalone clients reference `BitTrace.LilThink.dll` and keep all four native libraries next to it. No runtime compilation, training or network service is needed.

## Migrate in a copy

1. Back up the project, lockfile, package and save slots. Close Unity. Replace the previous dependency using the [local package instructions](UNITY.md). Remove conflicting manual imports from the copy. Never combine old and new native libraries.
2. Use `using BitTrace.LilThink;`. The managed DLL is auto-referenced for ordinary projects. Remove obsolete runtime assembly and GUID references from the previous package. With Override References enabled, add `BitTrace.LilThink.dll` to Assembly References and keep your other required entries. Do not load two SDK versions in one project.
3. Reopen Unity. Verify the dependency is `com.bittrace.lilthink@1.1.0` from the intended local file. Run **Tools → BitTrace → LilThink → Verify Installation** and import Two Markets once in a blank test project. In an existing game, verify the old example is absent before importing another copy.
4. Test one interrupted action with an unchanged plan and game schema. Reacquire pending work from the restored session. Compare uninterrupted and restored results. Keep the prior version and original saves until the test passes. No general migration guarantee is made.

## Distribution

This SDK is proprietary. Use the game license and runtime schedule supplied with the release. Keep the editor code, SDK archive and development files out of distributed games. Retain third-party notices. Windows x64 builds are unsigned. Follow local security policy.

## Moving from the previous build

Work on a copy with backed-up saves. Remove the previous package and its manual DLL imports before installing `com.bittrace.lilthink`. Replace the previous namespace and assembly reference with `BitTrace.LilThink`. Change the old product prefix on SDK types to `LilThink`, for example `LilThinkWorld`, `LilThinkSetup` and `LilThinkDecisionSession`. Recompile all callers. Reimport samples on a clean scene. Never install both packages together, even when both say 1.0.0.

Keep the game’s IDs, field names, plans and save data unchanged. Internal format tags are retained. Test a backup in a separate slot before migrating a project. The new assembly is not a binary drop-in for older hosts. Roll back using the complete previous package and project copy if validation fails.

## Before distributing your game

[Copy and verify the three required notices](SIGNING.md#2-include-the-required-notices) beside the game before signing. A working build can be missing these files. The SDK includes a manual layout and an optional PowerShell helper.

BitTrace supplies the SDK unsigned. As the game licensee, you handle release testing, any required certificates, signing, certification and storefront submissions. [Schedule A](legal/Runtime.md#publisher-signing) permits you or your authorized publisher to sign the separately shipped DLLs for your integrated game (five for standalone or Mono, four native DLLs for IL2CPP). [Check the originals and verify your release](SIGNING.md).
