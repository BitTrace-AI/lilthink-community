# Standalone C# quickstart · Shop

**Using .NET 10, Godot 4.8 .NET or Linux x64?** Follow the [1.2.0 portable starter guide](portable/README.md) and its [runtime schedule](portable/legal/Runtime.md). The instructions below cover the Windows 1.1.0 SDK for Unity and .NET Framework.

[Download and verify the SDK](DOWNLOADS.md) first. Run commands from the extracted SDK folder. [Upgrading a project](COMPILED.md) requires all five matching DLLs.

[Guide index](README.md) · [Unity alternative](UNITY.md) · [Decision sessions](DECISION-SESSION.md)

Run a tiny market in two separate processes. The first exits with a delivery pending. The second resumes that same delivery and advances the price. No Unity editor or project is involved.

**Prerequisites** — Windows x64, PowerShell 7, Windows `tar.exe`, .NET Framework 4.8, and a C# 8 capable Roslyn compiler. The tested compiler comes with Visual Studio 2022 Build Tools. An older Windows Framework compiler may also be named `csc.exe`. The commands prefer an installed Visual Studio compiler and fall back to PATH.

## 1. Locate the compiler and verify the SDK

Open PowerShell in the extracted SDK folder and run all three blocks in order in the same shell. Use a writable location. Each run creates a new `Shop-…` subdirectory.

~~~powershell
$ErrorActionPreference = 'Stop'
$archive = 'com.bittrace.lilthink-1.1.0.tgz'
$expected = 'AEA92D5AE3F13A0557CFA3971E170B6B33DB4C01E896A198679F597FB8BB6417'
if ((Get-FileHash -Algorithm SHA256 -LiteralPath $archive).Hash -ne $expected) {
    throw 'SDK hash mismatch. Stop and obtain a verified copy.'
}
$finder = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$csc = $null
if (Test-Path -LiteralPath $finder) {
    $csc = & $finder -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\Roslyn\csc.exe' |
        Select-Object -First 1
}
if (!$csc) { $csc = (Get-Command csc.exe -ErrorAction SilentlyContinue).Source }
if (!$csc) { throw 'Roslyn missing. Locate the VS Build Tools compiler or open Developer PowerShell.' }
"Compiler $csc"
& $csc /version
if ($LASTEXITCODE) { throw 'Could not start Roslyn' }
~~~

If the compiler is installed elsewhere, assign its full path to `$csc` and confirm `& $csc /version` before continuing. A typical location is `C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe`.

## 2. Extract and compile

This is a separate working copy. The SDK file used by Unity stays intact. The actual Shop source is `package/Samples~/Shop/Shop.cs`. Unity's sample list includes Two Markets and Bridge News.

~~~powershell
$work = New-Item -ItemType Directory -Path ("Shop-" + [guid]::NewGuid().ToString('N'))
tar.exe -xzf $archive -C $work.FullName
if ($LASTEXITCODE) { throw 'Extraction failed' }
foreach ($entry in Get-Content -LiteralPath 'files.sha256') {
    $hash, $path = $entry -split '  ', 2
    if ((Get-FileHash -LiteralPath (Join-Path $work.FullName $path)).Hash -ne $hash) {
        throw "Extracted file mismatch at $path"
    }
}
Set-Location -LiteralPath $work.FullName
Copy-Item package/Plugins/x86_64/*.dll .
& $csc /nologo /langversion:8 /platform:x64 /reference:BitTrace.LilThink.dll package/Samples~/Shop/Shop.cs
if ($LASTEXITCODE) { throw 'Shop compile failed' }
~~~

## 3. Run, exit and resume

~~~powershell
.\Shop.exe
if ($LASTEXITCODE -or !(Test-Path .\day1.lds)) { throw 'Missing checkpoint' }
.\Shop.exe resume
if ($LASTEXITCODE) { throw 'Resume failed' }
~~~

Expected output

~~~text
Day 1 bread 2p, cart to Fair (Higher weighted value)
Day 2 bread 1p, fresh 2p, last 0/5
~~~

The first run records five unsuccessful offers and a cart bound for Fair. It writes `day1.lds` at tick 17. The second process recovers the pending choice, completes it once and posts the next price. The unchanged stock and pricing style would have produced 2p with no experience. The sample’s inputs are fixed. Your game should save its own world data too.

Keep this PowerShell session open to run the [route trace](WEIGHTED-CHOICES.md). For a missing DLL or a checkpoint error see [troubleshooting](BETA.md).

## Before distributing your game

[Copy and verify the three required notices](SIGNING.md#2-include-the-required-notices) beside the game before signing. A working build can be missing these files. The SDK includes a manual layout and an optional PowerShell helper.

BitTrace supplies the SDK unsigned. As the game licensee, you handle release testing, any required certificates, signing, certification and storefront submissions. [Schedule A](legal/Runtime.md#publisher-signing) permits you or your authorized publisher to sign staged copies of the five listed DLLs for your integrated game. [Check the originals and verify your release](SIGNING.md).
