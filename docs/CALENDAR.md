# LilThink for Unity · individual calendars

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

Use the complete local tarball. See [history and session saves](HISTORY.md) and [timed jobs](LIFECYCLE.md). This extension works with one fixed roster and the existing native plugin. Configure dayTicks as 1440 × ticks per simulated minute. Use a fresh LTA3 slot. No wall clock, daylight saving, network or background time progression.

## Minimal program

Use BitTrace.LilThink. Here profile has dayTicks 1440, ordinary Food and Tea, Shift with workplace choices Works and Bakery, and Call with Cup and Bun. For Shift and Call set initial and rise to 0, threshold 90, critical 100, weight 4, cooldown and retry 1. Do not add legacy commitments to these two rules.

```csharp
var setup = new CharacterSetup("Harbor", profile, seed:903);
var plan = new ActivityPlan(setup, "Harbor-v1", new[]{"Bo","Mai","Kit"},
    24, new[]{60}, 0, (i,a,c)=>new ActivityTiming(5,2,5))
    .WithHistory(3).WithCalendar("Shift","Call", i => i==0
        ? new ResidentCalendar(new WeeklyWindow(480,960),new WeeklyWindow(1320,360),"Works",20)
        : i==1 ? new ResidentCalendar(new WeeklyWindow(1140,120),new WeeklyWindow(180,660),"Bakery",20)
        : new ResidentCalendar(new WeeklyWindow(540,1020),new WeeklyWindow(1320,360)));
using var game = new ActivitySession<int[]>(plan, ()=>new int[1], (s,f)=>f.Block(s));
var town = game.Town;
bool queued = town.Offer(2,1,"Cup",80,45,dutyOnly:true);
for(int t=1;t<=60;t++)
    town.Advance(t,setup.All,32,job=>{
        if(job.Task.Activity=="Call")game.World[0]++;
        return NeedResult.Success;
    });
if(!queued||game.World[0]!=1||!town.Calendar(1).Asleep)
    throw new System.InvalidOperationException();
```

## Time and work

- WeeklyWindow(startMinute,endMinute,days=127) uses minutes from midnight. Start inclusive 0–1439, end exclusive 0–1440. No equal endpoints. Default struct disables a window. Day zero starts at tick zero. Monday is bit 0, Sunday bit 6. The days mask names the starting days. Monday 22:00–06:00 (1320,360,1) continues until Tuesday 06:00. At Monday 00:00 a Sunday shift can already be in progress. There is no invented service before the simulation began.
- ResidentCalendar(rest,duty=default,workplace=null,leadMinutes=0) describes one weekly rest window and one weekly duty window with independent masks. They cannot overlap. Return a value per slot from WithCalendar. The function runs once for each person at plan creation. Vary by ID or read from validated data. Changing a schedule requires rebuilding the plan with a new save. People with no duty never choose Shift. A duty with no workplace holds the person on call for events. Off duty, ordinary needs compete normally.
- Only the dedicated Shift rule can start a workplace visit. Each work period admits one departure to the assigned choice, subject to the shared legal menu, budget and cooldown. If the workplace is unavailable the shift remains reserved, with no fictitious service. Do not count pay unless the host actually serves the person. Duty windows indicate when to **depart**. Service occurs after travel. The stay automatically extends through the scheduled end, or longer if required by the normal minimum stay. For traffic, build the return leg at max(arrival + baseStay, (int)town.Calendar(job.Index).DutyEnd) for Shift. Use that same Leave tick on recovery via the saved ActivityInfo. Revise still takes the absolute arrival, actual return duration and tag. A split shift crossing midnight never requires a second ticket.
- No ordinary departures start in a rest window or in the requested leadMinutes before duty or sleep. An existing journey always finishes, so a late arrival can shorten sleep or delay a shift. Pick leadMinutes for your longest ordinary round trip. Asleep means at home, idle and in the rest window. A sleeping person remains registered and keeps memory. Normal need pressure accrues with simulated time. A duty-only responder without a workplace remains available during duty. The host supplies their standby location and appearance.
- town.MinuteOfDay (0..1439) and town.Weekday (0..6) are derived from Tick. Use two digits for hours and minutes. town.ScheduleOf(i) returns Rest, Duty, Workplace and LeadMinutes. town.Calendar(i) exposes RestWindow, Asleep, OnDuty, DutyEnd, WakeAt, QueuedId, Priority and TripId. End times are absolute long ticks or −1 outside the window. A route may outlast the scheduled window.
- Reviews use the indexed wake queue. An eligible idle actor is scheduled for the next boundary if earlier than the usual review, subject to budget. Initial residents already on a shift can be due together. Stagger large rosters, monitor NextDue and use enough reviews. Sleeping and on-call residents consume occasional review slots. Keep rendering and inspection independent of simulation updates.

## Events

- Call town.Offer(index,id,destination,priority,expiresAt,wake:false,dutyOnly:false) between ticks. Use positive increasing serials per recipient. Set the event-only rule name in WithCalendar or pass null to disable events. The supplied destination must be a choice of that rule. Set expiry to an exclusive absolute tick at least two ticks ahead. A higher positive priority replaces the one queued event. Equal or lower priority, repeated accepted IDs and off-duty offers marked dutyOnly return false. Withdraw(index,id) retracts a queued offer. A delivered TripId remains on that trip record until the next departure. Only QueuedId identifies waiting work. Keep the world's incident ID and caller separately.
- Eligible alerts outrank shifts and ordinary needs. Only explicit wake:true overrides sleep. Duty-only eligibility is checked at the next tick and again at review. The shared menu, cooldown and budget still apply. The SDK never steals a live ticket. Busy recipients finish first. Expired offers cannot dispatch. If needed use the documented explicit Cancel separately. An alert is consumed at departure, identified by town.Calendar(job.Index).TripId, and receives feedback exactly once like any other job. During arrival use job.Task.Activity and job.Choice to resolve it.
- A game can first record a witnessed event, find an idle on-duty responder in the same district, then offer that responder a call to the affected venue. Use the actual arrival to end the incident. No witness, dispatch or incident outcome is supplied by the SDK. Use different rule names for patrons and responders even if the venue labels match. Bind location by activity **and** label.
- LTA3 saves bind the ordered schedule, rules and roster, and include outstanding event and shift state. History depth three with four activities costs 120 bytes per actor, plus 32 bytes per calendar row and one shared digest. Capture copies these columns into reusable buffers. The game payload still allows 16 MiB. The session validates a new world before replacing the old one. Reacquire all references after loading.

Windows x64 Mono / IL2CPP release. The normal timeline contracts remain available without WithCalendar.
