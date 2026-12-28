# ReactiveLINQ

[Manual](https://dducode.github.io/ReactiveLINQ/manual/introduction.html) · [Getting Started](https://dducode.github.io/ReactiveLINQ/manual/getting-started.html) · [API Reference](https://dducode.github.io/ReactiveLINQ/api/Linq.Reactive.html)

## The core idea

ReactiveLINQ lets you describe a changing collection with a LINQ query. You define the query once, then observe its results as elements appear, change, and disappear. The library uses `JetBrains.Lifetimes` to track how long each result belongs in the view.

Imagine a dashboard that shows cards from every visible board. Adding a card should add one row. Hiding a board should remove all its rows. Showing it again should include any cards added while it was hidden.

```csharp
var dashboard =
    from board in boards.AsViewable()
    where board.IsVisible.AsSource()
    from card in board.Cards.AsViewable()
    select $"{board.Name} / {card}";
```

The query describes which rows belong on the dashboard. The same operators that produce those rows also determine when to remove them.

## The `IViewableSource<T>` contract

Every viewable query exposes one operation through [`IViewableSource<T>`](https://github.com/dducode/ReactiveLINQ/blob/master/ReactiveLINQ/IViewableSource.cs).

```csharp
public interface IViewableSource<out T> {
    void View(Lifetime lifetime, Action<Lifetime, T> handler);
}
```

`View` calls the handler once for each occurrence already present, then once for each new arrival. Two lifetimes control what happens next.

- **Observation lifetime** — the caller passes this to `View`. Ending it stops the observation and ends all active element lifetimes.
- **Element lifetime** — the handler receives this alongside the value. It ends when that occurrence leaves the view or the observation ends, whichever comes first.

This lets you register cleanup at the point where you receive an element. Even if two cards have the same title, each occurrence has its own cleanup callback.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using LifetimeDefinition scope = Lifetime.Define();
var cards = new ViewableList<string> { "Fix login" };

cards.AsViewable().View(scope.Lifetime, (cardLifetime, title) => {
    Console.WriteLine($"+ {title}");
    cardLifetime.OnTermination(() => Console.WriteLine($"- {title}"));
});

cards.Add("Write tests");
cards.RemoveAt(0);
```

```text
+ Fix login
+ Write tests
- Fix login
- Write tests
```

The first line appears as soon as observation starts. Removing the first card runs its cleanup. Disposing `scope` at the end of the example runs the remaining cleanup.

Each operator can also use an element's lifetime to manage its own subscriptions. This is how a query can stop observing a board's cards as soon as that board leaves the result.

## Core operators

The dashboard uses three operators. To run the examples together, keep the three `using` directives from the previous example and replace the rest of the program with the following snippets in order.

```csharp
using LifetimeDefinition scope = Lifetime.Define();

var boards = new ViewableList<(string Name, ViewableProperty<bool> IsVisible, ViewableList<string> Cards)> {
    ("Inbox", new(true), new() { "Fix login" }),
    ("Backlog", new(false), new() { "Write tests" })
};

var source = boards.AsViewable();
```

`AsViewable()` exposes a list, set, or property as an `IViewableSource<T>`. The operators below build new sources. Calling `View` or `ToViewableList` starts an observation. The latter gives you a read-only list of the current results in arrival order.

### `Select` — project each element

`Select` runs the selector once when an element enters the view. The projected value inherits that element's lifetime. Removing a board therefore removes its projected name. If the projection needs to manage a subscription, use the overload that passes `(lifetime, element)` to the selector.

```csharp
var names = source.Select(board => board.Name).ToViewableList(scope.Lifetime);
Console.WriteLine(string.Join(", ", names)); // Inbox, Backlog
```

A selector such as `board => board.IsVisible.Value` reads the value at the time of projection. To react to later changes, pass the property itself to an operator that observes it.

### `Where` — control membership

A predicate returning `bool` tests each element once when it enters the source. A predicate returning `ISource<bool>` lets an element enter and leave the filtered view while it remains in the original collection.

```csharp
var visibleBoards = source.Where(board => board.IsVisible.AsSource());
var visibleNames = visibleBoards.Select(board => board.Name).ToViewableList(scope.Lifetime);

Console.WriteLine(string.Join(", ", visibleNames)); // Inbox
boards[1].IsVisible.Value = true;
Console.WriteLine(string.Join(", ", visibleNames)); // Inbox, Backlog
```

`AsSource()` exposes the property's current value and subsequent changes. Each transition to `true` starts a new lifetime in the filtered view. A transition to `false` ends it.

### `SelectMany` — observe nested sources

`SelectMany` observes an inner source for each outer element. In the dashboard query, the second `from` selects a board's cards, and the final `select` combines the board and card into a row.

```csharp
var dashboard = visibleBoards.SelectMany(
    board => board.Cards.AsViewable(),
    (board, card) => $"{board.Name} / {card}");

var rows = dashboard.ToViewableList(scope.Lifetime);
Console.WriteLine(string.Join(", ", rows)); // Inbox / Fix login, Backlog / Write tests

boards[0].IsVisible.Value = false;
boards[0].Cards.Add("Review logs");
Console.WriteLine(string.Join(", ", rows)); // Backlog / Write tests

boards[0].IsVisible.Value = true;
Console.WriteLine(string.Join(", ", rows)); // Backlog / Write tests, Inbox / Fix login, Inbox / Review logs
```

When `Where` removes Inbox from the visible boards, its lifetime ends. That also ends the subscription to its cards and removes its rows. Showing Inbox again starts a fresh observation of its current cards, so both rows appear at the end of the list.

## Documentation

To preview the [documentation site](https://dducode.github.io/ReactiveLINQ/) locally, run these commands
from the solution directory with the .NET 9 SDK installed.

```sh
dotnet tool restore
dotnet restore ReactiveLINQ/ReactiveLINQ.csproj
dotnet docfx docs/docfx.json --serve
```

Edit the manual in `docs/manual` and the API comments in `ReactiveLINQ`. DocFX generates `docs/api`
and `docs/_site` during the build.

The [Docs workflow](https://github.com/dducode/ReactiveLINQ/actions/workflows/docs.yml) publishes
the site on pushes to `master` or `main` and supports manual runs. For the first deployment, select
**GitHub Actions** under **Settings → Pages → Build and deployment → Source**.

---

[Changelog](https://github.com/dducode/ReactiveLINQ/blob/master/CHANGELOG.md) · [MIT License](https://github.com/dducode/ReactiveLINQ/blob/master/LICENSE)
