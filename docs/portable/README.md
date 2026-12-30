# LilThink 1.2.0 for Linux, Godot and .NET

[Home](../../README.md) · [Game terms](legal/Game.md) · [Runtime list](legal/Runtime.md) · [Example permissions](legal/Materials.md) · [Shipping](SHIPPING.md)

Start with Mara's bakery. Five customers decline bread at 2p. Close the application and reload the day. Mara's remembered price is 1p, her fresh comparison is 2p and she retains one news source. Comparing prices preserves memory.

## Choose one starter

| Project | Download | First steps |
| --- | --- | --- |
| Linux x64 console or simulation | [Linux](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.2.0/LilThink-Linux-1.2.0.tar.gz) | Use the .NET 10 SDK. The starter runs offline without a display. |
| Godot 4.8 stable .NET on Windows or Linux x64 | [Godot C#](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.2.0/LilThink-Godot-1.2.0.zip) | Install the x64 .NET 10 SDK and matching Godot .NET export templates. |
| Standalone .NET 10 on Windows or Linux x64 | [Modern .NET](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.2.0/LilThink-DotNet-1.2.0.zip) | Run the console example first. The optional .NET Standard 2.1 library has an additional build prerequisite. |

All kits contain the same BitTrace.LilThink 1.2.0 NuGet package and XML API documentation. Use the included feed. For Windows Unity Mono or IL2CPP and .NET Framework 4.8 use [the separate Windows 1.1.0 SDK](../DOWNLOADS.md) and its own terms.

## Verify before opening

Read the license and both schedules before use. Compare the archive SHA-256 with this table or the [checksum file](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.2.0/SHA256SUMS.txt). On Windows run `Get-FileHash` with the file path. On Linux run `sha256sum` with that path. Stop on any mismatch. Extract into an empty folder and check the inner SHA256SUMS before building.

| Archive | SHA-256 |
| --- | --- |
| [LilThink-DotNet-1.2.0.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.2.0/LilThink-DotNet-1.2.0.zip) | `bc25c4f4fe0a31b0b2956395d4288aed19a0e3a502a3dddea83c4b01a4ef4f69` |
| [LilThink-Godot-1.2.0.zip](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.2.0/LilThink-Godot-1.2.0.zip) | `39183933aee04524768255f0a6fdb2343cd64d177dff3b8dd1387998fb362e48` |
| [LilThink-Linux-1.2.0.tar.gz](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.2.0/LilThink-Linux-1.2.0.tar.gz) | `b9bcd2eec9ee038d431102ae4a587386d4dac346c335fe0bd7b330fd0eee80ca` |

## Run the first example

From the extracted kit directory follow its README. For either console starter use an empty save folder.

~~~text
dotnet restore Example/MarketDemo.csproj --configfile NuGet.Config
dotnet build Example/MarketDemo.csproj -c Release --no-restore
dotnet Example/bin/Release/net10.0/MarketDemo.dll start ./market-save
dotnet Example/bin/Release/net10.0/MarketDemo.dll resume ./market-save
~~~

For Godot run `dotnet build Example/Bakery.csproj` from the kit directory. Import `Example/project.godot` into the .NET editor and press Play. Choose **Save refusals**, close it and play again. Select **Reload day**. The two desktop export presets and Linux server preset are in the project. The engine and Microsoft dependencies may use NuGet.org. The kit explains how to prepare an offline engine feed.

## Compatibility and upgrades

- The .NET 10 examples use the compatible net8.0 assembly. No .NET 8 runtime is needed. A .NET Standard 2.1 library still requires a supported host. For NU1101 on the optional library, follow the kit instructions for [Microsoft's reference pack](https://www.nuget.org/packages/NETStandard.Library.Ref/2.1.0).
- Linux tests used Ubuntu 24.04 x64 in WSL2 with glibc 2.39. All four native plug-ins require glibc 2.34 symbols, libgcc_s.so.1 and the x86-64 loader. Check the architecture and all four plug-ins if loading fails. Physical Steam Deck, SteamOS, ARM64, musl, mobile and macOS remain unverified.
- Back up game data and preserve actor IDs and the save directory. Pin the new package and rebuild in a separate folder. Check the custom user directory when migrating the earlier Godot starter. Avoid mixing versions. Test [checkpoint recovery](CHECKPOINTS.md) and follow the [shipping checklist](SHIPPING.md).
- For help send the OS, architecture, engine, SDK version and a small reproducible case to [orders@bittrace.ai](mailto:orders@bittrace.ai). Keep private code and player data out of public reports.
