# Working profiles for the population examples

Save the code below as `ExampleProfiles.cs` and compile it alongside your example in the same assembly. Each guide’s C# block goes inside its own method. Import the namespaces listed in that guide. Use one guide at a time.

- [Scheduled](SCHEDULED.md) and [Stream](STREAM.md) use `Markets()`. The Meal rule offers Miso and Kelp.
- [History](HISTORY.md) and [Background](BACKGROUND.md) use `Town()`. Food, Shift and Tea each have two destinations.

These illustrative profiles use a 900-tick day and growth rules without numeric fact inputs. The Coin input in the separate [Characters example](CHARACTERS.md) is incompatible with the scheduled and streaming examples.

~~~csharp
using BitTrace.LilThink;

static class ExampleProfiles
{
    static CharacterNeed Need(string key, string a, string b) =>
        new CharacterNeed {
            name = key, choices = new[] { a, b }, initial = 70,
            every = 5, rise = 5, threshold = 50, weight = 4,
            cooldown = 1, retry = 1, critical = 100
        };

    public static CharacterProfile Markets() => new CharacterProfile {
        version = 1, dayTicks = 900,
        rules = new[] { Need("Meal", "Miso", "Kelp") }
    };

    public static CharacterProfile Town() => new CharacterProfile {
        version = 1, dayTicks = 900,
        rules = new[] {
            Need("Food", "Cafe", "Bakery"),
            Need("Shift", "Farm", "Mill"),
            Need("Tea", "Book", "Park")
        }
    };
}
~~~
