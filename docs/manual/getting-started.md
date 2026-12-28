# Getting Started

Create a console app that keeps a list of open card titles. Run these commands in a directory
where you want to create the project.

```sh
dotnet new console -n CardBoard -f net9.0
cd CardBoard
dotnet add package ReactiveLINQ
```

ReactiveLINQ targets `net9.0`, `net472`, and `netstandard2.0`. NuGet also installs
`JetBrains.Lifetimes`, which provides the mutable collections, properties, and lifetimes.

## Watch a card close

Replace `Program.cs` with the following code.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var cards = new ViewableList<(string Title, ViewableProperty<bool> Open)> {
    ("Fix login", new(true))
};

var openTitles =
    from card in cards.AsViewable()
    where card.Open.AsSource()
    select card.Title;

var rows = openTitles.ToViewableList(scope.Lifetime);
Console.WriteLine(string.Join(", ", rows));

cards.Add(("Write tests", new(true)));
Console.WriteLine(string.Join(", ", rows));

cards[0].Open.Value = false;
Console.WriteLine(string.Join(", ", rows));
```

Run `dotnet run`. The same `rows` instance supplies all three lines.

```text
Fix login
Fix login, Write tests
Write tests
```

`AsViewable()` exposes the cards to the query. Calling `ToViewableList` starts the observation,
so the initial card appears immediately. The second card enters when you add it to the list.

Closing the first card changes a property. Both cards still exist in `cards`, but the filter
observes `Open` through `AsSource()` and removes the first title. Try reopening the card with
`cards[0].Open.Value = true`. Its title will appear after *Write tests*.

When the program leaves the scope, disposing `scope` stops the observation and clears the result
list. [Core Concepts](core-concepts.md) shows how to handle those removals yourself.
