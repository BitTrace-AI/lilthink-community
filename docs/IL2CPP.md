# Unity 6.3 · Windows x64 IL2CPP

This walkthrough applies to the Windows x64 player under the [1.1.0 runtime schedule](legal/Runtime.md). Keep the original SDK files and verify the package before building.

## Build and stage

1. Install Windows Build Support (IL2CPP) for the matching editor and the Windows C++ build tools. This check uses Unity 6000.3.31f1 and MSVC 14.44.
2. Install the local tarball from this kit into a clean project. Keep all five original SDK libraries together. Import Two Markets and Bridge News from Package Manager, attach their components in a scene and include the scene in the Windows build profile.
3. Select Windows x86_64. In Player Settings, select IL2CPP as the scripting backend. Build the player in an empty directory. Close the editor and run the player. Compare both samples with the Mono baseline. Check that Two Markets runs six days with the shortage on days 3 through 5. In Bridge News, Kit asks at 07:40 and walks after checking the sign at 08:20.
4. Copy the shipping player to a separate staging folder. Keep Unity’s backup, generated C++ project, debug symbols and development output outside it. The finished player needs GameAssembly.dll, the matching metadata and the four native plug-ins. Unity compiles the managed input into the player. Do not add a loose BitTrace.LilThink.dll to an IL2CPP player.

## Verify the unsigned staging folder

First verify the SDK ZIP, extract its Unity tarball and verify the package inventory. Point $package at the extracted package folder. Use an empty Notices/LilThink destination for the first command.

~~~powershell
$package = 'D:\SDK\Extracted\package'
$game = 'D:\Builds\StagedPlayer'
$helper = Join-Path $package 'Documentation~/Stage-LilThinkNotices.ps1'
& $helper -GameRoot $game -PackageRoot $package -IL2CPP -StageNotices
& $helper -GameRoot $game -PackageRoot $package -IL2CPP
~~~

The helper verifies the managed input, four native hashes, player layout and three notice files. Also inspect the actual plug-in paths and remove development files. A successful file check cannot authenticate the code inside GameAssembly.dll or prove the game runs. Keep your build log and run the staged game in a new process. Test a save, exit and resume at the same world tick. Repeat notice checks on the final installed game. After signing, verify the signature on each signed native DLL and compare the three notices separately. The unsigned helper will reject a changed DLL. The [signing guide](SIGNING.md) explains publisher responsibilities. The five-loose-DLL check is for Mono and standalone games only.

Keep the release checksums, build log and final player hashes with your project records.
