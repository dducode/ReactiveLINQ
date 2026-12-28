# Combining Sources

Choose a pairing rule before combining two collections. A card and a team member may share a key,
a reviewer may take the next waiting card, or every reviewer may need to see every card.

| Operator | Which pairs appear? |
| --- | --- |
| [Join](../api/Linq.Reactive.JoinExtensions.yml) | Every pair with equal keys |
| [Zip](../api/Linq.Reactive.ZipExtensions.yml) | Each arrival with the oldest waiting occurrence on the other side |
| [Cross](../api/Linq.Reactive.CrossExtensions.yml) | Every active combination |

A pair leaves when either input occurrence leaves. A join can also lose a pair when a key changes.

## Reassign a card

Use a reactive key for the assignee and a fixed key for the team member. The same query follows
reassignments and changes to the team roster.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var cards = new ViewableList<(string Title, ViewableProperty<int> Owner)> {
    ("Fix login", new(1))
};
var team = new ViewableList<(int Id, string Name)> { (1, "Lee"), (2, "Sam") };

var rows = cards.AsViewable().Join(
    team.AsViewable(),
    card => card.Owner.AsSource(),
    member => member.Id,
    (card, member) => $"{card.Title} / {member.Name}"
).ToViewableList(scope.Lifetime);

Console.WriteLine(rows[0]); // Fix login / Lee
cards[0].Owner.Value = 2;
Console.WriteLine(rows[0]); // Fix login / Sam
team.RemoveAt(1);
Console.WriteLine(rows.Count); // 0
```

If two members share an ID, each contributes a separate row for each matching card. For a lookup
that returns the whole group for a key, see [Groups and Lookups](groups-and-lookups.md).

## Pair once or pair with everyone?

With two cards and one reviewer, `Zip` creates one assignment. `Cross` creates two possible reviews.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var cards = new ViewableList<string> { "Login", "Search" };
var reviewers = new ViewableList<string> { "Lee" };
var assignments = cards.AsViewable().Zip(reviewers.AsViewable()).ToViewableList(scope.Lifetime);
var reviews = cards.AsViewable().Cross(reviewers.AsViewable()).ToViewableList(scope.Lifetime);

Console.WriteLine(assignments[0]); // (Login, Lee)
Console.WriteLine(reviews.Count);  // 2
cards.RemoveAt(0);
Console.WriteLine(assignments.Count); // 0
Console.WriteLine(reviews.Count);     // 1
reviewers.Add("Sam");
Console.WriteLine(assignments[0]); // (Search, Sam)
```

Each occurrence participates in at most one `Zip` pair per observation. After *Login* leaves, Lee
has already paired once. *Search* waits for the next reviewer.
