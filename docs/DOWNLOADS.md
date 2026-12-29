# Get LilThink

[Home](../README.md) · [Start or continue](GETTING_STARTED.md) · [Release notes](../RELEASES.md) · [Licensing and prices](../TERMS.md)

## Choose a file

**Windows x64 · unsigned release.** The games are portable. No installer or administrator access is needed for normal play. For the SDK, use the separate Unity or standalone instructions. This release lists only verified Windows packages. A Linux installation would require a compatible Linux build.

## Download directly

No account, email request, invoice or activation is required. Choose a ZIP below. The repository's source archive contains guides and examples only.

Read the [game terms](legal/Game.md), [runtime schedule](legal/Runtime.md) and [example rights](legal/Materials.md) before installing or using the SDK. Read the [free player license](legal/Players.md) before playing. By installing or using the applicable software you agree to its terms. If you disagree or lack authority, do not use it.

| I want to | File | Open after extraction |
| --- | --- | --- |
| Build with LilThink | [Download LilThink-1.0.0-Win64.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/LilThink-1.0.0-Win64.zip) | `README.md`, then [standalone C#](STANDALONE.md) or [Unity](UNITY.md) |
| See a city respond | [Download Alderwick-0.8.2-LilThink-1.0.0-Win64.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Alderwick-0.8.2-LilThink-1.0.0-Win64.zip) | `Alderwick.exe` → [See LilThink in action](../showcases/alderwick/README.md) |
| Watch shopkeepers learn | [Download Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64.zip) | `Millhaven.exe` → [Shop prices](../showcases/millhaven/README.md) |

## Verify before opening

Compare the entire SHA-256 with the corresponding release value. In Windows PowerShell, from the folder containing your chosen ZIP, run the matching command. This is an optional way to calculate a hash. No shell is needed to launch a player.

~~~powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\LilThink-1.0.0-Win64.zip | Select-Object -ExpandProperty Hash
Get-FileHash -Algorithm SHA256 -LiteralPath .\Alderwick-0.8.2-LilThink-1.0.0-Win64.zip | Select-Object -ExpandProperty Hash
Get-FileHash -Algorithm SHA256 -LiteralPath .\Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64.zip | Select-Object -ExpandProperty Hash
~~~

~~~text
0EF27BF38C0DB9F33ADE63FEE1403230407D408AA1D385B8B3BB216971ADF6B1  LilThink-1.0.0-Win64.zip
80FDCD2218FF4195B2F93E37486252A23D75F8763CDE3542D0616F57C2E48717  Alderwick-0.8.2-LilThink-1.0.0-Win64.zip
06ED2E1981EE0327CAECB8F3827D71D6A241379C9727CBC38050AE3FFCC62078  Millhaven-Persistence-0.12.1-LilThink-1.0.0-Win64.zip
~~~

The inner SDK `com.bittrace.lilthink-1.0.0.tgz` has a different SHA-256, `6DE85AACF32D15DAB0759DBD88054C4D1C1447B4CCC3FA805A507A191E39AB45`. The developer guides check it before use.

Obtain the expected hash from a trusted BitTrace channel. If the source is uncertain or even one digit differs, stop and [request help](../SUPPORT.md). A matching hash confirms file integrity against that reference. It cannot authenticate a publisher or guarantee safety.

## Windows first launch

1. Once you have verified the ZIP, use **Extract All**. Keep the entire folder together.
2. For the games, double-click `Alderwick.exe` or `Millhaven.exe` in the extracted folder. For development, open the SDK's `README.md`. There is no SDK setup executable.
3. Windows may identify the publisher as unknown. Stop if blocked or if you cannot establish provenance. Never change protection settings to launch the files.
4. Confirm the first screen shows Alderwick's city or Millhaven's shop prices. No elevated permissions or launch scripts are required.

**Stop if Windows blocks the file.** A malware alert, Smart App Control block, missing authorization, unexpected elevation request or organization restriction is a different situation. If there is no permitted launch option, contact your administrator or [support](../SUPPORT.md). Leave Defender, SmartScreen, execution policy and other protections enabled. Some systems require signed software and cannot run this release.

## After downloading

Use a separate, empty, writable folder for each ZIP. Keep all DLLs, the game data folders and notices together. Run only approved files. Leave your previous installation and saves intact. Use trusted local saves made by the same build.

- **Players** require a Windows desktop with compatible graphics. No editor, compiler, external model or network service is needed for play. Each includes `PLAY.txt`.
- **SDK** requires the [tested tools for your chosen path](BETA.md). Leave the inner tarball intact for Unity. For standalone use the extraction and compiler commands in [Shop](STANDALONE.md).

[Machine-readable SHA-256 list](../SHA256SUMS.txt) · The tarball is inside the SDK ZIP.
