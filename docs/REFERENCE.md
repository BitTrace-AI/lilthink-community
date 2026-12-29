# C# reference · Decision sessions

For game data and decisions in one checkpoint, start with [SaveGame](DECISION-SAVE.md).

[Guide index](README.md) · [Working example](DECISION-SESSION.md) · [Weighted trace](WEIGHTED-CHOICES.md)

Use `using BitTrace.LilThink;`. Signatures below are for the `1.0.0` C# package. Optional arguments show their defaults. Keep calls on one simulation thread.

## 1. Declare the plan

| Constructor or method on `DecisionSetup` | Meaning |
| --- | --- |
| `new DecisionSetup(string id, uint seed = 0)` | Start a repeatable plan. |
| `DecisionSetup Actor(string key, TradeStyle style = TradeStyle.Cautious)` | Add an actor with an initial commercial style. |
| `DecisionSetup Weighted(string name, LilThinkWeights weights, params string[] options)` | Declare a named choice with 2–4 distinct, ordered option labels. |
| `DecisionSetup Price(string name, QuoteSide side)` | Declare one standing contract. Use `QuoteSide.Buy` for a bid and `QuoteSide.Sell` for an ask. |
| `LilThinkDecisionSession Open()` | Start a new timeline using a copy of the plan. |
| `LilThinkDecisionSession Resume(byte[] checkpoint, long tick)` | Create a new timeline from matching LDS1 bytes and host tick. |

Keys are 1–32 ASCII characters, beginning with a letter. Use letters, digits, underscores and hyphens. Use the same spelling and case on every call. Limits are 100,000 actors, 64 named activities and 2,000,000 actor/activity pairs per plan. These are configuration limits. Measure performance in your own game.

## 2. Supply choices and inspect the result

| Constructor or method | Inputs and result |
| --- | --- |
| `new LilThinkOption(string key, int benefit, int service = 0, int risk = 0, bool allowed = true)` | Benefit and service range from −10,000 to 10,000. Risk ranges from 0 to 10,000. The game sets `allowed`. |
| `new LilThinkWeights(byte benefit, byte service, byte risk, byte memory)` | Each weight is 0–255. At least one must be positive. Argument order matters. |
| `static int LilThinkDecisions.Score(LilThinkWeights weights, LilThinkOption option, LilThinkPreference history)` | Score one option. Pass `default` for no memory. Score does not apply the legal filter. |
| `LilThinkPreference Inspect(string actor, string name)` | Session method. Reads the actor's current preference without issuing a decision. |
| `LilThinkTrip Choose(string actor, string name, out string reason, params LilThinkOption[] options)` | Session method. Pass 1–4 distinct declared options, including any blocked ones marked `allowed: false`. The output reason explains the ranking. |
| `LilThinkTrip Pending(string actor, string name)` | Session method. Returns the outstanding weighted trip or `null`. Use this after a load. |
| `LilThinkPreference Complete(bool succeeded)` | Trip method. Resolve a real success or setback once and return the resulting preference. |
| `LilThinkPreference Cancel()` | Trip method. End the outstanding trip without a lesson. |

The score is benefit × its weight, plus service × its weight, minus risk × its weight. Only the remembered favorite gets the extra memory weight × strength. Among legal options only the maximum scores reach the final choice.

| Read on the result | Interpretation |
| --- | --- |
| `LilThinkPreference.Favorite`, `Strength` | A string label or `null` and a `uint` from 0 to 5. Strength is a memory signal, not a probability. |
| `LilThinkTrip.Skipped`, `Choice` | With all supplied options blocked, `Skipped` is true and `Choice` is null. There is no pending trip to resolve. Passing an empty weighted option array is invalid. |
| `LilThinkTrip.Before` | Preference used for this choice. |
| `LilThinkTrip.Available` | String array of tied leaders **after** weighted filtering. Preserve the full menu and restrictions separately. |
| `LilThinkTrip.Reason`, `Explanation` | Final selection reason and a readable summary. The `out string reason` from `Choose` explains why the ranking produced the shortlist. |

## 3. Set a price and collect feedback

| Method on `LilThinkDecisionSession` | Meaning |
| --- | --- |
| `LilThinkPosting Post(string name, int period, string actor, int stock, int target, uint mask = 15, bool suspended = false)` | Close the last posting and open the next. Periods start at zero or higher and must increase per contract. Use `actor: null` to leave the counter vacant. |
| `LilThinkPosting this[string name]` | Retrieve the most recent posting by contract, for example `game["Bread"]`. Post once before using the indexer. |
| `TradeStyle Style(string actor)` | Read the actor’s configured style. |
| `void SetStyle(string actor, TradeStyle style)` | Change future postings. An open price keeps its original style until close. |

Supply stock from 0 to 1,000,000 and target from 1 to 1,000,000. Mask bits 1, 2, 4 and 8 enable tiers 1, 2, 3 and 4 respectively. Use `mask: 5` to permit only tiers 1 and 3. Zero is invalid for an occupied posting. [Trade styles and success rules](DECISIONS.md) explain feedback.

| Member on `LilThinkPosting` | Meaning |
| --- | --- |
| `string Name`, `string Owner`, `int Period` | Contract, current owner and period. A vacant posting has no owner. |
| `bool Active`, `bool Suspended`, `int Price` | Trade only when active. A vacancy returns price 0. A suspended posting can still retain a price. |
| `int Offers`, `int Fills` | Running counts for the current period. Read here for live progress. |
| `void Record(bool filled)` | Add one eligible opportunity and whether it succeeded. |
| `void Record(int opportunities, int filled)` | Add a batch of new outcomes, not cumulative totals. From 0 to 1,000,000 opportunities per period with fills between 0 and opportunities. |
| `void Suspend()` | Exclude this period from learning. Subsequent valid reports are ignored until the next posting. |
| `QuoteInfo Current`, `QuoteInfo Last` | Current quote or null if vacant. Previous closed quote only if the same owner continued. |

Read `Current.Price`, `Current.WithoutMemory`, `Current.Prior`, `Current.Style`, `Current.Stock` and `Current.Target` for the opening comparison. Read `Last.Filled`, `Last.Opportunities` and `Last.MetGoal` after the next posting. A null `MetGoal` means no usable evidence. The prior owner’s results do not transfer to their replacement.

## 4. Save and release

`byte[] Save(long tick)` captures the session at a nonnegative simulation tick. Save ticks may repeat but cannot move backwards. Use `Resume` on the original plan, then reacquire active work. Call `void Dispose()` on each session you finish using. The session owns the underlying world. Expired postings and old trips cannot be reused for feedback. See [the host save checklist](DECISION-SESSION.md).
