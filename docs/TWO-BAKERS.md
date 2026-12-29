# Two bakers, one pricing rule

This exercise uses a session-only checkpoint. To add game fields and a real process restart, continue with [Reopen a bakery](DECISION-SAVE.md).

[Home](../README.md) · [Run the original example](../examples/README.md) · [C# reference](REFERENCE.md)

Mara and Jo both start at 2p. They have the same stock, goals and trade style. Five customers turn Mara down. All five of Jo’s customers buy. After a save and reload, should the bakers still ask the same price?

**Try it before opening Unity.** This is a small C# exercise using the Windows x64 SDK `1.0.0`. It isolates one part of [Millhaven](../showcases/millhaven/README.md). The customer counts are test inputs. The SDK computes both quotes.

## Change a working example

Run [Shop and Checkpoint](../examples/README.md) first. Stay in the same PowerShell 7 session in the working folder with `BitTrace.LilThink.dll` and the native DLLs. Copy `Checkpoint.cs` to `Bakers.cs` and edit only the copy. Start a fresh timeline for this changed plan. Old saves belong to the original plan.

**1. Give Jo a counter.** Replace the line ending in `.Price("Bread", QuoteSide.Sell);` with these lines. Each counter has a stable contract ID. A second seller needs a separate contract because only one owner posts at a counter at a time.

~~~csharp
            .Actor("Jo", TradeStyle.Cautious)
            .Price("Bread", QuoteSide.Sell)
            .Price("EastBread", QuoteSide.Sell);
~~~

**2. Report what happened.** Immediately after `bread.Record(false);`, insert the following. The original code reports four more refusals for Mara after reload. Jo’s five sales are recorded before the save.

~~~csharp
            var east = live.Post("EastBread", 1, "Jo", stock: 20, target: 20);
            east.Record(opportunities: 5, filled: 5);
            Console.WriteLine($"Opening prices {bread.Price}p and {east.Price}p");
~~~

**3. Read the next quotes.** Immediately after the line beginning `var next = loaded.Post`, insert the following. Keep the existing checkpoint and trip code unchanged.

~~~csharp
        var jo = loaded.Post("EastBread", 2, "Jo", stock: 20, target: 20);
        Console.WriteLine($"Jo {jo.Price}p | fresh {jo.Current.WithoutMemory}p | sold {jo.Last.Filled}/{jo.Last.Opportunities}");
        Console.WriteLine($"Mara {next.Price}p | fresh {next.Current.WithoutMemory}p | sold {next.Last.Filled}/{next.Last.Opportunities}");
~~~

**4. Run the copy.** Compile this file by itself. It still contains the original entry point.

~~~powershell
& $csc /nologo /langversion:8 /platform:x64 /reference:BitTrace.LilThink.dll /out:Bakers.exe Bakers.cs
if ($LASTEXITCODE) { throw 'Bakers build failed' }
.\Bakers.exe
if ($LASTEXITCODE) { throw 'Bakers failed' }
~~~

Look for these lines among the delivery messages.

~~~text
Opening prices 2p and 2p
Jo 2p | fresh 2p | sold 5/5
Mara 1p | fresh 2p | sold 0/5
~~~

## Change one input

Change only Jo’s `filled: 5` to `filled: 0`, then compile and run again from the start. Both should now ask 1p. Jo’s fresh quote should still be 2p. Restore the original value when done.

The cautious style aims to fill at least 60% of eligible offers. With no sales, the seller can concede a tier on the next posting. A successful price can hold. [Read the pricing rules](DECISIONS.md). The fresh quote uses the same current inputs without personal memory. It says nothing about what shoppers would have paid.

This example restores a session in one process. [Shop](STANDALONE.md) separately checks a process restart. A real game must save its inventory, customers, pending work and clock alongside the matching LilThink session.

## What would you otherwise have to build?

| Integration task | Your game supplies | LilThink supplies |
| --- | --- | --- |
| Add a seller | Identity, style, contract, stock, target and permitted tiers | Quote, owner-specific preference and current price without memory |
| Report trade | Who could actually buy and whether they did | Offer counts and feedback used at the next posting |
| Resume play | A save slot, world data and matching tick | Decision session bytes, open postings and pending trips |

Keep a fixed quest price in game code. Use this pattern when yesterday’s results should matter across many sellers. In a real shop, count genuine refusals and exclude stockouts. The test holds stock constant on purpose. Your game still transfers the bread and money.

To measure integration effort, record the files, code and time needed to add Jo, then do the same for your existing system. Include validation, debugging and save recovery on both sides. This exercise demonstrates reuse. It does not establish a percentage saving or teach a baker a new recipe.
