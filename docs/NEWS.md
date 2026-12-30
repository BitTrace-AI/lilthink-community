# Town news · the bridge at 7 a.m.

**LilThink · Windows x64** A radio station mistakenly reports a bridge closed to pedestrians. Only trucks are barred. Who changes course? What happens when the correction reaches only half the town?

## Try Bridge News

**Without installing the SDK.** [Download the offline replay](https://github.com/BitTrace-AI/lilthink-community/releases/download/v1.0.0/Bridge-News.html) and compare its [checksum](DOWNLOADS.md). Open the saved HTML file in a browser. Start at 07:40, turn gossip off and watch Kit change plans. The replay uses recorded SDK results. The examples below run the simulation.

[Schedule B](legal/Materials.md) covers the Bridge News C# sample alongside Shop and Two Markets. You can also run the optional HTML replay locally as supplied for evaluation. Its presentation and artwork are separate from the C# sample.

**Unity 6.3 Mono or IL2CPP.** Install the [local Unity package](UNITY.md). In Package Manager import **Bridge News**, add the BridgeNews component to an empty GameObject and press Play. The Console prints five checkpoints. Toggle gossip, radio correction, television or skepticism and replay the same morning.

**Standalone C#.** After unpacking the tarball as described in the [standalone guide](STANDALONE.md), use the same Windows x64 compiler and five matching DLLs. Compile the single file `package/Samples~/BridgeNews/BridgeNews.cs` beside the libraries with a reference to `BitTrace.LilThink.dll`. Run its executable from that directory.

| Time | Default morning |
| --- | --- |
| 07:00 | Nell hears the radio and plans a detour. Ada watches Trade TV and plans to walk. |
| 07:20 | Nell tells Bo. He changes his route. |
| 07:40 | Bo tells Kit. Local TV shows walkers crossing. Kit has conflicting evidence and asks. |
| 08:05 | The station corrects its bulletin. Nell updates Bo. Kit misses the correction. |
| 08:20 | Kit sees the sign. Kit trusts the radio less for road news and Local TV more. |

The host previews possible routes using weighted choices and cancels each preview. No trip outcomes are invented. The trust change comes from Kit checking the facts. A resident who did not check learns no credibility lesson.

## Minimal conversation

~~~csharp
var news = new NewsMemory(residents: 2);
news.SetTrust(0, 101, 85);   // Resident 0 trusts the station.
news.SetTrust(1, 101, 75);
news.SetTrust(1, 11, 80);    // Resident 0 speaks as source 11.
var bulletin = new NewsReport(story: 42, topic: 5, origin: 101,
    supports: true, issued: 420, expires: 600);
news.Hear(0, 420, bulletin);
if (news.TryShare(0, 42, 440, 11, out var report))
    news.Hear(1, 440, report); // Only if the two residents meet.
var belief = news.Inspect(1, 42, 440);
~~~

Use one NewsMemory per simulation, on its owner thread. Resident indices start at zero. Give every speaker and outlet a stable positive source ID in a shared namespace. Each positive story ID means one testable yes/no claim. Use a fresh ID for a new incident. A topic groups related claims for credibility. Use the same tick unit for all times. The host supplies events, wording, editorial viewpoints, programs, habits, deadlines, eligibility, encounters, and the observable consequences of decisions.

## Design the channels

Offer stations through `TuneIn(actor, topic, outlets)`. The host supplies each resident's current interest (0–100) and availability. Zero interest opts out. The best score wins (twice interest plus trust), with the lowest source ID breaking ties. Zero means no station. Reuse an offer array in hot loops. A favorite station can still be unreliable. The existing activity API can separately learn preferences for small fixed menus.

- A new report from an independent origin adds evidence. A repeat has no extra vote. Use the same origin when two stations cite the same interview. A shorter path for the same revision replaces a longer one.
- A correction keeps story, topic, origin and exclusive expiry. Raise the revision, keep the issuing tick nondecreasing and deliver it only to listeners who actually hear it. Old versions cannot displace it. Other witnesses keep their own accounts.
- A speaker can share the strongest account supporting their view above a chosen threshold. Retellings keep the origin. Use `report.Retell(false)` after TryShare to simulate a changed meaning. Each hop removes ten percentage points of transmission quality, up to eight hops. Schedule each encounter in the host. Avoid a global broadcast unless everyone actually has access.
- Evidence uses the lower of responsible-source trust and messenger trust, scaled by clarity and hop quality. Add signed votes and clamp to ±100. Above or equal to +50 means Believe, at or below −50 means Doubt. Weak or conflicting evidence means Verify. Unknown means no live report. These scores are gameplay weights. Do not interpret them as calibrated probabilities.
- Only call `Verify` when this resident checks a real outcome. Each responsible source learns once per story, gaining 6 or losing 12 trust on the topic. A distortion is attributed to its editor. General trust stays intact. A verified resident knows the answer until expiry. To tell others as an eyewitness, publish a firsthand report using that resident's source ID. Trust is separate from the two relationship slots used by SocialWorld.
- Handle `NewsReceipt` explicitly. MemoryFull declines a new story when all slots are live. OriginsFull declines a fourth origin. Existing origins can still correct themselves. Expired slots are reused. Check `NewsFeedback.NoRoom` and the return value of SetTrust. ForgetTrust releases a trust slot. A missing topic falls back to general trust, then 50. A stored zero is valid.

## State and compatibility

Default capacity is eight stories per person, three origins per story and twelve source/topic trust slots. Costs are 852 bytes of row data per person plus fixed overhead. Set story and trust capacities independently from 1 to 64, with up to 100,000 residents. Keep the same roster, meaning of IDs and capacities when reloading.

**Combined saves.** `SaveGame` allows **16 MiB for all game fields together**. With the default capacities and no other game fields, the tested maximum is **19,691 news residents**. The next resident exceeds the limit. Other fields leave less room for news. If you change capacities, check the encoded size with your actual schema.

**Larger towns.** At the same game tick, pause updates and capture `news.Save()` alongside the matching world and decision state. Keep the news table out of the combined fields. Give both snapshots the same checkpoint ID and tick. Save the roster, ID mapping, pending deliveries and their timing with that checkpoint. Keep the previous complete pair until both new files are safely stored.

On load, check that the checkpoint IDs, ticks and roster match. Create a fresh `NewsMemory` with the original capacities and call `news.Restore(bytes)` on it. Resume play only after both snapshots load successfully. If either is missing or invalid, fall back to the previous complete pair. A separate default **100,000-resident** news snapshot restored byte for byte in testing. Allow about **81.3 MiB** for the news table alone.

**Combined save setup.** For a town that fits, call `news.Fields(fields)` once at the top level of a **new** host schema. Construct a fresh candidate object with matching capacities and schema before reading. For a pending message queue, call `fields.Rows(outbox, NewsReport.Fields)` on a fixed `NewsReport[]` with `default` for empty slots. Save recipients and delivery ticks alongside it. Save the host clock, current facts, listening schedules and source dictionary at the same tick. Existing slots without NewsMemory can continue unchanged. Use the previous schema to read legacy data, then initialize news memory explicitly in a new slot. Keep a backup before migration.

Install all five libraries from the same SDK together. No new native library is required. Keep the original distribution available when testing an earlier build.
