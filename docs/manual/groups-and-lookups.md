# Groups and Lookups

Use [GroupBy](../api/Linq.Reactive.GroupByExtensions.yml) to create one section per team. Each group
has a key and is itself a viewable source. Its lifetime starts with the first card for that key and
ends when the last card leaves.

## Move a card between teams

`ToLookup` starts observing the groups and indexes them by key. Here the team can change while the
card stays in the original list.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var cards = new ViewableList<(string Title, ViewableProperty<string> Team)> {
    ("Fix login", new("Web"))
};
var groups = cards.AsViewable().GroupBy(c => c.Team.AsSource(), c => c.Title);
var teams = groups.ToLookup(scope.Lifetime);
var originalWeb = teams["Web"].ToViewableList(scope.Lifetime);

Console.WriteLine(originalWeb[0]); // Fix login
cards[0].Team.Value = "Mobile";
Console.WriteLine(teams.Contains("Web")); // False
Console.WriteLine(teams.Contains("Mobile")); // True

cards.Add(("Check links", new("Web")));
Console.WriteLine(originalWeb.Count); // 0
var currentWeb = teams["Web"].ToViewableList(scope.Lifetime);
Console.WriteLine(currentWeb[0]); // Check links
```

## Follow a key across group lifetimes

The [lookup indexer](../api/Linq.Reactive.IViewableLookup-2.yml) returns the group that exists at
the time of the call, or an empty source if the key is absent. The second *Web* group has its own
lifetime. Reading the indexer again gives access to that group.

For a persistent section, observe the groups themselves. Filter by key and flatten matching groups
so each new *Web* group supplies its cards automatically.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var cards = new ViewableList<(string Title, string Team)>();
var web = cards.AsViewable()
    .GroupBy(c => c.Team, c => c.Title)
    .Where(group => group.Key == "Web")
    .SelectMany(group => group)
    .ToViewableList(scope.Lifetime);

cards.Add(("Fix login", "Web"));
cards.Clear();
cards.Add(("Check links", "Web"));
Console.WriteLine(web[0]); // Check links
```
