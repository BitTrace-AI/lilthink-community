# Unity quickstart · Two Markets

To explore how news travels, import **Bridge News** from the same Samples tab. Follow the [Bridge News guide](NEWS.md) for the scene setup and expected results. See [Schedule B](legal/Materials.md) for example permissions.

[Download and verify the SDK](DOWNLOADS.md) first. Run commands from the extracted SDK folder. [Upgrading a project](COMPILED.md) requires all five matching DLLs.

[Guide index](README.md) · [Decision sessions](DECISION-SESSION.md) · [Troubleshooting](BETA.md)

**Supported setup** — Unity 6.3 LTS `6000.3.31f1` on Windows x64, with Windows desktop build support and either Mono or [IL2CPP](IL2CPP.md). Start with a working, licensed editor. For a first test use a blank 3D project. The scene only needs an empty GameObject and the Console.

## Install once

1. Close the editor. Open PowerShell 7 in the extracted SDK folder and check the tarball. The expected value is the SHA-256 of the inner SDK, distinct from any ZIP checksum.

~~~powershell
$archive = 'com.bittrace.lilthink-1.1.0.tgz'
$expected = 'AEA92D5AE3F13A0557CFA3971E170B6B33DB4C01E896A198679F597FB8BB6417'
if ((Get-FileHash -Algorithm SHA256 -LiteralPath $archive).Hash -ne $expected) {
    throw 'SDK hash mismatch. Stop and obtain a verified copy.'
}
"Verified $archive"
~~~

2. Check the project for `com.bittrace.lilthink` in `Packages/manifest.json`, a manual `Assets/LilThinkLive` folder or separately copied LilThink DLLs. Reuse an exact existing installation. Resolve any conflicting installation with the project owner.
3. Place the intact `.tgz` inside a folder named `LocalPackages` at the project root, beside `Assets` and `Packages`. Keep that file there while the project uses it. Avoid importing loose SDK files into Assets.
4. Choose **one** installation method.

**Package Manager** — open Unity, go to **Window → Package Manager**, choose **+ → Install package from tarball** and select the local file. Wait for compilation.

**Manifest** — with Unity closed, merge only the dependency entry shown below into the existing `dependencies` object. Preserve other entries and valid JSON punctuation. The path is relative to the Packages directory.

~~~json
{
  "dependencies": {
    "com.bittrace.lilthink": "file:../LocalPackages/com.bittrace.lilthink-1.1.0.tgz"
  }
}
~~~

Open the project and let Unity resolve the package. In `Packages/packages-lock.json` expect a local tarball for LilThink. Use `using BitTrace.LilThink;`. The managed DLL is auto-referenced for ordinary projects. Remove obsolete runtime assembly and GUID references from the previous package. With Override References enabled, add `BitTrace.LilThink.dll` to Assembly References and keep your other required entries. Do not load two SDK versions in one project.

## Check the installation

Run **Tools → BitTrace → LilThink → Verify Installation**. Look for this Console message.

~~~text
LilThink installation verified. Sarah resumed her trip and prefers east 3/5.
~~~

This smoke check runs its own short timeline. The six-day sample below starts fresh.

## See two residents learn differently

1. In Package Manager, select **BitTrace LilThink → Samples → Two Markets → Import**.
2. In a test scene, create an empty GameObject, attach the imported `TwoMarkets` component once and press Play. Open **Window → General → Console**. The output is six log entries. The sample has no rendered town.
3. Read the day-six line. Expect `Favorites west 3/5 / east 4/5` for Sarah and Eli respectively.

From days three through five, east is sold out. Sarah only learns about a failed visit at checkout. Eli sees the sign before leaving, so the game offers west alone. The script also saves and restores unfinished trips on day four in the same process. [Shop](STANDALONE.md) demonstrates an actual process restart.

Two Markets runs for six days. The shortage lasts from day three through day five.

**Small edit** — in the imported sample copy, change `day <= 5` to `day <= 4` in the shortage condition. Run from the start. On day five Eli should see both stores open. In the edited run Eli finishes at east 5/5. Restore the edit after the test. The quoted day-six favorites refer to the original run.

## Move into your game

Use [the decision and save walkthrough](DECISION-SESSION.md) for weighted options or pricing. For a Unity player build, select a Windows x64 build profile, use Mono or IL2CPP and include the test scene. Verify the same result in the built player's log. When troubleshooting imports, start with the first compilation error and the [offline notes](BETA.md).

## Before distributing your game

[Copy and verify the three required notices](SIGNING.md#2-include-the-required-notices) beside the game before signing. A working build can be missing these files. The SDK includes a manual layout and an optional PowerShell helper.

BitTrace supplies the SDK unsigned. As the game licensee, you handle release testing, any required certificates, signing, certification and storefront submissions. [Schedule A](legal/Runtime.md#publisher-signing) permits you or your authorized publisher to sign the separately shipped DLLs for your integrated game (five for standalone or Mono, four native DLLs for IL2CPP). [Check the originals and verify your release](SIGNING.md).
