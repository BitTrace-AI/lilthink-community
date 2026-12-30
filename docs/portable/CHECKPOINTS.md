# Saving a world and its news together

**The rule is to restore one whole checkpoint.** Two saves can have the same tick, the same roster and valid individual files yet describe different decisions. In our control, the world from the first save loaded alongside the news from a different save at tick 17. Both individual decoders succeeded. The game would have resumed the wrong story.

## Choose a layout

Use a combined save when your world fits. Register `news.Fields(fields)` once at the top level of a new host schema and restore into fresh objects. The combined game fields have a 16 MiB limit. A default news table with no other game fields fit 19,691 residents in testing. Capacity and other fields change that number.

For a larger world, capture news separately with `news.Save()`. A 100,000-resident default table used about 81.3 MiB and restored byte for byte in testing. The two-file starter demonstrates the same pairing rule with two residents. It exists to show the boundary between your save slot and LilThink.

## Commit one checkpoint

1. At one tick, pause changes and capture the world, the decision session and news. Capture the stable roster and ID mapping, schema, capacities, pending deliveries and their timing. Only one writer owns this slot.
2. Allocate a **new generation** even when saving twice at the same tick. Never overwrite the last good generation. Write complete data files under the new generation and flush them.
3. Create a small record naming the generation, tick, schema and roster identity. Bind every payload by its exact digest. Include the host world and queue files when your game has them. The starter has a fixed roster and no delivery queue.
4. Write the record under a temporary name. Flush, close, then rename it to `commit` in the same directory. A directory without that final record is incomplete. Keep the previous complete save.

## Restore before changing live state

Search newest to oldest. Check the record, directory identity, expected roster and schema, and every file digest. Resume the decision session at the recorded tick. Restore the news into a fresh object with the same capacities. Validate the candidate world and delivery queue too. Swap in the new state only after all parts succeed. If one part fails, reject the entire generation and try its predecessor. If none works, retain the live state and report that recovery was unavailable.

The starter's `Market.cs` is a host-side example. A saved bakery receives five refusals at 2p. On the next day its remembered quote is 1p, the fresh comparison remains 2p and the news retains one source. Running a comparison leaves memory intact.

## Check it in a copy of your game

Save twice into an unused test slot. Change the second checkpoint's news bytes or leave its commit unfinished. Loading should fall back to the earlier complete checkpoint without touching it. Also test a wrong roster, files from different saves at the same tick and a slot with no intact pair. Use copied test data only.

The game owns storage, backups, cloud synchronization, concurrency and platform-specific durability. Local process interruption was tested on Linux. A successful rename alone does not establish power-loss durability on every filesystem. SHA-256 here detects mismatches. It does not establish the identity of a file's author. Do not load untrusted saves without your own input limits and validation.
