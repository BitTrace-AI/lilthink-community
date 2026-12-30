# Little Lockport · Will Sarah return to East?

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

**The decisive trip is day 13.** Both markets are available again. Sarah still chooses West after her earlier parking failures.

Follow [the installation steps](UNITY.md). Save this entire block as `Assets/LockportGroceries.cs`, attach it to an empty GameObject in a scratch scene and press Play. Read the Console. Stop, uncheck **Close East** and play again. No town assets are required.

```csharp
using System.Collections;
using BitTrace.LilThink;
using UnityEngine;

public sealed class LockportGroceries : MonoBehaviour
{
    public bool closeEast = true;
    LilThinkWorld world;

    void Awake()
    {
        world = new LilThinkSetup("lockport-groceries", seed: 903)
            .Actor("Sarah", 19)
            .Activity("groceries", "west", "east")
            .Open();
    }

    IEnumerator Start()
    {
        string run = closeEast ? "closure" : "open";
        int day = 2;
        while (day <= 13)
        {
            // Sarah has no advance notice. She can try either market.
            var trip = world["Sarah"].Choose("groceries", "west", "east");
            if (trip.Skipped) yield break;
            string destination = trip.Choice;
            yield return null; // Stand-in for travel to the selected store.

            if (day == 8)
            {
                byte[] checkpoint = world.Save();
                world.Restore(checkpoint);
                trip = world["Sarah"].Pending("groceries");
                if (trip == null || trip.Choice != destination)
                    throw new System.InvalidOperationException("Lost the trip during load.");
                Debug.Log($"Lockport {run} resumed {destination}");
            }

            // The host resolves the parking attempt and checkout.
            bool lotClosed = closeEast && day >= 8 && day < 11;
            bool bought = destination == "west" || !lotClosed;
            var after = trip.Complete(bought);
            Debug.Log($"Lockport {run} D{day} {destination} bought={bought} " +
                      $"prior={trip.Before} now={after} reason={trip.Reason}");
            day += bought ? 3 : 1;
        }
    }

    void OnDestroy() => world?.Dispose();
}
```

| Checkpoint | Lot always open | Surprise closure |
| --- | --- | --- |
| Day 5 | East 3/5 | East 3/5 |
| Day 8 after restoring the East trip | East 4/5 | East 1/5 |
| Days 9 and 10 | No trip | Another failure clears the favorite. Buying at West establishes West 2/5. |
| First purchase after reopening | Day 11, East 5/5 | Day 13, West 3/5 |

The fixture compresses travel to one frame. The host supplies a three-day refill, next-day retry after failure and closure dates. Those rules explain why the purchase dates differ. The SDK supplies each destination and habit update. The result depends on the fixed actor ID, seed, offered choices and feedback sequence. It demonstrates a remembered preference. LilThink receives no parking diagnosis.

## Adapt the example to an existing game

1. Move setup to the world owner. Declare the whole roster before opening. Use persistent keys, separate from display names. Keep the seed, IDs, registration order, activities and ordered labels stable across loads. Calling `.Actor("Sarah")` assigns a stable ID for a new game. Keep 19 to reproduce this trace.
2. Replace the loop with the actual departure event. Map `trip.Choice` to the game’s scene destination. Store that exact trip on the task. Replace the simulated result with checkout or final failure. Never report each parking probe separately. Inspect `world["Sarah"].Inspect("groceries")` without consuming a new choice.
3. Save world bytes and game state together. Include the host clock, actor, purpose, destination, in-flight progress and world changes. The example keeps these in memory. For a process restart, create the same setup and use `setup.Open(snapshot: savedBytes)` before starting another task. Retrieve `Pending("groceries")` and match the game’s saved destination. A null result means no outstanding trip. Reject inconsistent saves before swapping worlds.
4. Drop callbacks from the old timeline. A second completion or a callback on the old trip after Restore is rejected. Keep one outstanding trip per actor and activity. Dispose the world on unload. Use trusted local saves and preserve the old file if bindings differ.

For another check, import **Two Markets** from Package Manager. Two Markets runs for six days. The shortage lasts from day three through day five. Its day numbers differ from the parking example.
