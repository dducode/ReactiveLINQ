# Filtering and Projection

A board may change its visibility while it stays in the same list. The type of the predicate
determines whether the query follows that change.

## Read once or keep observing?

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var boards = new ViewableList<(string Name, ViewableProperty<bool> Visible)> {
    ("Inbox", new(true))
};
var source = boards.AsViewable();

var initiallyVisible = source.Where(b => b.Visible.Value)
    .Select(b => b.Name).ToViewableList(scope.Lifetime);
var visibleNow = source.Where(b => b.Visible.AsSource())
    .Select(b => b.Name).ToViewableList(scope.Lifetime);

boards[0].Visible.Value = false;
Console.WriteLine(initiallyVisible.Count); // 1
Console.WriteLine(visibleNow.Count);       // 0

boards.RemoveAt(0);
Console.WriteLine(initiallyVisible.Count); // 0
```

The first predicate returns a `bool`. It runs once per arrival, so the first list keeps *Inbox*
until the board leaves the source. A newly added board gets its own test.

The second predicate returns an `ISource<bool>`. The board stays out of the result until the first
`true`. Each transition to `false` ends its filtered lifetime. A later `true` starts a fresh one.

## Follow a changing title

`Select` runs once when an element enters its input view. Reading `card.Title.Value` there captures
the current title. To follow edits, expose the title as a view and use `SelectMany`.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var titles = new ViewableList<ViewableProperty<string>> { new("Draft") };
var rows = titles.AsViewable()
    .SelectMany(title => title.AsViewable())
    .ToViewableList(scope.Lifetime);

titles[0].Value = "Ready";
Console.WriteLine(rows[0]); // Ready
```

Changing the title ends the lifetime of *Draft* and adds *Ready*. Removing the property from
`titles` also stops the inner observation. The same rule applies when the inner source is a
[whole collection](common-patterns.md).

See [Where](../api/Linq.Reactive.WhereExtensions.yml), [Select](../api/Linq.Reactive.SelectExtensions.yml),
and [SelectMany](../api/Linq.Reactive.SelectManyExtensions.yml) for the lifetime-aware overloads.
