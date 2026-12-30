# Alderwick · Would Will help a stranger?

[Home](../../README.md) · [Get the Windows player](../../docs/DOWNLOADS.md) · [Try Millhaven](../millhaven/README.md)

Rio freezes outside Nova. Will hears about it over the staff radio. Take away Will's trust in Rio and ask the same question again.

**Alderwick 0.8.2** · Windows x64 · Earlier self-contained LilThink 1.0.0 build

After extracting the ZIP, open **START HERE.txt** beside the game for [Windows launch help](../../docs/DOWNLOADS.md#windows-first-launch). Open **PLAY.txt** for a walkthrough.

This standalone Unity game includes LilThink. Get the free [player license](../../docs/legal/Players.md) to play. Developers can [try the decision API without Unity](../../docs/STANDALONE.md).

## Try it

[Verify the unsigned Windows ZIP and check first-launch guidance](../../docs/DOWNLOADS.md#windows-first-launch) before opening the game.

1. Extract the complete player ZIP into its own writable folder. Open `Alderwick.exe`. The city runs in observer mode. Choose **See LilThink in action**.
2. Watch Will cross the plaza to **Help**. Click **Remove trust and rerun**. Will chooses **Watch**. The crowd, available actions and profiles stay fixed. The game supplied the original friendship.
3. Choose **Continue with trust** and follow **See the outcome**. The game rewards reaching Rio and scores freezing in an unresolved disturbance as a poor result.
4. Watch the second crowd after recovery. Compare Rio's response with the neutral-feedback control. Select **How it works** to see the integration.

![Will choosing Help with trust and Watch without it](../../assets/alderwick.png)

## Separate trust from experience

The first comparison changes one directed relationship. Will's signal confidence goes from 100 to 70 and his help bonus falls from 98 to zero when trust is removed.

The second comparison changes the group's feedback. Rio freezes again with neutral feedback and flees with the original outcomes. **12 of 32 staff changed actions** in the displayed repeat encounter. That comparison cannot isolate every influence on Rio.

![Rio chooses Flee after the earlier outcome and Freeze under neutral feedback](../../assets/alderwick-memory.png)

## Take it into your game

Unity chooses 16 direct witnesses, connects 16 one-hop radio listeners, filters the legal reactions and supplies the outcomes. LilThink uses the [reaction history](../../docs/REACTIONS.md) and [social information](../../docs/SOCIAL.md) to choose. Unity selects a target for a helper and moves each person. The scene runs from a seeded starting point and uses live decisions.

**Back to city** restores your original city. The guided branch stays in memory. To try persistence, return to the main game, trigger **Crowd**, select **Save** during the response, close, reopen and select **Load**. Use a separate extraction for a new slot. See `PLAY.txt` for controls.

Alderwick tracks 100,000 persistent identities. Only a subset is drawn or simulated in street detail. The 32-person incident illustrates a decision loop. It provides no frame-rate guarantee for another game. Use the linked current guides for new integrations. This player uses an earlier runtime build. Leave its files together and use the [current SDK](../../docs/DOWNLOADS.md) for your own projects.


[Showcase player license](../../docs/legal/Players.md)
