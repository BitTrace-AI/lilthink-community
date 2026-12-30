# Signing and shipping a Windows game

**Using .NET 10, Godot 4.8 .NET or Linux x64?** Follow the [1.2.0 portable starter guide](portable/README.md) and its [runtime schedule](portable/legal/Runtime.md). The instructions below cover the Windows 1.1.0 SDK for Unity and .NET Framework.

**Who handles release?** You do, as the developer or publisher responsible for the title. BitTrace supplies an unsigned development kit. LilThink requires no signing certificate. Check your team's trust policy before installation and each distribution channel's rules before release. Arrange any required credentials, signing, testing, submissions and certification for your game. If policy blocks unsigned inputs, stop and consult your release team. Keep security controls enabled.

[Schedule A](legal/Runtime.md#publisher-signing) permits you or your authorized publisher to sign staged copies of the listed DLLs shipped separately with the game (five for standalone or Mono, four native DLLs for IL2CPP) for an authorized integrated build. Signing the game executable or installer does not sign the DLLs inside it. Signing does not expand your [game license](legal/Game.md), identify BitTrace as the publisher or guarantee storefront acceptance.

**IL2CPP** · Use the [IL2CPP player check](IL2CPP.md) instead of the five-file checks below. For IL2CPP, skip the PowerShell examples in sections 1 and 2. Use the linked IL2CPP commands for verification and notice staging. Sections 3 and 4 apply to the four separately shipped native DLLs. Check each signed DLL and the three notice hashes on the final installation. Record final hashes from your signing workflow. The variable $originals below is only used by the five-file workflow.

## 1. Check the originals for standalone or Mono

Verify the SDK against the release checksums and retain an untouched copy. Stage the finished Windows x64 build in a separate directory. For standalone C#, put all five DLLs beside the executable. For Unity Mono, look in the player's data folder under `Managed` and `Plugins/x86_64`.

Run this read-only PowerShell 7 check just before signing, or before packaging if you ship unsigned. Set `$docs` to the verified SDK folder containing `legal` (the ZIP root or the extracted package's `Documentation~` folder). Set `$game` to one staged game directory. Keep the SDK and other builds outside it.

```powershell
# Example paths. Change both before running.
$docs = 'D:\SDK\LilThink'
$game = 'D:\Builds\MyGame'
```

```powershell
$ErrorActionPreference = 'Stop'
$rows = Get-Content -LiteralPath (Join-Path $docs 'legal/Runtime.md')
$expected = @{}
foreach ($row in $rows) {
    if ($row -match '^\| `([^|`]+\.dll)` \| `([A-F0-9]{64})` \|$') {
        $expected[$Matches[1]] = $Matches[2]
    }
}
if ($expected.Count -ne 5) { throw 'Check the supplied Schedule A.' }
$files = Get-ChildItem -LiteralPath $game -Recurse -File -Filter '*.dll'
$originals = foreach ($name in ($expected.Keys | Sort-Object)) {
    $found = @($files | Where-Object Name -eq $name)
    if ($found.Count -ne 1) { throw "Expected one copy of $name" }
    $item = Get-FileHash -LiteralPath $found[0].FullName -Algorithm SHA256
    if ($item.Hash -ne $expected[$name]) { throw "Original hash mismatch for $name" }
    $item
}
$originals | Select-Object Path, Hash
```

Stop if the check fails. Restore the matching originals or investigate your build pipeline. A hash match checks file contents against the supplied schedule. Verify the source of the schedule separately.

## 2. Include the required notices

Do this for every build you share, including an authorized closed test. Unity and the C# compiler can produce a working game without copying these notices. Use the same verified `com.bittrace.lilthink-1.1.0.tgz` that supplied the libraries. Extract it separately from your game. Standalone users can reuse the `package` directory from the Shop instructions. Unity users can extract a copy of the local tarball in an empty directory with Windows `tar.exe -xzf` followed by the full path to the archive. Leave the installed package intact.

**Manual copy.** Beside your game's executable, create the layout below. Copy only the three files shown from the extracted `package` directory, preserving the subfolder and filenames. Compare each copy's SHA-256 with [Schedule A](legal/Runtime.md#required-notices).

```text
Notices/LilThink/package/
  Third Party Notices.md
  Documentation~/
    THIRD-PARTY.txt
    RUST-COPYRIGHT.html
```

**PowerShell alternative for standalone and Mono.** If local policy permits, use PowerShell 7.3 or later and the helper next to this guide in the verified SDK. Use the `$docs` and `$game` paths from step 1. Set `$package` to the extracted folder that contains `Third Party Notices.md`. Run the first command on a fresh staging folder before signing. It checks the five original DLLs, rejects the LilThink editor assembly, copies just the three notices and verifies them. It refuses to overwrite an existing `Notices/LilThink` folder.

```powershell
$package = 'D:\SDK\Extracted\package'
& "$docs\Stage-LilThinkNotices.ps1" -GameRoot $game -PackageRoot $package -StageNotices
```

To check a staged unsigned build without writing files, use the following command. After signing, use the signature checks below and compare the three notice hashes with Schedule A separately.

```powershell
& "$docs\Stage-LilThinkNotices.ps1" -GameRoot $game
```

Inspect the final installer or game archive. Include the notices in the installed game and keep links between them intact. Exclude this helper, the SDK archive, sample source, editor files and debug data. Check engine and other third-party requirements separately.

## 3. Sign only if needed

Follow your release process under your own signing identity. Keep private keys in your signing system. Never send them to BitTrace or include them in the build. Only Authenticode signatures, timestamps and their necessary file metadata may change. Do not patch or strip the DLLs, change .NET assembly identity or remove notices. Keep unsigned copies byte-for-byte identical.

## 4. Verify the final build

For each DLL you signed, check the signature and expected publisher. For example, with Windows SDK [SignTool](https://learn.microsoft.com/en-us/windows/win32/seccrypto/signtool) on your path, substitute the final file path below.

```powershell
signtool.exe verify /pa /all /v 'D:\Builds\MyGame\lilthink_core.dll'
if ($LASTEXITCODE -ne 0) { throw 'Check signature verification before shipping.' }
```

Confirm the signer and any required timestamp in the output. An [embedded signature](https://learn.microsoft.com/en-us/windows/win32/secbp/understanding-pe-signatures) changes the whole-file SHA-256. Keep the original checksums and record final hashes, signer and verification results with your build records. In the same PowerShell session, if the files stayed in place, list the final hashes with this command.

```powershell
$originals | ForEach-Object { Get-FileHash -LiteralPath $_.Path -Algorithm SHA256 } |
    Select-Object Path, Hash
```

Include [all three required notices](legal/Runtime.md#required-notices) with their relative layout intact. Exclude the SDK, editor tools and development files. Check the installed game on a clean machine, including runtime loading and save recovery. Complete any channel-specific checks before distribution. Keep the records with your release. No signing report is due to BitTrace.
