# Two decisions you can run outside Unity

**Save and resume** · [Reopen a bakery](../docs/DECISION-SAVE.md) across two processes. Copy both C# blocks from the guide after running Shop. The existing Checkpoint example shows session-only storage.

[Home](../README.md) · [Get the kit](../docs/DOWNLOADS.md) · [SDK guides](../docs/README.md)

**Example rights.** You can run, edit and use these programs as the basis of your game under the [game terms](../docs/legal/Game.md). Before releasing the game, obtain the applicable title license. Keep the example source within your team. See [schedule B](../docs/legal/Materials.md).

These small C# programs use the same SDK as the Millhaven price contracts. Each program is a separate console application. Keep them outside Unity's Assets folder.

1. Run [Shop](../docs/STANDALONE.md) through both processes. Stay in the same PowerShell 7 session in the new `Shop-…` working folder. It now contains `BitTrace.LilThink.dll` and the native runtime. The shell knows the compiler as `$csc`.
2. Copy [Checkpoint.cs](Checkpoint.cs) and [Route.cs](Route.cs) from this directory into that working folder.
3. Compile and run the following commands.

~~~powershell
& $csc /nologo /langversion:8 /platform:x64 /reference:BitTrace.LilThink.dll Checkpoint.cs
if ($LASTEXITCODE) { throw 'Checkpoint build failed' }
.\Checkpoint.exe
if ($LASTEXITCODE) { throw 'Checkpoint failed' }
& $csc /nologo /langversion:8 /platform:x64 /reference:BitTrace.LilThink.dll Route.cs
if ($LASTEXITCODE) { throw 'Route build failed' }
.\Route.exe
if ($LASTEXITCODE) { throw 'Route failed' }
.\Route.exe 118
if ($LASTEXITCODE) { throw 'Wider gate test failed' }
~~~

| Run | Expected result | What to inspect |
| --- | --- | --- |
| Checkpoint | Depart and arrive at Fair. Bread 1p, fresh 2p. | [A trip and an open offer](../docs/DECISION-SESSION.md) survive a new session in one process. Shop tested process restart. |
| Route | Canal → Canal → Orchard | The 117 cm arch is too narrow. On the second day memory outweighs Orchard's better surface. |
| Route 118 | Arch → Arch → Arch | One extra centimeter makes Arch legal. The game owns that threshold. Read [the trace](../docs/WEIGHTED-CHOICES.md). |

**Next, [add a second baker](../docs/TWO-BAKERS.md).** Keep the same checkpoint code and give two cautious sellers different sales histories. Change one input to check whether the difference survives. Work on a copy in the same folder.

For a scene-based example, import [Two Markets](../docs/UNITY.md) from the SDK. The two showcase downloads are compiled games. Their full Unity projects are outside this repository.


[Example reuse](../docs/legal/Materials.md)
