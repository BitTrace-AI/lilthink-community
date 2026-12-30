# Preparing a game build

Read the [game terms](legal/Game.md), [runtime schedule](legal/Runtime.md) and [example permissions](legal/Materials.md). Determine the title tier before the first release containing LilThink or covered example code, including public demos and open tests. Use the preceding 12 months. Keep a dated record and any required paid order. Contact orders@bittrace.ai.

## Verify a clean output

1. Restore from the verified kit. Select exactly one target, win-x64 or linux-x64. Export to a new directory outside the project. Compare the unsigned inputs against schedule A. Windows publisher signing is optional under the schedule and the developer handles the final distribution.
2. Keep one BitTrace.LilThink.dll and the four core, decisions, reactions and social libraries for that platform. Standalone builds use the application folder. Godot uses its data folder. Keep runtime configuration files, dependency metadata and required game resources in place. Keep the Godot PCK and executable together with the data folder.
3. Include the three files in notices/ together under the distribution root. The two standalone sample projects do this when producing a local deployment folder. In your own project adapt the Content item in MarketDemo.csproj, or copy the folder as shown below. For Godot, copy after every export.
4. Exclude package feeds, SDK archives, source, project files, documentation XML, debugging symbols and build caches. Start from a fresh installation and verify a checkpoint using a new process. Test a damaged copy and restoration from a complete generation.

## Copy notices after an export

Run **one** of these commands from the kit root. Substitute your own output directory for player. The example assumes the directory exists.

~~~powershell
New-Item -ItemType Directory -Force ./player/notices | Out-Null
Copy-Item -Path ./notices/* -Destination ./player/notices -Force
Get-FileHash ./player/notices/* -Algorithm SHA256
~~~

~~~bash
mkdir -p ./player/notices
cp ./notices/* ./player/notices/
sha256sum ./player/notices/*
~~~

Compare all three values with schedule A. Keep the files accessible, including on a dedicated server. Repeat for each platform. Preserve the notices when signing or repackaging a game.

## Account for other software

The three LilThink files cover the dependencies listed in [our notice](notices/NOTICE.md). Review other components in the exported game separately.

- For Godot, follow [the engine license guide](https://docs.godotengine.org/en/4.8/about/complying_with_licenses.html). Include the matching engine license and applicable third-party attribution. The tested release is [Godot 4.8 stable](https://github.com/godotengine/godot/tree/4.8-stable). Its LICENSE.txt and COPYRIGHT.txt can be kept under notices/Godot/.
- Our Godot exports include .NET. Identify the version in the exported runtimeconfig.json. Preserve the matching LICENSE.TXT and THIRD-PARTY-NOTICES.TXT from the Microsoft.NETCore.App.Runtime pack under notices/DotNet/. For the tested 10.0.16 builds, see [the runtime license](https://github.com/dotnet/runtime/blob/v10.0.16/LICENSE.TXT) and [third-party notices](https://github.com/dotnet/runtime/blob/v10.0.16/THIRD-PARTY-NOTICES.TXT). Use the files for the version actually shipped. Check any other runtime packs and assets as well.
- The standalone examples are framework-dependent. Install a compatible .NET 10 runtime on the target. They do not bundle the .NET runtime.

Use matching editor and template versions. Keep your runtime patches current and repeat export tests after changing them. A development kit checksum alone cannot validate your game.
