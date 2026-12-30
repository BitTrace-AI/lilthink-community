# Signing and shipping a Windows game

**Who handles release?** You do, as the developer or publisher responsible for the title. BitTrace supplies an unsigned development kit. LilThink requires no signing certificate. Check your team's trust policy before installation and each distribution channel's rules before release. Arrange any required credentials, signing, testing, submissions and certification for your game. If policy blocks unsigned inputs, stop and consult your release team. Keep security controls enabled.

[Schedule A](legal/Runtime.md#publisher-signing) permits you or your authorized publisher to sign staged copies of the five listed DLLs for an authorized integrated build. Signing the game executable or installer does not sign the DLLs inside it. Signing does not expand your [game license](legal/Game.md), identify BitTrace as the publisher or guarantee storefront acceptance.

## 1. Check the originals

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

## 2. Sign only if needed

Follow your release process under your own signing identity. Keep private keys in your signing system. Never send them to BitTrace or include them in the build. Only Authenticode signatures, timestamps and their necessary file metadata may change. Do not patch or strip the DLLs, change .NET assembly identity or remove notices. Keep unsigned copies byte-for-byte identical.

## 3. Verify the final build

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
