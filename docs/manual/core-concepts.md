# Core Concepts

An [`IViewableSource<T>`](../api/Linq.Reactive.IViewableSource-1.yml) describes which occurrences
are present. Calling `View` starts an observation. The handler runs once for each occurrence already
present and once for each subsequent arrival.

## Two lifetimes

The **observation lifetime** belongs to the caller. A window can pass its own lifetime to `View`
so closing the window stops every subscription it owns.

The **element lifetime** arrives with the value. Attach cleanup to it with `OnTermination`. Cleanup
runs when the element leaves the view or the observation ends, whichever happens first.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

var cards = new ViewableList<string> { "Review", "Review" };
int nextId = 0;

using (var window = Lifetime.Define()) {
    cards.AsViewable().View(window.Lifetime, (lifetime, title) => {
        int id = ++nextId;
        Console.WriteLine($"Show {id} ({title})");
        lifetime.OnTermination(() => Console.WriteLine($"Hide {id}"));
    });

    cards.RemoveAt(1);
    Console.WriteLine("Closing window");
}

cards.Add("Publish");
```

```text
Show 1 (Review)
Show 2 (Review)
Hide 2
Closing window
Hide 1
```

Each callback captures its own row ID. Removing the second card leaves the first row intact, even
though both titles compare equal. Closing the window removes the remaining row. Adding *Publish*
afterwards produces no output.

## Choose the source

- A list exposed through `AsViewable()` tracks occurrences independently and drops the indices.
- A set tracks one occurrence per member.
- A property exposed through `AsViewable()` has at most one active value. A change ends the old
  value's lifetime and starts a new one. An unset property starts with an empty view.
- A property exposed through `AsSource()` supplies values to operators that consume an
  `ISource<T>`, such as a [reactive filter](filtering-and-projection.md).

Each call to `View` starts a separate observation. To reuse the same computed rows across consumers,
[materialize the query](collections-and-aggregates.md) once and pass the resulting list to them.
