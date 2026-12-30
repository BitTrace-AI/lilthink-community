# Get LilThink

[Home](../README.md) · [Start or continue](GETTING_STARTED.md) · [Release notes](../RELEASES.md) · [Licensing and prices](../TERMS.md)

## Choose a file

**[Linux, Godot 4.8 and modern .NET · 1.2.0](portable/README.md)** · Choose a starter, check the three archive hashes and follow the portable licensing and shipping instructions. Each kit includes the same NuGet package.

## Windows SDK 1.1.0 and showcase downloads

**Windows x64 · unsigned release.** The games are portable. Alderwick and Millhaven are self-contained showcases with earlier LilThink 1.0.0 runtime builds. Install all five original SDK libraries for development. Unity IL2CPP embeds the managed code in the game. No installer or administrator access is needed for normal play. For the SDK, use the separate Unity or standalone instructions. These Windows instructions cover Unity and .NET Framework.

**Shipping your own game?** Read [Signing and shipping](SIGNING.md) for publisher responsibilities and DLL verification.

## Download Windows files directly

No account, email request, invoice or activation is required. Choose a ZIP or the offline HTML replay below. The repository's source archive contains guides and examples only. The showcase games are separate builds. Use the Windows SDK ZIP for Bridge News and Windows Unity or .NET Framework development.

Read the [game terms](legal/Game.md), [runtime schedule](legal/Runtime.md) and [example rights](legal/Materials.md) before installing or using the SDK. Read the [free player license](legal/Players.md) before playing. By installing or using the applicable software you agree to its terms. If you disagree or lack authority, do not use it.

| I want to | File | Open after extraction |
| --- | --- | --- |
| Windows Unity or .NET Framework | [Download LilThink-1.1.0-Win64.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.1.0/LilThink-1.1.0-Win64.zip) | `README.md`, then [standalone C#](STANDALONE.md) or [Unity](UNITY.md) |
| Explore Bridge News | [Download Bridge-News.html](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Bridge-News.html) | Open the saved file in a browser. Compare four neighbors across 16 recorded scenarios. See [example permissions](legal/Materials.md). |
| See a city respond | [Download Alderwick-0.8.2-LilThink-1.0.0-Win64-r4.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Alderwick-0.8.2-LilThink-1.0.0-Win64-r4.zip) | `Alderwick.exe` → [See LilThink in action](../showcases/alderwick/README.md) |
| Watch shopkeepers learn | [Download Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64-r4.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64-r4.zip) | `Millhaven.exe` → [Shop prices](../showcases/millhaven/README.md) |

## Legacy SDK archive

The [Windows 1.0.0 SDK archive](https://github.com/BitTrace-AI/lilthink-community/releases/tag/v1.0.0) is for reproducing older builds. Keep its original [terms](https://github.com/BitTrace-AI/lilthink-community/blob/v1.0.0/LICENSE.md) and [checksums](https://github.com/BitTrace-AI/lilthink-community/blob/v1.0.0/SHA256SUMS.txt) with that version. For a new integration, choose Windows 1.1.0 for Unity or .NET Framework, or [1.2.0 for Linux, Godot and .NET 10](portable/README.md).

The three demo links above still use the original 1.0.0 release location. They work independently of the SDK.

## Verify before opening

Compare the entire SHA-256 with the corresponding release value. In Windows PowerShell, from the folder containing your chosen download, run the matching command. This is an optional way to calculate a hash. No shell is needed to launch a player.

~~~powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\LilThink-1.1.0-Win64.zip | Select-Object -ExpandProperty Hash
Get-FileHash -Algorithm SHA256 -LiteralPath .\Bridge-News.html | Select-Object -ExpandProperty Hash
Get-FileHash -Algorithm SHA256 -LiteralPath .\Alderwick-0.8.2-LilThink-1.0.0-Win64-r4.zip | Select-Object -ExpandProperty Hash
Get-FileHash -Algorithm SHA256 -LiteralPath .\Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64-r4.zip | Select-Object -ExpandProperty Hash
~~~

~~~text
E4D8525F268059665F2BE106766B5A7EFB99C0F60FCA761ECF8A8032C53603D5  LilThink-1.1.0-Win64.zip
AA46275412F59A4D7CA99D632A3477C3B42181D92DC9DF9FEC195706052E4A29  Bridge-News.html
9F2771C2083852933A2BBBBBA3B0DD8A33ADDF0D8E23E411C94464365E49C303  Alderwick-0.8.2-LilThink-1.0.0-Win64-r4.zip
768D4C7CDEC3692F62D23BE2DCE9421FEE1AA60399EBE69CDF6BA2E47D5A759A  Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64-r4.zip
~~~

The inner SDK `com.bittrace.lilthink-1.1.0.tgz` has a different SHA-256, `AEA92D5AE3F13A0557CFA3971E170B6B33DB4C01E896A198679F597FB8BB6417`. The developer guides check it before use.

Obtain the expected hash from a trusted BitTrace channel. If the source is uncertain or even one digit differs, stop and [request help](../SUPPORT.md). A matching hash confirms file integrity against that reference. It cannot authenticate a publisher or guarantee safety.

## Windows first launch

If the message names **Smart App Control**, [read the Windows 11 guidance below](#smart-app-control-on-windows-11). The **More info** option is for SmartScreen.

1. Download the **Alderwick** or **Millhaven** ZIP from BitTrace and [verify the ZIP](#verify-before-opening). The SDK and GitHub source ZIPs have no game launcher.
2. In File Explorer, right-click the ZIP and select **Extract All** → **Extract**. Open the extracted folder. Keep the DLLs and game data beside the executable.
3. Double-click **Alderwick.exe** or **Millhaven.exe**. With file extensions hidden, choose **Alderwick** or **Millhaven** of type **Application**. Leave `UnityCrashHandler64.exe` alone.
4. If SmartScreen says **Windows protected your PC** for an unrecognized app, select **More info**. Check the app name. Only if you trust the source, the full ZIP hash matches, and your device policy permits it, select **Run anyway** if offered. This choice does not require changing any system settings.
5. The game should open directly. Neither game needs administrator access, PowerShell or the Unity editor.

**Stop** if you see a threat alert, unexpected administrator prompt, a different app name, or no permitted launch option. Leave Windows protections enabled and contact [support](../SUPPORT.md) or your administrator. A matching hash verifies the download against a reference. It cannot guarantee safety.

### Smart App Control on Windows 11

Smart App Control has no per-game exception. BitTrace recommends leaving it enabled. A matching SHA-256 alone is insufficient reason to switch it off. If Windows identifies a threat or your device is managed, stop and contact support or your administrator.

On a personal Windows 11 PC, the system-wide control is under **Windows Security → App & browser control → Smart App Control settings**. Check the current mode and Windows warnings first. Recent updates support turning protection back on, but some configurations require a reset or reinstall. Leaving **Evaluation** mode can be irreversible without a reset. If restoration is uncertain, leave the setting alone.

If you own the PC, trust the verified release and choose to accept the system-wide risk, **Off** disables this check for all apps. Open only the verified game. **Return to the same settings immediately afterward, select On and confirm protection is active.** The game may be blocked again. Keep Defender and SmartScreen on. Never change these settings automatically from a game or coding agent.

[Microsoft’s Smart App Control settings](https://support.microsoft.com/en-us/windows/security/windows-security/app-browser-control-in-the-windows-security-app) · [Microsoft’s SmartScreen guidance](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/publish-first-app) · [Smart App Control FAQ](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions)

## After downloading

Use a separate, empty, writable folder for each ZIP. Keep all DLLs, the game data folders and notices together. Run only approved files. Leave your previous installation and saves intact. Use trusted local saves made by the same build.

- **Players** require a Windows desktop with compatible graphics. No editor, compiler, external model or network service is needed for play. Read `START HERE.txt` beside the executable for launch help and `PLAY.txt` for a walkthrough.
- **SDK** requires the [tested tools for your chosen path](BETA.md). Leave the inner tarball intact for Unity. For standalone use the extraction and compiler commands in [Shop](STANDALONE.md).

[Machine-readable SHA-256 list](../SHA256SUMS.txt) · The tarball is inside the SDK ZIP.
