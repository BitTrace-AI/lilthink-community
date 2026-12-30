# One resident, several habits

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

Follow [installation and first choice](UNITY.md) and the [single-trip example](LOCKPORT.md). Keep the installed local archive and native libraries unchanged.

## Start with the game's choices

For each activity write down when the game asks, which alternatives the resident knows are possible, where each one takes them, how the world actually changes and how the resident finds out whether the trip worked. Separate the name of the decision from its destinations. One persistent world can serve the entire population.

```csharp
var setup = new LilThinkSetup("village-two", seed: 903)
    .Actor("Pat")
    .Activity("food", "Bakehouse", "Fair")
    .Activity("work", "Mill", "Granary");
using var world = setup.Open();
var pat = world["Pat"];
var shift = pat.Choose("work", "Mill", "Granary");
// Illustrative outcomes only. Use the actual arrival in the game.
shift.Complete(false);
var supper = pat.Choose("food", "Fair");
supper.Complete(true);
var shiftHabit = pat.Inspect("work");
var mealHabit = pat.Inspect("food");
```

Declare the actual full roster before Open. Keep actor IDs, registration and label order stable. Each actor can hold separate preferences for up to 64 activities with 2–4 fixed choices each. Choose uses context 0. ChooseIn(activity, context, available) selects one of four discrete contexts 0–3. Inspect the corresponding context. Use the same context across a disruption and recovery when testing lasting effects. Changing context can hide the history you want to show.

## At the boundary

- Look up one stable activity key from the game task. Pass only reachable options known to the actor. An empty list gives Skipped. Do nothing to memory. Known closures can remove options. Stock or capacity discovered on arrival can legitimately cause failure.
- Store the selected destination on the task. The game owns scheduling, time, movement, queues, hard constraints, outcomes and any shared resources. It must also prevent an individual being in two places at once. The API permits only one pending trip per actor and activity across all contexts.
- On actual resolution call Complete(true or false) exactly once. Cancel an abandoned attempt with no feedback. The returned Favorite and Strength, trip.Before, Choice, Reason, Available and Explanation describe the decision. Record the game-side cause in a separate log. Prefer structured values over parsing display strings.
- Save the game's active task, actor, activity, context, label, destination and arrival time with all world resources, clock, rules and world.Save() bytes at the same boundary. Reopen the matching setup with snapshot and check Pending(activity) against the game before swapping timelines. Reject mismatches, discard callbacks from the old timeline and dispose old worlds. Give changed schemas distinct IDs and save files. Use trusted local saves only.
- Optional Routines v1 covers a schedule and one replenishable need. It requires pending trips to be resolved before BeginDay. A game with its own clock and multiple needs can use ordinary named activities without Routines. No Forge model is needed.

## Prove individual memory

Log actual offers, choices, prior and updated preferences, outcomes and resource changes. Compare people after the same options return. Count distinct actors and both options used, failures and successes per activity. A control can ask a second world with matching seed, roster, offers and order, cancelling each trip. That shows disagreements on the observed timeline only. A separate economy that executes the control's choices is a different comparison. Report which you used.

Test saves in motion for each activity. Restoring an old-format village into a new binding is not a migration path. Keep the original playable and its evidence separate.
