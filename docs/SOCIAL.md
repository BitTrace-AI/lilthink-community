# LilThink for Unity · trust, warning and assignments

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

Use the complete [local package](UNITY.md). [ReactionBank](REACTIONS.md) supplies moods and action memory. [Calendars](CALENDAR.md) supply sleep and eligibility. [Sessions](HISTORY.md) save the game and SDK at one tick.

## A bystander hears their friend

Use BitTrace.LilThink. Inputs are observer IDs in your roster, not GameObjects. In this deliberately constrained example the first actor is already known to freeze. In a game let each actor choose among every feasible action.

~~~csharp
var minds=new ReactionBank(3,i=>new Personality(45,30,65,55));
var social=new SocialWorld(minds);
social.SetTrust(1,0,90);
var people=new[]{
    new Observer(0,true,Reaction.Freeze),
    new Observer(1,false,Reaction.All),
    new Observer(2,false,Reaction.All,false)
};
var links=new[]{new Contact(0,1),new Contact(0,2)};
int reached=social.ObserveGroup(1,144,Stimulus.Disturbance,70,people,links);
var cue=social.At(1);
if(reached!=2 || cue.Source!=0 || minds.Inspect(1,144).Action!=Reaction.Help)
    throw new System.InvalidOperationException();
social.Resolve(0,1,ReactionResult.Neutral);
social.Resolve(1,1,ReactionResult.Good);
if(social.Trust(0,1)!=12 || social.Reputation(1)!=8)
    throw new System.InvalidOperationException();

var board=new DutyBoard(2);
board.Start(0,2,1,3,42);
int unit=board.Dispatch(1,1,3,80,new[]{new Candidate(0,8)});
board.Arrive(unit,1);
board.Complete(unit,1);
int resumeAt=board.At(unit).Checkpoint;
board.Resume(unit,1,resumeAt);
~~~

## Group observation

- Construct **one** SocialWorld per ReactionBank. ObserveGroup(serial,minute,kind,intensity,people,links) uses the same absolute minute, increasing event serial, legal action flags and 0..100 intensity as Observe. Neither call needs wall time. Only submit the local candidate set. No world scan. Supply one Observer(id,direct,allowed,available=true) per candidate. Set available=false for asleep, absent or otherwise ineligible people. Pass a Contact(source,listener,clarity=100) for each possible directed cue. Clarity is 0..100. Both endpoints must be in the input set. Use Array.Empty<Contact>() for no links.
- Direct, available witnesses react first. Only they originate a cue. The SDK picks the highest-confidence eligible link per indirect listener, breaking ties by lower source ID. It filters weak cues, inherits alarm from the source's current fear, and lets trust, source reputation, distress and recipient empathy influence the decision. No cascade beyond one hop. Same serial twice is rejected for recipients already reached. Complete the group in one call. People without usable links or availability are untouched.
- Read social.At(i).Serial == serial to identify the reached set. Direct means firsthand. Source is -1 for firsthand or no record. Confidence, Intensity, Trust, Reputation, Alarm and HelpBoost describe the cue at observation. Compare with minds.Inspect(i,minute).Action and the winning Score. HelpBoost is a temporary addition to the Help score for a distressed contact. It never permits an illegal choice, never replaces a personal bias and only applies to Help. A person can still choose to leave. Calls and other actions are intents for your world. No path or dispatch happens automatically.
- Use social.Resolve(i,serial,result) exactly once per reached person, **instead of** separately resolving the reaction. Resolve after an observable game outcome. Successful Help or Call raises the actor's reputation by 8, failure lowers it by 8, bounded ±100. Indirect help changes the source's trust in the helper by ±12. Neutral leaves these unchanged. social.SetTrust(listener,source,0..100) stores up to two directed relationships per person. Zero clears. A weaker new tie is discarded when full and false is returned. Read Trust(listener,source) and Reputation(i). Resolve in stable ID order.
- Compare the same event, people, profiles, times and allowed actions in a second clean bank with links intact and original trust removed. This isolates the effect of trust. Remove links to isolate reach. Use equal inputs and neutral feedback after recovery to test outcome learning separately. Never describe a forced menu as a learned choice.

## Interruptible duties

A DutyBoard holds 1..4096 slots. A slot is a job post, separate from its current occupant. Keep the slot stable while the host moves the vehicle. Start(slot,actor,role,area,checkpoint) begins a Routine with a unique actor index 0..99999, positive role and nonnegative area and checkpoint. Use Pass(slot,nextCheckpoint) while on routine. The checkpoint is an opaque resumption target such as the next stop on a patrol or delivery. The host owns movement.

- For a service request call Dispatch(task,role,area,priority,candidates,outsidePenalty=15). Use strictly increasing positive task IDs across the board. Candidate(slot,minutes,eligible=true) carries a host ETA and hard eligibility. Pass false for sleepers, off-shift, inaccessible or otherwise unavailable units. Minutes and penalty are 0..1000000. The SDK selects the cheapest eligible Routine of the correct role by ETA plus outside-area penalty, then lower actor ID. Returns the winning slot or -1 for stale/duplicate tasks or no service. A failed search can retry. Priority is positive request metadata, passed through to an optional calendar Offer. A second request cannot steal a busy slot.
- From assignment, At(slot) exposes Actor, Role, Area, Checkpoint, Task, Priority, Cost and Phase. Responding suspends the routine. Arrive(slot,task) at the actual scene enters Serving. Complete(slot,task) starts Returning. Recall(slot,task) abandons an in-flight response and starts Returning. Drive back and call Resume(slot,task,checkpoint) only at that saved checkpoint. End(slot) takes a Routine off duty. Let an active task finish before changing its occupant.
- Board assignments and physical checkpoints work independently of timeline trips. With a calendar, standby means duty with no workplace. Check actual duty and availability before dispatch. If also booking a timeline Call, use the selected actor for the reservation, honor rejected offers, keep only one trip and align arrival with the vehicle. A board does not cancel a live timeline ticket. Traffic, routes, on-duty data, interruptions of non-board activities and effects belong to the game.

## One authoritative save

In the host State constructor create minds, then social=new SocialWorld(minds) and duties=new DutyBoard(slots). In State.Fields use minds.Fields(f), social.Fields(f), duties.Fields(f) in that order at the top level. Include contacts or other information needed after loading, physical lane positions, event state, task IDs and host clock. Bump the game schema and start a new slot. Restore the whole paired state, reacquire references, and continue pending work without observing twice. Check actor indices against your actual roster and validate host task bindings on restore. The extra SocialWorld payload costs 28 bytes per resident plus 8 bytes. DutyBoard costs 36 bytes per post plus 12 bytes. The 16 MiB host limit still applies. Use trusted local saves.
